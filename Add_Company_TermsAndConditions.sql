-- Adds a per-shop configurable Terms & Conditions column to GP_COMPANY so the
-- same application binary can print different wording (or none) per shop.
-- Idempotent: safe to re-run.

IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.GP_COMPANY') AND name = 'CMP_TERMS'
)
BEGIN
    ALTER TABLE dbo.GP_COMPANY ADD CMP_TERMS NVARCHAR(2000) NULL;
END
GO

-- Seed existing rows with the wording that was previously hardcoded in
-- RetailSale.cs / BulkSale.cs, so existing shops see no change in their
-- printed bill until they choose to edit it via Company Master.
UPDATE dbo.GP_COMPANY
SET CMP_TERMS = N'No Exchange without Bill' + CHAR(13) + CHAR(10) +
                N'Exchange within 7 days' + CHAR(13) + CHAR(10) +
                N'Exchange within 12 PM to 4 PM only' + CHAR(13) + CHAR(10) +
                N'No Color Guarantee'
WHERE CMP_TERMS IS NULL;
GO
