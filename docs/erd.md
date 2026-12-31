# Entity Relationship Diagram
mermaid
erDiagram
AspNetUsers ||--o{ AspNetUserRoles : has
AspNetRoles ||--o{ AspNetUserRoles : has
AspNetUsers ||--o{ Loans : borrows

Categories ||--o{ Books : categorizes
    Authors ||--o{ Books : writes
    Books ||--o{ Loans : loaned_in
    Books ||--o{ StockMovements : tracks

    Books {
        int Id PK
        string Title
        string ISBN UK
        int AuthorId FK
        int CategoryId FK
        int TotalCopies
        int AvailableCopies
        byte[] RowVersion
    }
    Authors {
        int Id PK
        string Name
    }
    Categories {
        int Id PK
        string Name
    }
    Loans {
        int Id PK
        int BookId FK
        string BorrowerId FK
        DateTime BorrowedAtUtc
        DateTime DueAtUtc
        DateTime ReturnedAtUtc
    }
    StockMovements {
        int Id PK
        int BookId FK
        int QuantityDelta
        string Reason
        DateTime CreatedAtUtc
    }
