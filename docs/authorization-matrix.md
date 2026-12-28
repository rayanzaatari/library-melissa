# Authorization Matrix

Branch: `feat/21-authorization-check`
Date: December 28, 2026

| Controller | Route & Action | Method | Guard | Anonymous | Borrower | Librarian | Admin | Antiforgery |
| --- | --- | --- | --- | --- | --- | --- | --- | --- |
| `HomeController` | `/` (`Index`) | GET | Public | 200 | 200 | 200 | 200 | N/A |
| `HomeController` | `/Home/Privacy` | GET | Public | 200 | 200 | 200 | 200 | N/A |
| `HomeController` | `/Home/Error` | GET | Public | 200 | 200 | 200 | 200 | N/A |
| `ErrorController` | `/Error` | GET | Public | 200 | 200 | 200 | 200 | N/A |
| `ErrorController` | `/Error/{statusCode}` | GET | Public | 404 | 404 | 404 | 404 | N/A |
| `AccountController` | `/Account/Register` | GET / POST | Public | 200 / 302 -> Redirect | 200 / 302 -> Redirect | 200 / 302 -> Redirect | 200 / 302 -> Redirect | POST: Yes |
| `AccountController` | `/Account/Login` | GET / POST | Public | 200 / 302 -> Redirect | 200 / 302 -> Redirect | 200 / 302 -> Redirect | 200 / 302 -> Redirect | POST: Yes |
| `AccountController` | `/Account/Logout` | POST | Authenticated | 302 -> Login | 302 -> Redirect | 302 -> Redirect | 302 -> Redirect | Yes |
| `AccountController` | `/Account/AccessDenied` | GET | Public | 200 | 200 | 200 | 200 | N/A |
| `CultureController` | `/Culture/SetLanguage` | POST | Public | 302 -> Redirect | 302 -> Redirect | 302 -> Redirect | 302 -> Redirect | Yes |
| `BooksController` | `/Books` (`Index`) | GET | Public | 200 | 200 | 200 | 200 | N/A |
| `BooksController` | `/Books/Details/{id}` | GET | Public | 200 | 200 | 200 | 200 | N/A |
| `BooksController` | `/Books/Create` | GET / POST | `Admin,Librarian` | 302 -> Login | 403 | 200 / 302 -> Redirect | 200 / 302 -> Redirect | POST: Yes |
| `BooksController` | `/Books/Edit/{id}` | GET / POST | `Admin,Librarian` | 302 -> Login | 403 | 200 / 302 -> Redirect | 200 / 302 -> Redirect | POST: Yes |
| `BooksController` | `/Books/AdjustStock` | POST | `Admin,Librarian` | 302 -> Login | 403 | 302 -> Redirect | 302 -> Redirect | Yes |
| `LoansController` | `/Loans/MyLoans` | GET | `Admin,Librarian,Borrower` (own data) | 302 -> Login | 200 (own only) | 200 (own only) | 200 (own only) | N/A |
| `LoansController` | `/Loans/Create` | GET / POST | `Admin,Librarian` | 302 -> Login | 403 | 200 / 302 -> Redirect | 200 / 302 -> Redirect | POST: Yes |
| `LoansController` | `/Loans/Overdue` | GET | `Admin,Librarian` | 302 -> Login | 403 | 200 | 200 | N/A |
| `LoansController` | `/Loans/Return` | POST | `Admin,Librarian` | 302 -> Login | 403 | 302 -> Redirect | 302 -> Redirect | Yes |
| `AuthorsController` | `/Authors` (`Index`) | GET | `Admin,Librarian` | 302 -> Login | 403 | 200 | 200 | N/A |
| `AuthorsController` | `/Authors/Create` | GET / POST | `Admin,Librarian` | 302 -> Login | 403 | 200 / 302 -> Redirect | 200 / 302 -> Redirect | POST: Yes |
| `AuthorsController` | `/Authors/Edit/{id}` | GET / POST | `Admin,Librarian` | 302 -> Login | 403 | 200 / 302 -> Redirect | 200 / 302 -> Redirect | POST: Yes |
| `AuthorsController` | `/Authors/Delete/{id}` | GET / POST | `Admin,Librarian` | 302 -> Login | 403 | 200 / 302 -> Redirect | 200 / 302 -> Redirect | POST: Yes |
| `CategoriesController` | `/Categories` (`Index`) | GET | `Admin,Librarian` | 302 -> Login | 403 | 200 | 200 | N/A |
| `CategoriesController` | `/Categories/Create` | GET / POST | `Admin,Librarian` | 302 -> Login | 403 | 200 / 302 -> Redirect | 200 / 302 -> Redirect | POST: Yes |
| `CategoriesController` | `/Categories/Edit/{id}` | GET / POST | `Admin,Librarian` | 302 -> Login | 403 | 200 / 302 -> Redirect | 200 / 302 -> Redirect | POST: Yes |
| `CategoriesController` | `/Categories/Delete/{id}` | GET / POST | `Admin,Librarian` | 302 -> Login | 403 | 200 / 302 -> Redirect | 200 / 302 -> Redirect | POST: Yes |
| `UsersController` | `/Users` (`Index`) | GET | `Admin` | 302 -> Login | 403 | 403 | 200 | N/A |
| `UsersController` | `/Users/CreateLibrarian` | GET / POST | `Admin` | 302 -> Login | 403 | 403 | 200 / 302 -> Redirect | POST: Yes |
| `UsersController` | `/Users/ChangeRole` | POST | `Admin` | 302 -> Login | 403 | 403 | 302 -> Redirect | Yes |
| `UsersController` | `/Users/Deactivate/{id}` | POST | `Admin` | 302 -> Login | 403 | 403 | 302 -> Redirect | Yes |

## Findings & Fixes During Audit
- **Missing write guards on `BooksController`**: Added `[Authorize(Roles = "Admin,Librarian")]` to `Create`, `Edit`, and `AdjustStock` while keeping `Index` and `Details` public.
- **Borrower blocked from `/Loans/MyLoans`**: Updated `MyLoans` in `LoanController.cs` to allow `Borrower` in addition to `Admin` and `Librarian`, preserving server-side scoping to the signed-in user's own loans.
- **Empty catalogue on initial run**: Seeding a book enabled verification of `/Books/Details/{id}` (`200`) across roles[cite: 10].