using BillingPlatform.Application.DTOs.Requests;
using BillingPlatform.Application.DTOs.Responses;
using BillingPlatform.Application.Interfaces;
using BillingPlatform.Domain.Entities;
using BillingPlatform.Domain.Enums;
using BillingPlatform.Domain.Interfaces;
using BillingPlatform.Application.Services;
//
using Microsoft.Extensions.Configuration;
using System.IdentityModel.Tokens.Jwt;
using Microsoft.IdentityModel.Tokens;
using System.Security.Claims;
using System.Text;



namespace BillingPlatform.Application.Services;

public class CustomerService : ICustomerService
{
    private readonly ICustomerRepository _customerRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly ICustomerPlanAuditRepository _auditRepository;
    private readonly IConfiguration _configuration;

    public CustomerService(
        ICustomerRepository customerRepository,
        ITenantRepository tenantRepository,
        ICustomerPlanAuditRepository auditRepository , 
        IConfiguration configuration)
    {
        _customerRepository = customerRepository;
        _tenantRepository = tenantRepository;
        _auditRepository = auditRepository;
        _configuration = configuration;
    }

    public async Task<CustomerResponse> CreateCustomerAsync(CreateCustomerRequest request , Guid TenantId)
    {
        // Validate tenant exists
        var tenant = await _tenantRepository.GetByIdAsync(TenantId);
        if (tenant == null)
            throw new Exception("Tenant not found.");

        // Check duplicate email within same tenant
        var existing = await _customerRepository.GetByEmailAsync(
            TenantId, request.Email);
        if (existing != null)
            throw new Exception(
                $"Customer with email {request.Email} already exists in this tenant.");

        // SERVICE LOGIC: Auto-fetch Company from Tenant.Name
        // If client does not provide Company, system fills it from Tenant
        var company = string.IsNullOrWhiteSpace(tenant.Name)
            ? tenant.Name
            : tenant.Name;

        var customer = new Customer
        {
            Customer_Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            Contact = request.Contact,
            Company = tenant.Name,  // auto-populated from Tenant
            TenantId = TenantId,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            JoinedAt = DateTime.UtcNow
        };

        await _customerRepository.AddAsync(customer);
        return MapToResponse(customer);
    }

    public async Task<CustomerResponse?> GetCustomerByIdAsync(Guid customerId)
    {
        var customer = await _customerRepository.GetByIdAsync(customerId);
        if (customer == null) return null;
        return MapToResponse(customer);
    }

    public async Task<IEnumerable<CustomerResponse>> GetCustomersByTenantAsync(
        Guid tenantId)
    {
        var customers = await _customerRepository.GetByTenantAsync(tenantId);
        return customers.Select(MapToResponse);
    }

    public async Task<CustomerResponse> UpdateCustomerAsync(
        Guid customerId, UpdateCustomerRequest request, Guid adminId)
    {
        var customer = await _customerRepository.GetByIdAsync(customerId);
        if (customer == null)
            throw new Exception("Customer not found.");

        // Preserve values when the request does not provide them
        var newName = string.IsNullOrWhiteSpace(request.Name)
            ? customer.Name
            : request.Name!;

        var newContact = string.IsNullOrWhiteSpace(request.Contact)
            ? customer.Contact
            : request.Contact!;

        var newEmail = string.IsNullOrWhiteSpace(request.Email)
            ? customer.Email
            : request.Email!;

        if (!string.Equals(newEmail, customer.Email, StringComparison.OrdinalIgnoreCase))
        {
            var existing = await _customerRepository.GetByEmailAsync(
                customer.TenantId, newEmail);
            if (existing != null && existing.Customer_Id != customerId)
                throw new Exception(
                    $"Customer with email {newEmail} already exists in this tenant.");
        }

        // Write audit log for every changed field
        await WriteAuditIfChanged(
            customer, "Name",
            customer.Name, newName,
            customerId, adminId, customer.TenantId);

        await WriteAuditIfChanged(
            customer, "Contact",
            customer.Contact, newContact,
            customerId, adminId, customer.TenantId);

        await WriteAuditIfChanged(
            customer, "Email",
            customer.Email, newEmail,
            customerId, adminId, customer.TenantId);

        // Update fields only when provided
        customer.Name = newName;
        customer.Contact = newContact;
        customer.Email = newEmail;

        // Update password if provided
        if (!string.IsNullOrWhiteSpace(request.Password))
        {
            customer.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password);
        }

