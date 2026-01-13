# SafeVault — Activities 1–3

SafeVault is a minimal, educational C#/.NET example that demonstrates secure coding practices for web applications. The repository focuses on three progressive activities:

- Activity 1: Input validation, parameterized queries, and defenses against SQL injection and XSS.
- Activity 2: Authentication and role-based authorization (RBAC), including secure password hashing.
- Activity 3: Debugging and hardening the codebase, applying fixes, and validating via automated tests.

**What this repo contains**
- **Project:** [SafeVault/SafeVault.csproj](SafeVault/SafeVault.csproj) — core library with sanitizer, repository helpers, and auth service.
- **Sanitizer:** [SafeVault/InputSanitizer.cs](SafeVault/InputSanitizer.cs) — server-side input cleaning and HTML encoding.
- **Repository helper:** [SafeVault/UserRepository.cs](SafeVault/UserRepository.cs) — example of parameterized SQL command construction.
- **Auth service:** [SafeVault/AuthService.cs](SafeVault/AuthService.cs) — password hashing (bcrypt) and a simple RBAC helper.
- **Web form:** [SafeVault/wwwroot/webform.html](SafeVault/wwwroot/webform.html) — small client-side example (client-side checks are illustrative only).
- **Tests:** [SafeVault.Tests/TestInputValidation.cs](../SafeVault.Tests/TestInputValidation.cs) — NUnit unit tests simulating SQLi and XSS attempts and verifying auth.
- **CI workflow:** [.github/workflows/dotnet.yml](.github/workflows/dotnet.yml) — runs `dotnet restore` and `dotnet test` on push/PR.

**Vulnerabilities identified**
- **SQL Injection:** Initial example inputs could be used in unparameterized queries (risk: injection and data loss).
- **Cross-Site Scripting (XSS):** Rendering raw user content without encoding can allow script injection in pages.
- **Weak password handling (if present):** Storing or comparing plaintext passwords would be insecure.

**Fixes applied**
- **Input validation & sanitization:** Implemented `InputSanitizer.SanitizeForSql` to remove control characters and `InputSanitizer.SanitizeForDisplay` which HTML-encodes values before rendering.
- **Parameterized queries:** Replaced string concatenation with parameterized commands in `UserRepository.GetUserByUsernameCommand`, ensuring user input is sent as parameters rather than concatenated into SQL text.
- **Password hashing:** Added `AuthService` using bcrypt (`BCrypt.Net-Next`) for secure password hashing and verification.
- **Role-based checks:** Small RBAC helper (`AuthorizeRole`) demonstrates route/feature protection by role.
- **Tests and CI:** Added unit tests that simulate attack inputs and confirm defenses; added GitHub Actions to run tests on each push/PR.
- **Build artifacts cleanup:** Added `.gitignore` and removed tracked `bin/` and `obj/` files from the repository history to keep the repo clean.

**How the fixes prevent attacks (concise)**
- Parameterized SQL sends user data separately from SQL syntax, preventing injection payloads from changing the query structure.
- HTML-encoding user content prevents browsers from interpreting injected markup or scripts, mitigating XSS.
- Hashing passwords with bcrypt protects stored credentials; even if the database is leaked, raw passwords are not exposed.

**Testing**
- Unit tests in the `SafeVault.Tests` project include simulated SQL injection strings and XSS payloads to verify the sanitizer and repository behavior.
- To run tests locally from the project folder:

```powershell
dotnet restore
dotnet test
```

**How Copilot assisted**
- Generated example implementations of sanitization and HTML encoding helpers.
- Suggested and produced parameterized SQL usage patterns and created a simple `UserRepository` helper illustrating safe parameter binding.
- Implemented an `AuthService` using bcrypt and wrote unit tests that simulate SQLi and XSS payloads.
- Helped scaffold CI workflow and repository structure, and advised on repository hygiene (adding `.gitignore` and removing build artifacts).

**Next steps (recommended)**
- Implement concrete database integration and parameterized execution (e.g., using `SqlConnection` and `ExecuteReaderAsync`) behind the `UserRepository` abstraction.
- Expand RBAC to use claims/roles from an identity provider and integrate with ASP.NET Core authentication middleware.
- Add integration tests and secrets-safe CI configuration for true end-to-end validation.

If you want, I can add a GitHub Actions matrix for multiple .NET versions or implement an example `Users` repository method that executes queries against a local test database.

