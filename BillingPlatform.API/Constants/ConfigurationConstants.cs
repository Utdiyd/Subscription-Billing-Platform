namespace BillingPlatform.API.Constants;

/// <summary>
/// Configuration constants to avoid magic strings
/// This addresses Issue #8 from the analysis
/// </summary>
public static class ConfigurationConstants
{
    // JWT Settings
    public const string JWT_SECTION = "JwtSettings";
    public const string JWT_SECRET = "Secret";
    public const string JWT_ISSUER = "Issuer";
    public const string JWT_AUDIENCE = "Audience";
    public const string JWT_EXPIRY_HOURS = "ExpiryInHours";

    // Connection Strings
    public const string CONNECTION_STRING = "DefaultConnection";

    // CORS Policies
    public const string CORS_LOCALHOST = "AllowLocalhost";
    public const string CORS_PRODUCTION = "AllowProduction";

    // JWT Claims
    public const string CLAIM_TENANT_ID = "TenantId";
    public const string CLAIM_ADMIN_ID = "AdminId";

    // Validation
    public const int JWT_SECRET_MIN_LENGTH = 32;
}
