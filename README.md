Here is the full, updated `README.md` combining your existing architecture details, `localhost\SQLEXPRESS` setup, User Secrets, the seeded test accounts (leaving a quick placeholder for the third email since it wasn't pasted), and all three languages (**English**, **Arabic**, and **French**).

Just copy everything inside the block below into `library-melissa/README.md`:

```markdown
# Library System

[English](#english) | [العربية](#العربية) | [Français](#français)

---

## English

A layered .NET 10.0 library management system built with Clean Architecture, Domain-Driven Design (DDD) principles, and Entity Framework Core with SQL Server.

### Purpose
The Library System models core library domain operations—managing categories, authors, books, loans, and stock movements—while protecting business invariants inside the domain layer using `private set` properties, domain methods, and `DomainException` with `DomainErrorCodes`.

### Project Layers
- **`src/LibrarySystem.Domain`**: Pure domain entities (`Category`, `Author`, `Book`, `Loan`, `StockMovement`), domain exceptions (`DomainException`, `DomainErrorCodes`), and business rules with no external framework dependencies.
- **`src/LibrarySystem.Application`**: Application layer for use cases, service contracts, and orchestration.
- **`src/LibrarySystem.Infrastructure`**: Persistence layer using EF Core (`LibraryDbContext`), per-entity `IEntityTypeConfiguration<T>` classes (max lengths, unique ISBN index, foreign keys, and copy check constraints), and EF Core migrations.
- **`src/LibrarySystem.Web`**: ASP.NET Core MVC web entry point (`Program.cs`, `appsettings.json`), views, localization (`en`, `ar`, `fr`), and controllers registering `LibraryDbContext` and web endpoints.
- **`tests/LibrarySystem.Tests`**: Automated unit and integration tests (xUnit) for the solution.
- **`docs/`**: Architecture and database documentation, including the schema diagram (`docs/diagram-database.png` / `docs/erd.md` /`docs/erd.png`).

### How to Run

#### Prerequisites
- .NET 10 SDK
- SQL Server (`localhost\SQLEXPRESS`) and SQL Server Management Studio (SSMS)
- Visual Studio 2026 (optional, for IDE development)

#### Setup and Execution
1. **Configure the connection string**: Verify `ConnectionStrings:DefaultConnection` in `src/LibrarySystem.Web/appsettings.json` points to `localhost\SQLEXPRESS` (`LibrarySystemDb`).
2. **Restore and build**:
   ```powershell
   dotnet restore
   dotnet build

```

3. **Apply database migrations**:
```powershell
dotnet ef database update --project src/LibrarySystem.Infrastructure --startup-project src/LibrarySystem.Web

```


Creates the `LibrarySystemDb` database and applies pending EF Core migrations (such as `InitialCreate`) to create the tables, keys, indexes, and constraints.
4. **Run tests and start the web app**:
```powershell
dotnet test
dotnet run --project src/LibrarySystem.Web

```



### Seeded Admin Credentials (User Secrets)

Do **not** commit real production credentials to source control. Configure the initial admin account locally using .NET User Secrets:

```powershell
dotnet user-secrets init --project src/LibrarySystem.Web
dotnet user-secrets set "SeedAdmin:Email" "admin@librarysystem.local" --project src/LibrarySystem.Web
dotnet user-secrets set "SeedAdmin:Password" "<YourStrongPassword>" --project src/LibrarySystem.Web
dotnet user-secrets set "SeedAdmin:FullName" "System Admin" --project src/LibrarySystem.Web

```

### Demo / Test Accounts (Development Only)

Demo seeding runs **only in the `Development` environment**. Restarting the app does not duplicate rows, and seeding is skipped in `Production`.

| Role | Email | Password |
| --- | --- | --- |
| Admin | `admin@librarysystem.local` | `YourStrongPassword123!` |
| Test User | `drew@123.com` | `Drew123123` |
| Test User | `san23@gmail.com` | `QWERTYuiop123` |

### Language Switching

Use the language dropdown in the top navigation bar to switch between **English (`en`)**, **Arabic (`ar` – RTL)**, and **French (`fr`)**.

### Database Diagram

[`docs/diagram-database.png`]
[`docs/erd.md`]
[`docs/erd.png`]

### Screenshots

[`docs/screenshots/book-details.png`]
[`docs/screenshots/book-paged.png`]
[`docs/screenshots/dashboard-ar.png`]
[`docs/screenshots/dashboard-en.png`]
[`docs/screenshots/dashboard-fr.png`]
[`docs/screenshots/loans-overdue.png`]
[`docs/screenshots/users.png`]

---

## العربية

نظام إدارة مكتبات متعدد الطبقات مبني باستخدام **.NET 10.0** وفق معمارية **Clean Architecture** ومبادئ **Domain-Driven Design (DDD)** و**Entity Framework Core** مع **SQL Server**.

### الهدف من المشروع

ينمذج النظام العمليات الأساسية لإدارة المكتبة—إدارة الفئات والمؤلفين والكتب والإعارات وحركات المخزون—مع حماية قواعد العمل داخل طبقة النطاق (`Domain`) باستخدام خصائص `private set` ودوال النطاق و`DomainException` مع `DomainErrorCodes`.

### طبقات المشروع

* **`src/LibrarySystem.Domain`**: كيانات النطاق الصرفة (`Category`, `Author`, `Book`, `Loan`, `StockMovement`) واستثناءات النطاق (`DomainException`, `DomainErrorCodes`) وقواعد العمل دون أي اعتماد على أطر خارجية.
* **`src/LibrarySystem.Application`**: طبقة التطبيق لحالات الاستخدام وواجهات الخدمات والتنسيق.
* **`src/LibrarySystem.Infrastructure`**: طبقة البيانات باستخدام EF Core (`LibraryDbContext`) وتهيئات `IEntityTypeConfiguration<T>` لكل كيان (الحدود القصوى، فهرس ISBN الفريد، المفاتيح الأجنبية، وقيود التحقق من النسخ) وهجرات EF Core.
* **`src/LibrarySystem.Web`**: نقطة الدخول لتطبيق ASP.NET Core MVC (`Program.cs`, `appsettings.json`) والواجهات والترجمة (`en`, `ar`, `fr`) والمتحكمات وتسجيل `LibraryDbContext`.
* **`tests/LibrarySystem.Tests`**: اختبارات الوحدة والتكامل الآلية (xUnit).
* **`docs/`**: وثائق المعمارية وقاعدة البيانات، بما في ذلك مخطط المخطط (`docs/diagram-database.png` / `docs/erd.md` /`docs/erd.png`).

### طريقة التشغيل

#### المتطلبات الأساسية

* حزمة .NET 10 SDK
* SQL Server (`localhost\SQLEXPRESS`) وبرنامج SQL Server Management Studio (SSMS)
* Visual Studio 2026 (اختياري للتطوير عبر بيئة متكاملة)

#### الإعداد والتنفيذ

1. **ضبط سلسلة الاتصال**: تأكد من أن `ConnectionStrings:DefaultConnection` في `src/LibrarySystem.Web/appsettings.json` يشير إلى `localhost\SQLEXPRESS` (`LibrarySystemDb`).
2. **الاستعادة والبناء**:
```powershell
dotnet restore
dotnet build

```


3. **تطبيق هجرات قاعدة البيانات**:
```powershell
dotnet ef database update --project src/LibrarySystem.Infrastructure --startup-project src/LibrarySystem.Web

```


ينشئ قاعدة البيانات `LibrarySystemDb` ويطبق الهجرات المعلقة (مثل `InitialCreate`) لإنشاء الجداول والمفاتيح والفهارس والقيود.
4. **تشغيل الاختبارات وبدء تطبيق الويب**:
```powershell
dotnet test
dotnet run --project src/LibrarySystem.Web

```



### بيانات دخول المسؤول (User Secrets)

لا تقم بإضافة بيانات الدخول الحقيقية إلى مستودع الكود. اضبط حساب المسؤول الأولي محلياً باستخدام `.NET User Secrets`:

```powershell
dotnet user-secrets init --project src/LibrarySystem.Web
dotnet user-secrets set "SeedAdmin:Email" "admin@librarysystem.local" --project src/LibrarySystem.Web
dotnet user-secrets set "SeedAdmin:Password" "<YourStrongPassword>" --project src/LibrarySystem.Web
dotnet user-secrets set "SeedAdmin:FullName" "System Admin" --project src/LibrarySystem.Web

```

### حسابات التجربة والاختبار (بيئة التطوير فقط)

يعمل بذر البيانات التجريبية **في بيئة التطوير (`Development`) فقط**. إعادة تشغيل التطبيق لا تكرر السجلات، ويُتخطى البذر في بيئة الإنتاج (`Production`).

| الدور | البريد الإلكتروني | كلمة المرور |
| --- | --- | --- |
| مدير (Admin) | `admin@librarysystem.local` | `YourStrongPassword123!` |
| مستخدم تجريبي | `drew@123.com` | `Drew123123` |
| مستخدم تجريبي | `san23@gmail.com` | `QWERTYuiop123` |

### تغيير اللغة

استخدم قائمة اللغة في شريط التنقل العلوي للتبديل بين **الإنجليزية (`en`)** و**العربية (`ar` – RTL)** و**الفرنسية (`fr`)**.

### مخطط قاعدة البيانات

[`docs/diagram-database.png`]
[`docs/erd.md`]
[`docs/erd.png`]

### لقطات الشاشة

[`docs/screenshots/book-details.png`]
[`docs/screenshots/book-paged.png`]
[`docs/screenshots/dashboard-ar.png`]
[`docs/screenshots/dashboard-en.png`]
[`docs/screenshots/dashboard-fr.png`]
[`docs/screenshots/loans-overdue.png`]
[`docs/screenshots/users.png`]
---

## Français

Un système de gestion de bibliothèque en couches sous **.NET 10.0**, développé avec la **Clean Architecture**, les principes **Domain-Driven Design (DDD)** et **Entity Framework Core** avec **SQL Server**.

### Objectif

Library System modélise les opérations métier d'une bibliothèque—gestion des catégories, auteurs, livres, prêts et mouvements de stock—tout en protégeant les invariants métier dans la couche domaine grâce aux propriétés `private set`, aux méthodes de domaine et à `DomainException` avec `DomainErrorCodes`.

### Couches du Projet

* **`src/LibrarySystem.Domain`** : Entités métier pures (`Category`, `Author`, `Book`, `Loan`, `StockMovement`), exceptions de domaine (`DomainException`, `DomainErrorCodes`) et règles métier sans dépendance externe.
* **`src/LibrarySystem.Application`** : Couche applicative pour les cas d'usage, contrats de services et orchestration.
* **`src/LibrarySystem.Infrastructure`** : Couche de persistance utilisant EF Core (`LibraryDbContext`), configurations `IEntityTypeConfiguration<T>` (longueurs max, index ISBN unique, clés étrangères et contraintes sur les exemplaires) et migrations EF Core.
* **`src/LibrarySystem.Web`** : Point d'entrée ASP.NET Core MVC (`Program.cs`, `appsettings.json`), vues, localisation (`en`, `ar`, `fr`), contrôleurs et enregistrement de `LibraryDbContext`.
* **`tests/LibrarySystem.Tests`** : Tests unitaires et d'intégration automatisés (xUnit).
* **`docs/`** : Documentation d'architecture et de base de données, incluant le schéma (`docs/diagram-database.png` / `docs/erd.md` / `docs/erd.png`).

### Installation et Lancement

#### Prérequis

* SDK .NET 10
* SQL Server (`localhost\SQLEXPRESS`) et SQL Server Management Studio (SSMS)
* Visual Studio 2026 (optionnel)

#### Configuration et Exécution

1. **Configurer la chaîne de connexion** : Vérifiez que `ConnectionStrings:DefaultConnection` dans `src/LibrarySystem.Web/appsettings.json` pointe vers `localhost\SQLEXPRESS` (`LibrarySystemDb`).
2. **Restaurer et compiler** :
```powershell
dotnet restore
dotnet build

```


3. **Appliquer les migrations de base de données** :
```powershell
dotnet ef database update --project src/LibrarySystem.Infrastructure --startup-project src/LibrarySystem.Web

```


Crée la base de données `LibrarySystemDb` et applique les migrations en attente (telles que `InitialCreate`) pour créer les tables, clés, index et contraintes.
4. **Exécuter les tests et lancer l'application** :
```powershell
dotnet test
dotnet run --project src/LibrarySystem.Web

```



### Identifiants Admin Initialisés (User Secrets)

Ne commitez **pas** d'identifiants réels dans le dépôt. Configurez le compte administrateur localement avec `.NET User Secrets` :

```powershell
dotnet user-secrets init --project src/LibrarySystem.Web
dotnet user-secrets set "SeedAdmin:Email" "admin@librarysystem.local" --project src/LibrarySystem.Web
dotnet user-secrets set "SeedAdmin:Password" "<YourStrongPassword>" --project src/LibrarySystem.Web
dotnet user-secrets set "SeedAdmin:FullName" "System Admin" --project src/LibrarySystem.Web

```

### Comptes de Démonstration / Test (Development uniquement)

L'initialisation de démonstration s'exécute **uniquement en environnement `Development`**. Un redémarrage ne duplique pas les données et elle est ignorée en `Production`.

| Rôle | E-mail | Mot de passe |
| --- | --- | --- |
| Admin | `admin@librarysystem.local` | `YourStrongPassword123!` |
| Utilisateur de test | `drew@123.com` | `Drew123123` |
| Utilisateur de test | `san23@gmail.com` | `QWERTYuiop123` |

### Changement de Langue

Utilisez le menu déroulant dans la barre de navigation supérieure pour basculer entre **Anglais (`en`)**, **Arabe (`ar` – RTL)** et **Français (`fr`)**.

### Schéma de la Base de Données

[`docs/diagram-database.png`]
[`docs/erd.md`]
[`docs/erd.png`]

### Captures d'écran

[`docs/screenshots/book-details.png`]
[`docs/screenshots/book-paged.png`]
[`docs/screenshots/dashboard-ar.png`]
[`docs/screenshots/dashboard-en.png`]
[`docs/screenshots/dashboard-fr.png`]
[`docs/screenshots/loans-overdue.png`]
[`docs/screenshots/users.png`]

```