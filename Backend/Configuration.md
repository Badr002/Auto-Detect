# Environment Configuration

This directory contains environment-specific configuration files.

## Files

- `appsettings.json` - Base configuration
- `appsettings.Development.json` - Development overrides
- `appsettings.Production.json` - Production configuration (not included in repo)

## Creating appsettings.Production.json

Create a new file with production-specific settings:

```json
{
  "Logging": {
    "LogLevel": {
      "Default": "Warning"
    }
  },
  "ConnectionStrings": {
    "AutoDetectConnection": "Server=PRODUCTION_SERVER;Database=AutoDetectDB;User Id=sa;Password=SECURE_PASSWORD;"
  },
  "Jwt": {
    "SecretKey": "your-production-secret-key",
    "ExpirationMinutes": 60
  },
  "AIAgents": {
    "OpenAIApiKey": "your-production-openai-key",
    "ConfidenceThreshold": 0.8
  }
}
```

## Security Notes

⚠️ **IMPORTANT**: Never commit production credentials to version control
- Add `appsettings.Production.json` to `.gitignore`
- Use environment variables for sensitive data
- Use Azure Key Vault or similar service in production
