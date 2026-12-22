

USE MarketDB;
GO

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID('dbo.sp_new_report_StockSummary', 'P')      IS NOT NULL DROP PROCEDURE dbo.sp_new_report_StockSummary;
GO
IF OBJECT_ID('dbo.sp_new_report_LowStock', 'P')          IS NOT NULL DROP PROCEDURE dbo.sp_new_report_LowStock;
GO
IF OBJECT_ID('dbo.sp_new_add_stock_Table_Products', 'P') IS NOT NULL DROP PROCEDURE dbo.sp_new_add_stock_Table_Products;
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

PRINT 'Migration 002 tamamlandi: 3 stok uyari/islem stored procedure''u hazir.';
GO
