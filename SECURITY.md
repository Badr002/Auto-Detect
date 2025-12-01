# Security Guidelines

## Overview

This document outlines security best practices for the Auto-Detect project.

## Authentication & Authorization

### Password Security
- Passwords must be hashed using bcrypt or similar (minimum 10 rounds)
- Never store plain-text passwords
- Enforce strong password policies
- Implement rate limiting on login attempts

### JWT Tokens
- Use HS256 or RS256 algorithm
- Set appropriate expiration times
- Refresh tokens should be used for long sessions
- Store tokens securely (HttpOnly cookies preferred)

### Authorization
- Implement role-based access control (RBAC)
- Check permissions on both frontend and backend
- Never trust client-side authorization checks alone
- Log authorization failures

## Data Protection

### Database
- Always use parameterized queries (prevent SQL injection)
- Encrypt sensitive fields (SSN, payment info)
- Use strong database passwords
- Implement proper backup and recovery procedures

### API Communication
- Use HTTPS/TLS for all communications
- Validate and sanitize all inputs
- Implement rate limiting
- Use CORS properly (whitelist trusted origins)

### Sensitive Data
- Never log passwords or tokens
- Avoid storing sensitive data in URLs
- Use environment variables for secrets
- Implement proper data retention policies

## Code Security

### Input Validation
```csharp
// Good - validate input
if (string.IsNullOrWhiteSpace(input))
    throw new ArgumentException("Input required");

// Bad - no validation
var result = ProcessInput(input);
```

### SQL Injection Prevention
```csharp
// Good - parameterized query
var user = await context.Users
    .FirstOrDefaultAsync(u => u.Email == email);

// Bad - string concatenation
var query = $"SELECT * FROM Users WHERE Email = '{email}'";
```

### XSS Prevention
```typescript
// Good - Angular automatically escapes
<p>{{ userInput }}</p>

// Bad - bypasses escaping
<p [innerHTML]="userInput"></p>
```

## Dependency Security

### NuGet Packages
```bash
# Check for vulnerabilities
dotnet list package --vulnerable

# Update packages
dotnet package update
```

### npm Packages
```bash
# Check for vulnerabilities
npm audit

# Fix vulnerabilities
npm audit fix
```

## Environment Variables

### .env File Template
```
# Database
DB_SERVER=localhost
DB_USERNAME=sa
DB_PASSWORD=SecurePassword123!

# JWT
JWT_SECRET_KEY=your-secret-key-here
JWT_ISSUER=AutoDetectApp

# API Keys
OPENAI_API_KEY=sk-...
```

### Never Commit
- `.env` (production secrets)
- `appsettings.Production.json`
- Private keys
- API keys

## Deployment Security

### Before Production
- [ ] All tests passing
- [ ] Security audit completed
- [ ] Dependencies updated and audited
- [ ] SQL Server hardened
- [ ] Firewall rules configured
- [ ] Backups verified
- [ ] Disaster recovery tested

### Production Checklist
- [ ] HTTPS enabled
- [ ] Database encrypted
- [ ] Logs monitored
- [ ] Rate limiting enabled
- [ ] DDoS protection configured
- [ ] Security headers set

## Security Headers

Configure these HTTP headers:
```
Strict-Transport-Security: max-age=31536000; includeSubDomains
X-Content-Type-Options: nosniff
X-Frame-Options: DENY
X-XSS-Protection: 1; mode=block
Content-Security-Policy: default-src 'self'
```

## Incident Response

1. Identify and isolate the issue
2. Assess the impact
3. Notify affected users if necessary
4. Fix the vulnerability
5. Deploy patch
6. Monitor for recurrence
7. Document lessons learned

## Regular Security Tasks

- [ ] Monthly: Update dependencies
- [ ] Monthly: Review access logs
- [ ] Quarterly: Security audit
- [ ] Quarterly: Penetration testing
- [ ] Annually: Full security review

## Resources

- [OWASP Top 10](https://owasp.org/www-project-top-ten/)
- [.NET Security Best Practices](https://docs.microsoft.com/en-us/dotnet/standard/security/)
- [Angular Security Guide](https://angular.io/guide/security)
- [NIST Cybersecurity Framework](https://www.nist.gov/cyberframework)

## Questions?

Contact the security team or maintainers with security concerns.
