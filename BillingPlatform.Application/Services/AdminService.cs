using System.IdentityModel.Tokens.Jwt;//
using System.Security.Claims;//
using System.Text;//
using BillingPlatform.Application.DTOs.Requests;//
using BillingPlatform.Application.DTOs.Responses;//
using BillingPlatform.Application.Interfaces;//
using BillingPlatform.Domain.Entities;//
using BillingPlatform.Domain.Interfaces;//
using Microsoft.Extensions.Configuration;//
using Microsoft.IdentityModel.Tokens;//

namespace BillingPlatform.Application.Services;

public class AdminService : IAdminService
{
    private readonly IAdminRepository _adminRepository;
    private readonly ITenantRepository _tenantRepository;
    private readonly IConfiguration _configuration;
    public AdminService(
        IAdminRepository adminRepository,
        ITenantRepository tenantRepository,
        IConfiguration configuration)
    {
        _adminRepository = adminRepository;
        _tenantRepository = tenantRepository;
        _configuration = configuration;
    }

    public async Task<AdminResponse> CreateAdminAsync(CreateAdminRequest request)
    {
        // Validate tenant exists before creating admin
        var tenant = await _tenantRepository.GetByIdAsync(request.TenantId);
        if (tenant == null)
            throw new Exception("Tenant not found.");

        // Check duplicate email
        var existing = await _adminRepository.GetByEmailAsync(request.Email);
        if (existing != null)
            throw new Exception($"Admin with email {request.Email} already exists.");

        var admin = new Admin
        {
            Admin_Id = Guid.NewGuid(),
            Name = request.Name,
            Email = request.Email,
            Contact = request.Contact,
            // Hash the password — never store plain text
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password),
            Role = request.Role,
            TenantId = request.TenantId,
            CreatedAt = DateTime.UtcNow
        };

        await _adminRepository.AddAsync(admin);

        return new AdminResponse
        {
            Admin_Id = admin.Admin_Id,
            Name = admin.Name,
            Email = admin.Email,
            Contact = admin.Contact,
            TenantId = admin.TenantId,
            TenantName = tenant.Name,
            CreatedAt = admin.CreatedAt
        };
    }

    public async Task<AuthResponse> LoginAsync(AdminLoginRequest request)
    {
        // Find admin by email
        var admin = await _adminRepository.GetByEmailAsync(request.Email);
        if (admin == null)
            throw new Exception("Invalid email or password.");

        // Verify password against stored hash
        bool isValid = BCrypt.Net.BCrypt.Verify(request.Password, admin.PasswordHash);
        if (!isValid)
            throw new Exception("Invalid email or password.");

        // Generate JWT token
        var token = GenerateJwtToken(admin);
        var expiry = DateTime.UtcNow.AddHours(
            double.Parse(_configuration["JwtSettings:ExpiryInHours"]!));

        return new AuthResponse
        {
            Token = token,
            AdminName = admin.Name,
            Email = admin.Email,
            TenantId = admin.TenantId,
            ExpiresAt = expiry
        };
    }

    public async Task<IEnumerable<AdminResponse>> GetAdminsByTenantAsync(Guid tenantId)
    {
        var admins = await _adminRepository.GetByTenantAsync(tenantId);
        return admins.Select(a => new AdminResponse
        {
            Admin_Id = a.Admin_Id,
            Name = a.Name,
            Email = a.Email,
            Contact = a.Contact,
            TenantId = a.TenantId,
            CreatedAt = a.CreatedAt
        });
    }

    public async Task<AdminResponse?> GetAdminByIdAsync(Guid adminId)
    {
        var admin = await _adminRepository.GetByIdAsync(adminId);
        if (admin == null) return null;

        return new AdminResponse
        {
            Admin_Id = admin.Admin_Id,
            Name = admin.Name,
            Email = admin.Email,
            Contact = admin.Contact,
            TenantId = admin.TenantId,
            CreatedAt = admin.CreatedAt,
            Role = admin.Role
        };
    }

    // JWT Tocken creation . 
    // Token contains AdminId, Email, TenantId as claims
    private string GenerateJwtToken(Admin admin)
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
            new Claim("UserType", "Admin"), // ✅ IMPORTANT
            new Claim("AdminId", admin.Admin_Id.ToString()),
            new Claim("TenantId", admin.TenantId.ToString()),
            new Claim(ClaimTypes.Email, admin.Email),
            new Claim(ClaimTypes.Name, admin.Name),
            new Claim("Role", admin.Role.ToString())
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