        await _customerRepository.UpdateAsync(customer);
        return MapToResponse(customer);
    }

    public async Task<CustomerResponse> DeactivateCustomerAsync(
        Guid customerId, Guid adminId, Guid tenantId)
    {
        var customer = await _customerRepository.GetByIdAsync(customerId);
        if (customer == null)
            throw new Exception("Customer not found.");

        if (customer.TenantId != tenantId)
            throw new Exception("Customer does not belong to this tenant.");

        if (!customer.IsActive)
            throw new Exception("Customer is already deactivated.");

        // Write audit for deactivation
        await _auditRepository.AddAsync(new CustomerPlanAudit
        {
            CustomerPlanId = Guid.NewGuid(),
            ChangedColumn = "IsActive",
            Action = Customer_Plan_Audit_Action.Cancel,
            OldValue = "true",
            NewValue = "false",
            ChangedAt = DateTime.UtcNow,
            CustomerId = customerId,
            ChangedByAdminId = adminId,
            SubscriptionId = null,
            TenantId = tenantId
        });

        customer.IsActive = false;
        await _customerRepository.UpdateAsync(customer);
        return MapToResponse(customer);
    }

    public async Task<CustomerResponse> ReactivateCustomerAsync(
        Guid customerId, Guid adminId, Guid tenantId)
    {
        var customer = await _customerRepository.GetByIdAsync(customerId);
        if (customer == null)
            throw new Exception("Customer not found.");

        if (customer.TenantId != tenantId)
            throw new Exception("Customer does not belong to this tenant.");

        if (customer.IsActive)
            throw new Exception("Customer is already active.");

        // Write audit for reactivation
        await _auditRepository.AddAsync(new CustomerPlanAudit
        {
            CustomerPlanId = Guid.NewGuid(),
            ChangedColumn = "IsActive",
            Action = Customer_Plan_Audit_Action.Add,
            OldValue = "false",
            NewValue = "true",
            ChangedAt = DateTime.UtcNow,
            CustomerId = customerId,
            ChangedByAdminId = adminId,
            SubscriptionId = null,
            TenantId = tenantId
        });

        customer.IsActive = true;
        await _customerRepository.UpdateAsync(customer);
        return MapToResponse(customer);
    }

    // Write audit only if the value actually changed
    private async Task WriteAuditIfChanged(
        Customer customer, string columnName,
        string oldValue, string newValue,
        Guid customerId, Guid adminId, Guid tenantId)
    {
        if (oldValue == newValue) return;

        var audit = new CustomerPlanAudit
        {
            CustomerPlanId = Guid.NewGuid(),
            ChangedColumn = columnName,
            Action = Customer_Plan_Audit_Action.Add,
            OldValue = oldValue,
            NewValue = newValue,
            ChangedAt = DateTime.UtcNow,
            CustomerId = customerId,
            ChangedByAdminId = adminId,
            // No subscription involved in customer profile update
            // Set to null since subscription audit is separate
            SubscriptionId = null,
            TenantId = tenantId
        };

        await _auditRepository.AddAsync(audit);
    }

    private CustomerResponse MapToResponse(Customer customer) => new CustomerResponse
    {
        Customer_Id = customer.Customer_Id,
        Name = customer.Name,
        Email = customer.Email,
        Contact = customer.Contact,
        Company = customer.Company,
        TenantId = customer.TenantId,
        JoinedAt = customer.JoinedAt
    };

    // ----------------------------------------
    public async Task<AuthResponse> LoginAsync(CustomerLoginRequest request)
    {
        // Find admin by email
        var customer = await _customerRepository.GetByEmailonlyAsync(request.Email);
        if (customer == null)
            throw new Exception("Invalid email or password.");

        // Verify password against stored hash
        bool isValid = BCrypt.Net.BCrypt.Verify(request.Password, customer.PasswordHash);
        if (!isValid)
            throw new Exception("Invalid email or password.");

        // Generate JWT token
        var token = GenerateJwtToken(customer);
        var expiry = DateTime.UtcNow.AddHours(
            double.Parse(_configuration["JwtSettings:ExpiryInHours"]!));

        return new AuthResponse
        {
            Token = token,
            AdminName = customer.Name,
            Email = customer.Email,
            TenantId = customer.TenantId,
            ExpiresAt = expiry
        };
    }

    public async Task<CustomerResponse> RegisterAsync(CustomerRegistrationRequest request)
    {
        // Validate tenant exists
        var tenant = await _tenantRepository.GetByIdAsync(request.TenantId);
        if (tenant == null)
            throw new Exception("Tenant not found.");

        // Check duplicate email within same tenant
        var existing = await _customerRepository.GetByEmailAsync(
            request.TenantId, request.Email);
        if (existing != null)
            throw new Exception(
                $"Email {request.Email} already exists in this tenant.");

        var customer = new Customer
        {
            Customer_Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            Contact = request.Contact,
            Company = tenant.Name,
            TenantId = request.TenantId,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            JoinedAt = DateTime.UtcNow
        };

        await _customerRepository.AddAsync(customer);
        return MapToResponse(customer);

        // Generate JWT token
        /*var token = GenerateJwtToken(customer);
        var expiry = DateTime.UtcNow.AddHours(
            double.Parse(_configuration["JwtSettings:ExpiryInHours"]!));

        return new AuthResponse
        {
            AdminName = customer.Name,
            Email = customer.Email,
            TenantId = customer.TenantId,
            ExpiresAt = expiry
        };*/
    }
// ------------------------------
    private string GenerateJwtToken(Customer customer)
    {
        var jwtSettings = _configuration.GetSection("JwtSettings");
        var secret = jwtSettings["Secret"]!;
        var issuer = jwtSettings["Issuer"]!;
        var audience = jwtSettings["Audience"]!;
        var expiryHours = double.Parse(jwtSettings["ExpiryInHours"]!);

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(secret));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim("UserType", "Customer"), // ✅ IMPORTANT
            new Claim("Customer_Id", customer.Customer_Id.ToString()),
            new Claim("TenantId", customer.TenantId.ToString()),
            new Claim(ClaimTypes.Email, customer.Email),
            new Claim(ClaimTypes.Name, customer.Name),
        };

        var token = new JwtSecurityToken(
            issuer: issuer,
            audience: audience,
            claims: claims,
            expires: DateTime.UtcNow.AddHours(expiryHours),
            signingCredentials: credentials
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}