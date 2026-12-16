# THE GRAND ATELIER
## Meeting 27. SQL Server connection, authentication and unit tests

**Date:** Sunday, 22 November 2026  
**Project:** The Grand Atelier – A Royal & Historical Costume Hire System  
**Module:** CST2550 – Software Engineering and Management  
**Phase:** Sprint 1 (17–24 November)  
**Participants recorded:** Alizée, Faheem, Anju, Preyashi, Sakshee 
**Minutes prepared by:** Faheem   
**Minutes verified by:** Alizée 

### 1. Progress and discussion

Anju integrated cookie authentication into Program.cs and extended Rental with late-fee fields. Preyashi delivered the SQL Server script and sample data, DatabaseConnection, UserRepository and PBKDF2 PasswordHasher, with services registered in Program.cs. Sakshee added model validation tests and aligned interface fields and endpoints. Faheem’s modal work was recorded as in progress. The revised 22 November team plan set out the login dependency chain.

### 2. Decisions, follow-up and blockers

The database layer enabled the next authentication step: connect the login endpoint to the user repository and password verification. Continue PasswordHasher testing and frontend fixes ahead of the 24 November login demonstration.

### 3. Dated repository evidence

**Commits by person**
- **Anju (Arunima)** (9): Sign in with a cookie and return username and role; Check username and password in login; Give AuthController the UserRepository; Rename host variable so Rider can read it; Replace template weatherforecast request with login, logout and me; Add UserSecretsId so each person can keep their own connection string; Add LateFee and LateFeePaid to Rental model; Add me endpoint; Add logout endpoint
- **Preyashi** (6): Register DatabaseConnection and UserRepository in Program.cs; Add PasswordHasher with PBKDF2; Add UserRepository with GetByUsername; Add Microsoft.Data.SqlClient, DatabaseConnection and connection string; grand_atelier.sql for SQL server with sample data
- **Sakshee** (8): Add customer dropdown and align endpoints with API contract; Polish collection and reservations, fix header layout and date fields; temp rename; Align frontend data fields with backend model classes; Add unit tests for User class validation; Add unit tests for Rental class validation and status; Add unit tests for Customer class validation; Add unit tests for Costume class validation
**Pull requests merged**
- [PR #43](https://github.com/alizeedev/fancy-dress-hire-system/pull/43) `feature/register-services` (merged by Anju (Arunima))
- [PR #42](https://github.com/alizeedev/fancy-dress-hire-system/pull/42) `feature/database` (merged by Anju (Arunima))
- [PR #41](https://github.com/alizeedev/fancy-dress-hire-system/pull/41) `feature/database` (merged by Anju (Arunima))
- [PR #40](https://github.com/alizeedev/fancy-dress-hire-system/pull/40) `feature/rental-late-fee` (merged by Sakshee)
- [PR #39](https://github.com/alizeedev/fancy-dress-hire-system/pull/39) `feature/tests-sakshee` (merged by Anju (Arunima))
- [PR #38](https://github.com/alizeedev/fancy-dress-hire-system/pull/38) `feature/cookie-auth` (merged by Sakshee)

