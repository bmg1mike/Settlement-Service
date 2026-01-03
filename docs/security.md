# Security Best Practices

## Secrets Management

### ⚠️ CRITICAL: Never commit secrets to source control

### Development Environment

For local development, use User Secrets:

```bash
# Initialize user secrets
dotnet user-secrets init --project src/PayHub.Reconciler.Api

# Set JWT secret
dotnet user-secrets set "JwtSettings:SecretKey" "YourDevelopmentSecretKey32Chars!" --project src/PayHub.Reconciler.Api

# Set database password
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Database=mydb;Username=user;Password=devpass" --project src/PayHub.Reconciler.Api
```

### Production Environment

#### Option 1: Environment Variables (Recommended for Docker/K8s)

```bash
# Set environment variables
export JwtSettings__SecretKey="YourProductionSecretKey"
export ConnectionStrings__DefaultConnection="Host=prod-db;Database=mydb;Username=user;Password=prodpass"
```

In Docker Compose:
```yaml
environment:
  - JwtSettings__SecretKey=${JWT_SECRET_KEY}
  - ConnectionStrings__DefaultConnection=${DB_CONNECTION_STRING}
```

In Kubernetes:
```yaml
apiVersion: v1
kind: Secret
metadata:
  name: app-secrets
type: Opaque
data:
  jwt-secret: <base64-encoded-secret>
  db-connection: <base64-encoded-connection-string>
```

#### Option 2: Azure Key Vault (Recommended for Azure)

```csharp
// Add to Program.cs
builder.Configuration.AddAzureKeyVault(
    new Uri($"https://{keyVaultName}.vault.azure.net/"),
    new DefaultAzureCredential());
```

Reference secrets in appsettings.json:
```json
{
  "JwtSettings": {
    "SecretKey": "@Microsoft.KeyVault(SecretUri=https://myvault.vault.azure.net/secrets/JwtSecret/)"
  }
}
```

#### Option 3: AWS Secrets Manager

```csharp
builder.Configuration.AddSecretsManager(configurator: options =>
{
    options.SecretFilter = entry => entry.Name.StartsWith("MyApp_");
});
```

### Sensitive Configuration Items

The following items should NEVER be in source control:

1. **JWT Secret Keys**
   - `JwtSettings:SecretKey`

2. **Database Credentials**
   - `ConnectionStrings:DefaultConnection` (if contains password)

3. **API Keys**
   - `Kafka:SaslPassword`
   - `Valkey:Password`
   - External service API keys

4. **Certificate Passwords**
   - SSL/TLS certificate private keys

### CORS Configuration

In production, restrict CORS origins:

```json
{
  "Cors": {
    "AllowedOrigins": [
      "https://your-production-domain.com",
      "https://admin.your-domain.com"
    ],
    "AllowCredentials": true
  }
}
```

Validate origins are HTTPS only in production.

### Rate Limiting

Configure appropriate limits for production:

```json
{
  "RateLimiting": {
    "PermitLimit": 1000,
    "QueueLimit": 100,
    "Window": 60
  }
}
```

### Security Headers

The API includes these security headers by default:
- `X-Content-Type-Options: nosniff`
- `X-Frame-Options: DENY`
- `X-XSS-Protection: 1; mode=block`
- `Strict-Transport-Security: max-age=31536000`

### Audit & Monitoring

- Enable Application Insights in production
- Monitor failed authentication attempts
- Set up alerts for unusual activity
- Regularly rotate secrets (every 90 days recommended)

### Checklist Before Production

- [ ] All secrets moved to environment variables or Key Vault
- [ ] CORS origins restricted to production domains
- [ ] HTTPS enforced (no HTTP allowed)
- [ ] Rate limiting configured appropriately
- [ ] Security headers validated
- [ ] Logging configured (no sensitive data in logs)
- [ ] Health check endpoints don't expose sensitive info
- [ ] Database credentials use least privilege
- [ ] Kafka uses SASL/SSL if enabled
- [ ] Redis/Valkey uses password authentication
- [ ] Application Insights instrumentation key secured

## Vulnerability Scanning

Run security scans before deployment:

```bash
# NuGet package vulnerability scan
dotnet list package --vulnerable --include-transitive

# OWASP Dependency Check
dependency-check --project "PayHub.Reconciler" --scan .

# Container image scanning (if using Docker)
docker scan company/reconciler:latest
```
