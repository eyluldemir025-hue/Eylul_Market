

USE master;
GO

IF DB_ID('MarketDB') IS NULL
BEGIN
    CREATE DATABASE MarketDB;
END
GO

USE MarketDB;
GO

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID('dbo.sp_new_insert_Table_Sales', 'P')      IS NOT NULL DROP PROCEDURE dbo.sp_new_insert_Table_Sales;
IF OBJECT_ID('dbo.sp_new_select_Table_Sales', 'P')      IS NOT NULL DROP PROCEDURE dbo.sp_new_select_Table_Sales;
IF OBJECT_ID('dbo.sp_new_update_Table_Sales', 'P')      IS NOT NULL DROP PROCEDURE dbo.sp_new_update_Table_Sales;
IF OBJECT_ID('dbo.sp_new_delete_Table_Sales', 'P')      IS NOT NULL DROP PROCEDURE dbo.sp_new_delete_Table_Sales;

IF OBJECT_ID('dbo.sp_new_insert_Table_Employees', 'P')  IS NOT NULL DROP PROCEDURE dbo.sp_new_insert_Table_Employees;
IF OBJECT_ID('dbo.sp_new_select_Table_Employees', 'P')  IS NOT NULL DROP PROCEDURE dbo.sp_new_select_Table_Employees;
IF OBJECT_ID('dbo.sp_new_update_Table_Employees', 'P')  IS NOT NULL DROP PROCEDURE dbo.sp_new_update_Table_Employees;
IF OBJECT_ID('dbo.sp_new_delete_Table_Employees', 'P')  IS NOT NULL DROP PROCEDURE dbo.sp_new_delete_Table_Employees;

IF OBJECT_ID('dbo.sp_new_insert_Table_Customers', 'P')  IS NOT NULL DROP PROCEDURE dbo.sp_new_insert_Table_Customers;
IF OBJECT_ID('dbo.sp_new_select_Table_Customers', 'P')  IS NOT NULL DROP PROCEDURE dbo.sp_new_select_Table_Customers;
IF OBJECT_ID('dbo.sp_new_update_Table_Customers', 'P')  IS NOT NULL DROP PROCEDURE dbo.sp_new_update_Table_Customers;
IF OBJECT_ID('dbo.sp_new_delete_Table_Customers', 'P')  IS NOT NULL DROP PROCEDURE dbo.sp_new_delete_Table_Customers;

IF OBJECT_ID('dbo.sp_new_insert_Table_Products', 'P')   IS NOT NULL DROP PROCEDURE dbo.sp_new_insert_Table_Products;
IF OBJECT_ID('dbo.sp_new_select_Table_Products', 'P')   IS NOT NULL DROP PROCEDURE dbo.sp_new_select_Table_Products;
IF OBJECT_ID('dbo.sp_new_update_Table_Products', 'P')   IS NOT NULL DROP PROCEDURE dbo.sp_new_update_Table_Products;
IF OBJECT_ID('dbo.sp_new_delete_Table_Products', 'P')   IS NOT NULL DROP PROCEDURE dbo.sp_new_delete_Table_Products;

