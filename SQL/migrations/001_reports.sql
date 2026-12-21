/* ============================================================
   EYLÜL MARKET - MIGRATION 001: SATIŞ RAPORLARI
   ------------------------------------------------------------
   Bu script, daha önce kurulmuş olan MarketDB veri tabanına
   "Raporlar" sekmesinin kullandığı 3 stored procedure'ü ekler.
   Tablolara ve mevcut verilere dokunmaz; tekrar çalıştırılabilir.

   Çalıştırma (komut satırı):
     sqlcmd -S . -E -d MarketDB -f 65001 -b -i SQL\migrations\001_reports.sql
   ============================================================ */

USE MarketDB;
GO

SET QUOTED_IDENTIFIER ON;
SET ANSI_NULLS ON;
GO

IF OBJECT_ID('dbo.sp_new_report_SalesSummary', 'P')   IS NOT NULL DROP PROCEDURE dbo.sp_new_report_SalesSummary;
GO
IF OBJECT_ID('dbo.sp_new_report_TopProducts', 'P')    IS NOT NULL DROP PROCEDURE dbo.sp_new_report_TopProducts;
GO
IF OBJECT_ID('dbo.sp_new_report_CategorySales', 'P')  IS NOT NULL DROP PROCEDURE dbo.sp_new_report_CategorySales;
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

PRINT 'Migration 001 tamamlandi: 3 satis raporu stored procedure''u hazir.';
GO
