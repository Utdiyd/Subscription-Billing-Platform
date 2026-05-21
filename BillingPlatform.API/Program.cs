using BillingPlatform.Application.Services; //
using BillingPlatform.Application.Interfaces; //
using BillingPlatform.Infrastructure.Persistence; //
using BillingPlatform.Infrastructure.Repositories; //
using BillingPlatform.Domain.Interfaces; //
using BillingPlatform.API.Middleware;
using BillingPlatform.API.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;

using System.Text; //
using Microsoft.AspNetCore.Authentication.JwtBearer; //
using Microsoft.IdentityModel.Tokens; //
using Scalar.AspNetCore; //
using Hangfire;

var builder = WebApplication.CreateBuilder(args);

// ── DATABASE CONFIGURATION ───────────────────────────────
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection"))
           // Suppress the pending model changes warning since we handle migrations manually
           .ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning)));


// ── Repository registrations ─────────────────────────
builder.Services.AddScoped<ITenantRepository, TenantRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<ICustomerRepository, CustomerRepository>();
builder.Services.AddScoped<IPlanRepository, PlanRepository>();
builder.Services.AddScoped<ISubscriptionRepository, SubscriptionRepository>();
builder.Services.AddScoped<IInvoiceRepository, InvoiceRepository>();
builder.Services.AddScoped<IPaymentRepository, PaymentRepository>();
builder.Services.AddScoped<IPlanAuditRepository, PlanAuditRepository>();
builder.Services.AddScoped<ICustomerPlanAuditRepository, CustomerPlanAuditRepository>();
builder.Services.AddScoped<IInvoiceAuditRepository, InvoiceAuditRepository>();
// ─────────────────────────────────────────────────────────


// ── Service registrations ───────────────────────────────── 
builder.Services.AddScoped<ITenantService, TenantService>();
builder.Services.AddScoped<IAdminService, AdminService>();
builder.Services.AddScoped<ICustomerService, CustomerService>();
builder.Services.AddScoped<IPlanService, PlanService>();
builder.Services.AddScoped<ISubscriptionService, SubscriptionService>();
builder.Services.AddScoped<IInvoiceService, InvoiceService>();
builder.Services.AddScoped<SubscriptionBillingJob>();

// ── Hangfire configuration ─────────────────────────────────
builder.Services.AddHangfire(config => config.UseSqlServerStorage(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddHangfireServer();
// ─────────────────────────────────────────────────────────

// ── JWT Authentication ────────────────────────────────────
var jwtSettings = builder.Configuration.GetSection("JwtSettings");
var secret = jwtSettings["Secret"]!;

builder.Services.AddAuthentication(options =>
{
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(secret)),
        ValidateIssuer = true,
        ValidIssuer = jwtSettings["Issuer"],
        ValidateAudience = true,
        ValidAudience = jwtSettings["Audience"],
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
});


builder.Services.AddAuthorization();

// ── OpenAPI — built-in .NET 10 ────────────────────────────
builder.Services.AddOpenApi();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();

//---------------For Admin Only Access Setting-----------------------
builder.Services.AddAuthorization(options =>
{
    options.AddPolicy("AdminOnly", policy =>
        policy.RequireClaim("UserType", "Admin"));

    options.AddPolicy("CustomerOnly", policy =>
        policy.RequireClaim("UserType", "Customer"));
});


var app = builder.Build();


// ----------------Data Seeder ---------------------//
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();

    // Apply any pending migrations automatically
    await db.Database.MigrateAsync();

    // Run seeder
    await DataSeeder.SeedAsync(db);

    // Schedule the recurring job for daily subscription processing using service-based Hangfire API
    var recurringJobManager = scope.ServiceProvider.GetRequiredService<IRecurringJobManager>();
    recurringJobManager.AddOrUpdate<SubscriptionBillingJob>("ProcessDueSubscriptions", job => job.ExecuteAsync(), Cron.Daily());
}
// ------------------------------------------------ //

//── Middleware pipeline ───────────────────────────────────
if (app.Environment.IsDevelopment())
{
    // Built-in OpenAPI endpoint
    app.MapOpenApi();

    // Scalar UI — modern replacement for Swagger UI
    app.MapScalarApiReference(options =>
    {
        options.Title = "Billing Platform API";
        options.Theme = ScalarTheme.Purple;
        options.DefaultHttpClient = new(ScalarTarget.CSharp, ScalarClient.HttpClient);
    });
}


app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();

app.UseMiddleware<ExceptionHandlingMiddleware>();


app.UseHangfireDashboard("/hangfire");

app.MapControllers();
app.Run();