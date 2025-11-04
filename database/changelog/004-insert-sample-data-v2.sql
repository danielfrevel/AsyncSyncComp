--liquibase formatted sql
--changeset frevel:insert-sample-data-v2
-- Insert sample data into Products and Orders table using reliable approach

-- Insert 10,000 products using recursive CTE
WITH ProductNumbers AS (
    SELECT 1 as num
    UNION ALL
    SELECT num + 1
    FROM ProductNumbers
    WHERE num < 10000
)
INSERT INTO Products (Name, Description, Price, CategoryId, CreatedDate)
SELECT 
    'Product ' + RIGHT('00000' + CAST(num AS VARCHAR(5)), 5) as Name,
    'High-quality product #' + CAST(num AS VARCHAR(10)) + 
    ' featuring advanced technology and exceptional performance. Perfect for professional use.' as Description,
    ROUND(RAND(CHECKSUM(NEWID())) * 990 + 10, 2) as Price, -- Random price between $10-$1000
    (num % 10) + 1 as CategoryId, -- Categories 1-10
    DATEADD(day, -CAST(RAND(CHECKSUM(NEWID())) * 365 AS INT), GETDATE()) as CreatedDate -- Random date within last year
FROM ProductNumbers
OPTION (MAXRECURSION 10000);

-- Update statistics for optimal query performance
UPDATE STATISTICS Products;
UPDATE STATISTICS Orders;

--changeset frevel:insert-orders-v2
-- Insert 50,000 orders using system table cross join approach
WITH OrderNumbers AS (
SELECT 1 as num
    UNION ALL
    SELECT num + 1
    FROM OrderNumbers
    WHERE num < 10000
)
INSERT INTO Orders (ProductId, Quantity, OrderDate, CustomerId)
SELECT 
    (SELECT TOP 1 Id FROM Products ORDER BY NEWID()) as ProductId, -- Random ProductId between 1-10000
    ABS(CHECKSUM(NEWID())) % 10 + 1 as Quantity, -- Random quantity 1-10
    DATEADD(day, -ABS(CHECKSUM(NEWID())) % 180, GETDATE()) as OrderDate, -- Random date within last 6 months
    ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) % 5000 + 1 as CustomerId -- Cycle through 5000 customers
FROM OrderNumbers
OPTION (MAXRECURSION 10000);



-- Update statistics for optimal query performance
UPDATE STATISTICS Orders;