IF OBJECT_ID('dbo.sp_new_insert_Table_Categories', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_new_insert_Table_Categories;
IF OBJECT_ID('dbo.sp_new_select_Table_Categories', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_new_select_Table_Categories;
IF OBJECT_ID('dbo.sp_new_update_Table_Categories', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_new_update_Table_Categories;
IF OBJECT_ID('dbo.sp_new_delete_Table_Categories', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_new_delete_Table_Categories;

IF OBJECT_ID('dbo.sp_new_report_SalesSummary', 'P')      IS NOT NULL DROP PROCEDURE dbo.sp_new_report_SalesSummary;
IF OBJECT_ID('dbo.sp_new_report_TopProducts', 'P')      IS NOT NULL DROP PROCEDURE dbo.sp_new_report_TopProducts;
IF OBJECT_ID('dbo.sp_new_report_CategorySales', 'P')    IS NOT NULL DROP PROCEDURE dbo.sp_new_report_CategorySales;

IF OBJECT_ID('dbo.sp_new_report_StockSummary', 'P')     IS NOT NULL DROP PROCEDURE dbo.sp_new_report_StockSummary;
IF OBJECT_ID('dbo.sp_new_report_LowStock', 'P')         IS NOT NULL DROP PROCEDURE dbo.sp_new_report_LowStock;
IF OBJECT_ID('dbo.sp_new_add_stock_Table_Products', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_new_add_stock_Table_Products;

IF OBJECT_ID('dbo.Table_Sales', 'U')      IS NOT NULL DROP TABLE dbo.Table_Sales;
IF OBJECT_ID('dbo.Table_Products', 'U')   IS NOT NULL DROP TABLE dbo.Table_Products;
IF OBJECT_ID('dbo.Table_Categories', 'U') IS NOT NULL DROP TABLE dbo.Table_Categories;
IF OBJECT_ID('dbo.Table_Customers', 'U')  IS NOT NULL DROP TABLE dbo.Table_Customers;
IF OBJECT_ID('dbo.Table_Employees', 'U')  IS NOT NULL DROP TABLE dbo.Table_Employees;
GO


CREATE TABLE dbo.Table_Categories
(
    category_id   INT IDENTITY(1,1) NOT NULL,
    category_name NVARCHAR(100)     NOT NULL,
    CONSTRAINT PK_Table_Categories PRIMARY KEY (category_id),
    CONSTRAINT UQ_Table_Categories_Name UNIQUE (category_name)
);
GO

CREATE TABLE dbo.Table_Products
(
    product_id    INT IDENTITY(1,1) NOT NULL,
    product_name  NVARCHAR(150)     NOT NULL,
    category_id   INT               NOT NULL,
    product_price DECIMAL(10,2)     NOT NULL,
    product_stock INT               NOT NULL,
    CONSTRAINT PK_Table_Products PRIMARY KEY (product_id),
    CONSTRAINT FK_Table_Products_Categories FOREIGN KEY (category_id)
        REFERENCES dbo.Table_Categories (category_id),
    CONSTRAINT CK_Table_Products_Price CHECK (product_price >= 0),
    CONSTRAINT CK_Table_Products_Stock CHECK (product_stock >= 0)
);
GO

CREATE TABLE dbo.Table_Customers
(
    customer_id      INT IDENTITY(1,1) NOT NULL,
    customer_name    NVARCHAR(100)     NOT NULL,
    customer_surname NVARCHAR(100)     NOT NULL,
    customer_tel     NVARCHAR(20)      NOT NULL,
    customer_mail    NVARCHAR(150)     NULL,
    CONSTRAINT PK_Table_Customers PRIMARY KEY (customer_id)
);
GO

CREATE TABLE dbo.Table_Employees
(
    employee_id      INT IDENTITY(1,1) NOT NULL,
    employee_name    NVARCHAR(100)     NOT NULL,
    employee_surname NVARCHAR(100)     NOT NULL,
    employee_tel     NVARCHAR(20)      NOT NULL,
    employee_salary  DECIMAL(10,2)     NOT NULL,
    CONSTRAINT PK_Table_Employees PRIMARY KEY (employee_id),
    CONSTRAINT CK_Table_Employees_Salary CHECK (employee_salary >= 0)
);
GO

CREATE TABLE dbo.Table_Sales
(
    sale_id         INT IDENTITY(1,1) NOT NULL,
    product_id      INT               NOT NULL,
    customer_id     INT               NOT NULL,
    employee_id     INT               NOT NULL,
    sale_quantity   INT               NOT NULL,
    sale_unit_price DECIMAL(10,2)     NOT NULL,
    sale_date       DATETIME          NOT NULL,
    sale_total      AS (sale_quantity * sale_unit_price) PERSISTED,
    CONSTRAINT PK_Table_Sales PRIMARY KEY (sale_id),
    CONSTRAINT FK_Table_Sales_Products FOREIGN KEY (product_id)
        REFERENCES dbo.Table_Products (product_id),
    CONSTRAINT FK_Table_Sales_Customers FOREIGN KEY (customer_id)
        REFERENCES dbo.Table_Customers (customer_id),
    CONSTRAINT FK_Table_Sales_Employees FOREIGN KEY (employee_id)
        REFERENCES dbo.Table_Employees (employee_id),
    CONSTRAINT CK_Table_Sales_Quantity CHECK (sale_quantity > 0),
    CONSTRAINT CK_Table_Sales_Price CHECK (sale_unit_price >= 0)
);
GO

INSERT INTO dbo.Table_Categories (category_name) VALUES
    (N'İçecek'),
    (N'Atıştırmalık'),
    (N'Temizlik'),
    (N'Süt Ürünleri'),
    (N'Meyve-Sebze');
GO

INSERT INTO dbo.Table_Products (product_name, category_id, product_price, product_stock) VALUES
    (N'Su 0,5 L',            1,  5.00, 100),
    (N'Kola 1 L',            1, 25.00,  50),
    (N'Cips 150 g',          2, 20.00,  80),
    (N'Çikolata 80 g',       2, 15.00, 120),
    (N'Bulaşık Deterjanı',   3, 45.00,  40),
    (N'Süt 1 L',             4, 22.00,  60),
    (N'Yoğurt 1 kg',         4, 35.00,  30),
    (N'Elma 1 kg',           5, 18.00,  75);
GO

INSERT INTO dbo.Table_Customers (customer_name, customer_surname, customer_tel, customer_mail) VALUES
    (N'Ahmet',  N'Yılmaz', N'05321112233', N'ahmet.yilmaz@mail.com'),
    (N'Ayşe',   N'Demir',  N'05332223344', N'ayse.demir@mail.com'),
    (N'Mehmet', N'Kaya',   N'05343334455', N'mehmet.kaya@mail.com'),
    (N'Zeynep', N'Çelik',  N'05354445566', N'zeynep.celik@mail.com');
GO

INSERT INTO dbo.Table_Employees (employee_name, employee_surname, employee_tel, employee_salary) VALUES
    (N'Ali',   N'Vural', N'05556667788', 25000.00),
    (N'Fatma', N'Şahin', N'05567778899', 27500.00),
    (N'Emre',  N'Aydın', N'05578889900', 26000.00);
GO

INSERT INTO dbo.Table_Sales (product_id, customer_id, employee_id, sale_quantity, sale_unit_price, sale_date) VALUES
    (1, 1, 1, 2,  5.00, '2026-12-10 10:15:00'),
    (6, 2, 2, 1, 22.00, '2026-12-11 14:30:00'),
    (3, 3, 3, 3, 20.00, '2026-12-12 16:45:00'),
    (8, 4, 1, 2, 18.00, '2026-12-13 11:05:00');
GO



CREATE PROCEDURE dbo.sp_new_insert_Table_Categories
    @category_name NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    IF LTRIM(RTRIM(@category_name)) = ''
    BEGIN
        THROW 50001, 'Kategori adı boş olamaz.', 1;
    END

    INSERT INTO dbo.Table_Categories (category_name)
    VALUES (LTRIM(RTRIM(@category_name)));
END
GO

CREATE PROCEDURE dbo.sp_new_select_Table_Categories
AS
BEGIN
    SET NOCOUNT ON;

    SELECT category_id, category_name
    FROM dbo.Table_Categories
    ORDER BY category_name;
END
GO

CREATE PROCEDURE dbo.sp_new_update_Table_Categories
    @category_id   INT,
    @category_name NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    IF LTRIM(RTRIM(@category_name)) = ''
    BEGIN
        THROW 50002, 'Kategori adı boş olamaz.', 1;
    END

    UPDATE dbo.Table_Categories
    SET category_name = LTRIM(RTRIM(@category_name))
    WHERE category_id = @category_id;
END
GO

CREATE PROCEDURE dbo.sp_new_delete_Table_Categories
    @category_id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Table_Products WHERE category_id = @category_id)
    BEGIN
        THROW 50003, 'Bu kategoriye ait ürünler var. Önce ürünleri siliniz.', 1;
    END

    DELETE FROM dbo.Table_Categories WHERE category_id = @category_id;
END
GO


CREATE PROCEDURE dbo.sp_new_insert_Table_Products
    @product_name  NVARCHAR(150),
    @category_id   INT,
    @product_price DECIMAL(10,2),
    @product_stock INT
AS
BEGIN
    SET NOCOUNT ON;

    IF LTRIM(RTRIM(@product_name)) = ''
    BEGIN
        THROW 50004, 'Ürün adı boş olamaz.', 1;
    END

    IF @product_price < 0 OR @product_stock < 0
    BEGIN
        THROW 50005, 'Fiyat ve stok negatif olamaz.', 1;
    END

    INSERT INTO dbo.Table_Products (product_name, category_id, product_price, product_stock)
    VALUES (LTRIM(RTRIM(@product_name)), @category_id, @product_price, @product_stock);
END
GO

CREATE PROCEDURE dbo.sp_new_select_Table_Products
AS
BEGIN
    SET NOCOUNT ON;

    SELECT p.product_id,
           p.product_name,
           c.category_name,
           p.product_price,
           p.product_stock
    FROM dbo.Table_Products p
    INNER JOIN dbo.Table_Categories c ON c.category_id = p.category_id
    ORDER BY p.product_name;
END
GO

CREATE PROCEDURE dbo.sp_new_update_Table_Products
    @product_id    INT,
    @product_name  NVARCHAR(150),
    @category_id   INT,
    @product_price DECIMAL(10,2),
    @product_stock INT
AS
BEGIN
    SET NOCOUNT ON;

    IF LTRIM(RTRIM(@product_name)) = ''
    BEGIN
        THROW 50006, 'Ürün adı boş olamaz.', 1;
    END

    IF @product_price < 0 OR @product_stock < 0
    BEGIN
        THROW 50007, 'Fiyat ve stok negatif olamaz.', 1;
    END

    UPDATE dbo.Table_Products
    SET product_name  = LTRIM(RTRIM(@product_name)),
        category_id   = @category_id,
        product_price = @product_price,
        product_stock = @product_stock
    WHERE product_id = @product_id;
END
GO

CREATE PROCEDURE dbo.sp_new_delete_Table_Products
    @product_id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Table_Sales WHERE product_id = @product_id)
    BEGIN
        THROW 50008, 'Bu ürüne ait satış kayıtları var. Önce satışları siliniz.', 1;
    END

    DELETE FROM dbo.Table_Products WHERE product_id = @product_id;
END
GO


CREATE PROCEDURE dbo.sp_new_insert_Table_Customers
    @customer_name    NVARCHAR(100),
    @customer_surname NVARCHAR(100),
    @customer_tel     NVARCHAR(20),
    @customer_mail    NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;

    IF LTRIM(RTRIM(@customer_name)) = '' OR LTRIM(RTRIM(@customer_surname)) = ''
    BEGIN
        THROW 50009, 'Müşteri adı ve soyadı boş olamaz.', 1;
    END

    INSERT INTO dbo.Table_Customers (customer_name, customer_surname, customer_tel, customer_mail)
    VALUES (LTRIM(RTRIM(@customer_name)), LTRIM(RTRIM(@customer_surname)),
            LTRIM(RTRIM(@customer_tel)), LTRIM(RTRIM(@customer_mail)));
END
GO

CREATE PROCEDURE dbo.sp_new_select_Table_Customers
AS
BEGIN
    SET NOCOUNT ON;

    SELECT customer_id,
           customer_name,
           customer_surname,
           customer_tel,
           customer_mail
    FROM dbo.Table_Customers
    ORDER BY customer_name, customer_surname;
END
GO

CREATE PROCEDURE dbo.sp_new_update_Table_Customers
    @customer_id      INT,
    @customer_name    NVARCHAR(100),
    @customer_surname NVARCHAR(100),
    @customer_tel     NVARCHAR(20),
    @customer_mail    NVARCHAR(150)
AS
BEGIN
    SET NOCOUNT ON;

    IF LTRIM(RTRIM(@customer_name)) = '' OR LTRIM(RTRIM(@customer_surname)) = ''
    BEGIN
        THROW 50010, 'Müşteri adı ve soyadı boş olamaz.', 1;
    END

    UPDATE dbo.Table_Customers
    SET customer_name    = LTRIM(RTRIM(@customer_name)),
        customer_surname = LTRIM(RTRIM(@customer_surname)),
        customer_tel     = LTRIM(RTRIM(@customer_tel)),
        customer_mail    = LTRIM(RTRIM(@customer_mail))
    WHERE customer_id = @customer_id;
END
GO

CREATE PROCEDURE dbo.sp_new_delete_Table_Customers
    @customer_id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Table_Sales WHERE customer_id = @customer_id)
    BEGIN
        THROW 50011, 'Bu müşteriye ait satış kayıtları var. Önce satışları siliniz.', 1;
    END

    DELETE FROM dbo.Table_Customers WHERE customer_id = @customer_id;
END
GO


CREATE PROCEDURE dbo.sp_new_insert_Table_Employees
    @employee_name    NVARCHAR(100),
    @employee_surname NVARCHAR(100),
    @employee_tel     NVARCHAR(20),
    @employee_salary  DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF LTRIM(RTRIM(@employee_name)) = '' OR LTRIM(RTRIM(@employee_surname)) = ''
    BEGIN
        THROW 50012, 'Personel adı ve soyadı boş olamaz.', 1;
    END

    IF @employee_salary < 0
    BEGIN
        THROW 50013, 'Maaş negatif olamaz.', 1;
    END

    INSERT INTO dbo.Table_Employees (employee_name, employee_surname, employee_tel, employee_salary)
    VALUES (LTRIM(RTRIM(@employee_name)), LTRIM(RTRIM(@employee_surname)),
            LTRIM(RTRIM(@employee_tel)), @employee_salary);
END
GO

CREATE PROCEDURE dbo.sp_new_select_Table_Employees
AS
BEGIN
    SET NOCOUNT ON;

    SELECT employee_id,
           employee_name,
           employee_surname,
           employee_tel,
           employee_salary
    FROM dbo.Table_Employees
    ORDER BY employee_name, employee_surname;
END
GO

CREATE PROCEDURE dbo.sp_new_update_Table_Employees
    @employee_id      INT,
    @employee_name    NVARCHAR(100),
    @employee_surname NVARCHAR(100),
    @employee_tel     NVARCHAR(20),
    @employee_salary  DECIMAL(10,2)
AS
BEGIN
    SET NOCOUNT ON;

    IF LTRIM(RTRIM(@employee_name)) = '' OR LTRIM(RTRIM(@employee_surname)) = ''
    BEGIN
        THROW 50014, 'Personel adı ve soyadı boş olamaz.', 1;
    END

    IF @employee_salary < 0
    BEGIN
        THROW 50015, 'Maaş negatif olamaz.', 1;
    END

    UPDATE dbo.Table_Employees
    SET employee_name    = LTRIM(RTRIM(@employee_name)),
        employee_surname = LTRIM(RTRIM(@employee_surname)),
        employee_tel     = LTRIM(RTRIM(@employee_tel)),
        employee_salary  = @employee_salary
    WHERE employee_id = @employee_id;
END
GO

CREATE PROCEDURE dbo.sp_new_delete_Table_Employees
    @employee_id INT
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.Table_Sales WHERE employee_id = @employee_id)
    BEGIN
        THROW 50016, 'Bu personele ait satış kayıtları var. Önce satışları siliniz.', 1;
    END

    DELETE FROM dbo.Table_Employees WHERE employee_id = @employee_id;
END
GO


CREATE PROCEDURE dbo.sp_new_insert_Table_Sales
    @product_id      INT,
    @customer_id     INT,
    @employee_id     INT,
    @sale_quantity   INT,
    @sale_unit_price DECIMAL(10,2),
    @sale_date       DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    IF @sale_quantity <= 0
    BEGIN
        THROW 50017, 'Satış adedi 0''dan büyük olmalıdır.', 1;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @stock INT;

        SELECT @stock = product_stock
        FROM dbo.Table_Products
        WHERE product_id = @product_id;

        IF @stock IS NULL
        BEGIN
            THROW 50018, 'Seçilen ürün bulunamadı.', 1;
        END

        IF @stock < @sale_quantity
        BEGIN
            THROW 50019, 'Yetersiz stok! Satış yapılamadı.', 1;
        END

        INSERT INTO dbo.Table_Sales
            (product_id, customer_id, employee_id, sale_quantity, sale_unit_price, sale_date)
        VALUES
            (@product_id, @customer_id, @employee_id, @sale_quantity, @sale_unit_price, @sale_date);

        UPDATE dbo.Table_Products
        SET product_stock = product_stock - @sale_quantity
        WHERE product_id = @product_id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO

CREATE PROCEDURE dbo.sp_new_select_Table_Sales
AS
BEGIN
    SET NOCOUNT ON;

    SELECT s.sale_id,
           p.product_name,
           c.customer_name + ' ' + c.customer_surname AS customer_fullname,
           e.employee_name + ' ' + e.employee_surname AS employee_fullname,
           s.sale_quantity,
           s.sale_unit_price,
           s.sale_total,
           s.sale_date
    FROM dbo.Table_Sales s
    INNER JOIN dbo.Table_Products  p ON p.product_id  = s.product_id
    INNER JOIN dbo.Table_Customers c ON c.customer_id = s.customer_id
    INNER JOIN dbo.Table_Employees e ON e.employee_id = s.employee_id
    ORDER BY s.sale_date DESC, s.sale_id DESC;
END
GO

CREATE PROCEDURE dbo.sp_new_update_Table_Sales
    @sale_id         INT,
    @product_id      INT,
    @customer_id     INT,
    @employee_id     INT,
    @sale_quantity   INT,
    @sale_unit_price DECIMAL(10,2),
    @sale_date       DATETIME
AS
BEGIN
    SET NOCOUNT ON;

    IF @sale_quantity <= 0
    BEGIN
        THROW 50020, 'Satış adedi 0''dan büyük olmalıdır.', 1;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @old_product_id INT, @old_quantity INT, @stock INT;

        SELECT @old_product_id = product_id,
               @old_quantity   = sale_quantity
        FROM dbo.Table_Sales
        WHERE sale_id = @sale_id;

        IF @old_product_id IS NULL
        BEGIN
            THROW 50021, 'Güncellenecek satış kaydı bulunamadı.', 1;
        END

        UPDATE dbo.Table_Products
        SET product_stock = product_stock + @old_quantity
        WHERE product_id = @old_product_id;

        SELECT @stock = product_stock
        FROM dbo.Table_Products
        WHERE product_id = @product_id;

        IF @stock IS NULL
        BEGIN
            THROW 50022, 'Seçilen ürün bulunamadı.', 1;
        END

        IF @stock < @sale_quantity
        BEGIN
            THROW 50023, 'Yetersiz stok! Güncelleme yapılamadı.', 1;
        END

        UPDATE dbo.Table_Sales
        SET product_id      = @product_id,
            customer_id     = @customer_id,
            employee_id     = @employee_id,
            sale_quantity   = @sale_quantity,
            sale_unit_price = @sale_unit_price,
            sale_date       = @sale_date
        WHERE sale_id = @sale_id;

        UPDATE dbo.Table_Products
        SET product_stock = product_stock - @sale_quantity
        WHERE product_id = @product_id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO

CREATE PROCEDURE dbo.sp_new_delete_Table_Sales
    @sale_id INT
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @product_id INT, @quantity INT;

        SELECT @product_id = product_id,
               @quantity   = sale_quantity
        FROM dbo.Table_Sales
        WHERE sale_id = @sale_id;

        IF @product_id IS NULL
        BEGIN
            THROW 50024, 'Silinecek satış kaydı bulunamadı.', 1;
        END

        DELETE FROM dbo.Table_Sales WHERE sale_id = @sale_id;

        UPDATE dbo.Table_Products
        SET product_stock = product_stock + @quantity
        WHERE product_id = @product_id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO


CREATE PROCEDURE dbo.sp_new_report_SalesSummary
    @start_date  DATETIME,
    @end_date    DATETIME,
    @category_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        COUNT(s.sale_id) AS total_sales_count,
        ISNULL(SUM(s.sale_quantity), 0) AS total_quantity,
        CAST(ISNULL(SUM(s.sale_total), 0) AS DECIMAL(12,2)) AS total_revenue,
        CAST(ISNULL(AVG(CAST(s.sale_total AS DECIMAL(12,2))), 0) AS DECIMAL(12,2)) AS average_sale
    FROM dbo.Table_Sales AS s
    INNER JOIN dbo.Table_Products AS p ON p.product_id = s.product_id
    WHERE s.sale_date >= @start_date
      AND s.sale_date < DATEADD(DAY, 1, CAST(@end_date AS DATE))
      AND (@category_id IS NULL OR p.category_id = @category_id);
END
GO

CREATE PROCEDURE dbo.sp_new_report_TopProducts
    @start_date  DATETIME,
    @end_date    DATETIME,
    @category_id INT = NULL,
    @top_count   INT = 5
AS
BEGIN
    SET NOCOUNT ON;

    IF @top_count IS NULL OR @top_count <= 0
        SET @top_count = 5;

    SELECT TOP (@top_count)
        p.product_name AS [Ürün],
        c.category_name AS [Kategori],
        SUM(s.sale_quantity) AS [Satış Adedi],
        CAST(SUM(s.sale_total) AS DECIMAL(12,2)) AS [Toplam Tutar TL]
    FROM dbo.Table_Sales AS s
    INNER JOIN dbo.Table_Products AS p ON p.product_id = s.product_id
    INNER JOIN dbo.Table_Categories AS c ON c.category_id = p.category_id
    WHERE s.sale_date >= @start_date
      AND s.sale_date < DATEADD(DAY, 1, CAST(@end_date AS DATE))
      AND (@category_id IS NULL OR p.category_id = @category_id)
    GROUP BY p.product_name, c.category_name
    ORDER BY SUM(s.sale_quantity) DESC, SUM(s.sale_total) DESC, p.product_name ASC;
END
GO

CREATE PROCEDURE dbo.sp_new_report_CategorySales
    @start_date  DATETIME,
    @end_date    DATETIME,
    @category_id INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.category_name AS [Kategori],
        COUNT(s.sale_id) AS [Satış Sayısı],
        ISNULL(SUM(s.sale_quantity), 0) AS [Satış Adedi],
        CAST(ISNULL(SUM(s.sale_total), 0) AS DECIMAL(12,2)) AS [Toplam Tutar TL]
    FROM dbo.Table_Categories AS c
    INNER JOIN dbo.Table_Products AS p ON p.category_id = c.category_id
    LEFT JOIN dbo.Table_Sales AS s
        ON s.product_id = p.product_id
       AND s.sale_date >= @start_date
       AND s.sale_date < DATEADD(DAY, 1, CAST(@end_date AS DATE))
    WHERE (@category_id IS NULL OR c.category_id = @category_id)
    GROUP BY c.category_name
    HAVING COUNT(s.sale_id) > 0
    ORDER BY [Toplam Tutar TL] DESC, c.category_name ASC;
END
GO


CREATE PROCEDURE dbo.sp_new_report_StockSummary
    @threshold INT = 50
AS
BEGIN
    SET NOCOUNT ON;

    IF @threshold IS NULL OR @threshold < 0
        SET @threshold = 0;

    SELECT
        COUNT(*) AS product_count,
        ISNULL(SUM(CASE WHEN product_stock = 0 THEN 1 ELSE 0 END), 0) AS out_of_stock_count,
        ISNULL(SUM(CASE WHEN product_stock > 0 AND product_stock <= @threshold THEN 1 ELSE 0 END), 0) AS low_stock_count,
        CAST(ISNULL(SUM(CAST(product_stock AS DECIMAL(12,2)) * product_price), 0) AS DECIMAL(14,2)) AS total_stock_value
    FROM dbo.Table_Products;
END
GO

CREATE PROCEDURE dbo.sp_new_report_LowStock
    @threshold INT = 50
AS
BEGIN
    SET NOCOUNT ON;

    IF @threshold IS NULL OR @threshold < 0
        SET @threshold = 0;

    SELECT
        p.product_id,
        p.product_name AS [Ürün],
        c.category_name AS [Kategori],
        p.product_stock AS [Stok],
        p.product_price AS [Fiyat TL],
        CASE
            WHEN p.product_stock = 0 THEN N'Tükendi'
            WHEN p.product_stock <= @threshold THEN N'Kritik'
            ELSE N'Yeterli'
        END AS [Durum]
    FROM dbo.Table_Products AS p
    INNER JOIN dbo.Table_Categories AS c ON c.category_id = p.category_id
    WHERE p.product_stock <= @threshold
    ORDER BY p.product_stock ASC, p.product_name ASC;
END
GO

CREATE PROCEDURE dbo.sp_new_add_stock_Table_Products
    @product_id INT,
    @add_stock  INT
AS
BEGIN
    SET NOCOUNT ON;

    IF @add_stock IS NULL OR @add_stock <= 0
    BEGIN
        THROW 50025, 'Eklenecek stok adedi 0''dan büyük olmalıdır.', 1;
    END

    BEGIN TRY
        BEGIN TRANSACTION;

        IF NOT EXISTS (SELECT 1 FROM dbo.Table_Products WHERE product_id = @product_id)
        BEGIN
            THROW 50026, 'Stok eklenecek ürün bulunamadı.', 1;
        END

        UPDATE dbo.Table_Products
        SET product_stock = product_stock + @add_stock
        WHERE product_id = @product_id;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH
END
GO

PRINT 'MarketDB veri tabani, 5 tablo, ornek veriler, 20 CRUD, 3 rapor ve 3 stok stored procedure''u basariyla olusturuldu.';
GO
