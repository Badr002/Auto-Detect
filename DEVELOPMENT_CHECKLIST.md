# Development Checklist

This checklist helps ensure proper development practices across the Auto-Detect project.

## Code Quality

- [ ] Code follows project style guidelines
- [ ] All new functions have documentation comments
- [ ] No console.log or Debug.WriteLine statements left in code
- [ ] Complex logic has explanatory comments
- [ ] Code is DRY (Don't Repeat Yourself)
- [ ] No hardcoded values (use configuration instead)

## Testing

- [ ] Unit tests written for new logic
- [ ] All tests pass locally
- [ ] Code coverage >80%
- [ ] Edge cases tested
- [ ] Error scenarios tested

## Backend (.NET)

- [ ] Solution builds without errors
- [ ] No NuGet warnings
- [ ] Entity model changes documented
- [ ] Database migrations created if needed
- [ ] API endpoints tested
- [ ] Error handling implemented
- [ ] Logging added for important operations

## Frontend (Angular/Blazor)

- [ ] TypeScript strict mode enabled
- [ ] No TypeScript errors
- [ ] ESLint checks pass
- [ ] Components properly typed
- [ ] Reactive forms used where applicable
- [ ] Template errors fixed

## Database

- [ ] Migration scripts tested
- [ ] Indexes created for foreign keys
- [ ] Constraints properly defined
- [ ] No N+1 query problems
- [ ] Performance considered

## Security

- [ ] SQL injection prevented (parameterized queries)
- [ ] XSS vulnerabilities addressed
- [ ] CSRF tokens used in forms
- [ ] Authentication checks applied
- [ ] Authorization rules enforced
- [ ] Secrets not committed to repo

## Documentation

- [ ] README updated if needed
- [ ] API documentation updated
- [ ] Complex processes documented
- [ ] Architecture decisions recorded
- [ ] Configuration documented

## Git

- [ ] Meaningful commit messages
- [ ] Commits are atomic (single logical change)
- [ ] No merge conflicts
- [ ] Branch up-to-date with main
- [ ] No sensitive data in commits

## Deployment

- [ ] Configuration for target environment prepared
- [ ] Docker images build successfully
- [ ] Environment variables documented
- [ ] Database backups verified
- [ ] Rollback plan documented

## Performance

- [ ] Database queries optimized
- [ ] No unnecessary re-renders
- [ ] Bundle size checked
- [ ] Load times acceptable
- [ ] Memory leaks addressed

## Accessibility

- [ ] UI components labeled properly
- [ ] Color contrast meets WCAG standards
- [ ] Keyboard navigation works
- [ ] Screen reader compatible

## Before Commit

```bash
# Run these checks before committing:
dotnet build Backend/Backend.sln
dotnet test Backend/Backend.sln
cd Frontend/AngularDashboard
npm run lint
npm run build
```

## Before PR

1. Ensure all checklist items above are completed
2. Code is peer-reviewed
3. Tests pass in CI/CD
4. Documentation is updated
5. Branch is rebased on main
