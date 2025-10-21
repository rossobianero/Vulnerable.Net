# Vulnerabilities in Vulnerable.Net
_(Intentionally insecure for scanner testing. Do not deploy.)_

## 1) Hardcoded API key
- **Category:** Hardcoded secret
- **Where:** `Vulnerable.Net/Program.cs` (`weatherApiKey = "...";` near top)
- **CWE:** CWE-798 (Use of Hard-coded Credentials)
- **OWASP Top 10 (2021):** A02 – Cryptographic Failures
- **Why it’s risky:** Secrets in code leak via VCS or logs.
- **Typical fix:** Use environment variables or a secrets manager; never commit real secrets.

## 2) TLS certificate verification disabled
- **Where:** `Program.cs`, `/weather` handler — `HttpClientHandler.ServerCertificateCustomValidationCallback = (...) => true`
- **CWE:** CWE-295 (Improper Certificate Validation)
- **OWASP:** A02 – Cryptographic Failures
- **Risk:** Allows MITM attacks.
- **Fix:** Remove custom validation; rely on platform trust or certificate pinning if required.

## 3) SQL injection via string concatenation
- **Where:** `Program.cs`, `/weather` handler — building `INSERT INTO weather ...` with `zip` concatenated
- **CWE:** CWE-89 (SQL Injection)
- **OWASP:** A03 – Injection
- **Risk:** Data tampering/exfiltration; potential RCE through SQLite extensions.
- **Fix:** Use parameterized commands (`cmd.Parameters.AddWithValue(...)`).

## 4) Command execution using untrusted input
- **Where:** `Program.cs`, `/weather` handler — `ProcessStartInfo("/bin/sh", "-c echo fetched {zip}")`
- **CWE:** CWE-78 (OS Command Injection)
- **OWASP:** A03 – Injection
- **Risk:** If input is ever forwarded to shell, leads to arbitrary command execution.
- **Fix:** Avoid shell; use safe APIs; never concatenate user input into commands.

## 5) Weak cryptography (MD5)
- **Where:** `Program.cs`, `/weather` handler — `MD5.Create()`
- **CWE:** CWE-327 (Use of a Broken or Risky Cryptographic Algorithm)
- **OWASP:** A02 – Cryptographic Failures
- **Risk:** Collisions; not suitable for integrity or security decisions.
- **Fix:** Use SHA-256/512 for non‑password hashes; use a password hashing KDF for passwords.

## 6) Insecure deserialization
- **Where:** `Program.cs`, `/deserialize` endpoint — `BinaryFormatter.Deserialize`
- **CWE:** CWE-502 (Deserialization of Untrusted Data)
- **OWASP:** A08 – Software and Data Integrity Failures
- **Risk:** Gadget chains can enable RCE.
- **Fix:** Do not use BinaryFormatter; parse using `System.Text.Json` into DTOs.

## 7) Outdated/vulnerable dependencies
- **Where:** `Vulnerable.Net.csproj`
  - `Newtonsoft.Json 9.0.1`
  - `Microsoft.Data.Sqlite 2.0.0`
- **CWE:** CWE-1104 (Use of Unmaintained Third Party Components)
- **OWASP:** A06 – Vulnerable and Outdated Components
- **Fix:** Update to supported versions; run SCA (OSV-Scanner, Dependabot, etc.).
