-- Adds the Reject Barcode feature: a voucher header/detail pair recording which
-- GP_BARCODE rows were rejected (and when), plus the two insert procedures used
-- to save a reject voucher. Idempotent: safe to re-run.

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('dbo.GP_REJECTVOUCHER') AND type = 'U')
BEGIN
    CREATE TABLE dbo.GP_REJECTVOUCHER
    (
        REJ_ID      INT IDENTITY(1,1) PRIMARY KEY,
        REJ_VHR     VARCHAR(50)  NOT NULL,
        REJ_DATE    DATETIME     NOT NULL,
        REJ_TOTQTY  INT          NOT NULL DEFAULT 0,
        FYR_ID      INT          NULL
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.objects WHERE object_id = OBJECT_ID('dbo.GP_REJECTVOUCHERDETAILS') AND type = 'U')
BEGIN
    CREATE TABLE dbo.GP_REJECTVOUCHERDETAILS
    (
        REJD_ID      INT IDENTITY(1,1) PRIMARY KEY,
        REJ_ID       INT           NOT NULL REFERENCES dbo.GP_REJECTVOUCHER(REJ_ID),
        BAR_CODE     VARCHAR(50)   NOT NULL,
        BAR_ITEM     VARCHAR(100)  NULL,
        BAR_CTG      VARCHAR(100)  NULL,
        BAR_SIZE     VARCHAR(20)   NULL,
        BAR_TAX      DECIMAL(5,2)  NULL,
        BAR_QTY      INT           NULL,
        BAR_MRP      DECIMAL(18,2) NULL,
        BAR_BATCHID  VARCHAR(50)   NULL
    );
END
GO

IF OBJECT_ID('dbo.sp_Insert_RejectVoucher', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Insert_RejectVoucher;
GO

CREATE PROCEDURE dbo.sp_Insert_RejectVoucher
    @REJ_VHR     VARCHAR(50),
    @REJ_DATE    DATETIME,
    @REJ_TOTQTY  INT,
    @FYR_ID      INT,
    @NEW_REJ_ID  INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.GP_REJECTVOUCHER (REJ_VHR, REJ_DATE, REJ_TOTQTY, FYR_ID)
    VALUES (@REJ_VHR, @REJ_DATE, @REJ_TOTQTY, @FYR_ID);

    SET @NEW_REJ_ID = SCOPE_IDENTITY();
END
GO

IF OBJECT_ID('dbo.sp_Insert_RejectVoucherDetails', 'P') IS NOT NULL
    DROP PROCEDURE dbo.sp_Insert_RejectVoucherDetails;
GO

CREATE PROCEDURE dbo.sp_Insert_RejectVoucherDetails
    @REJ_ID      INT,
    @BAR_CODE    VARCHAR(50),
    @BAR_ITEM    VARCHAR(100),
    @BAR_CTG     VARCHAR(100),
    @BAR_SIZE    VARCHAR(20),
    @BAR_TAX     DECIMAL(5,2),
    @BAR_QTY     INT,
    @BAR_MRP     DECIMAL(18,2),
    @BAR_BATCHID VARCHAR(50)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.GP_REJECTVOUCHERDETAILS
        (REJ_ID, BAR_CODE, BAR_ITEM, BAR_CTG, BAR_SIZE, BAR_TAX, BAR_QTY, BAR_MRP, BAR_BATCHID)
    VALUES
        (@REJ_ID, @BAR_CODE, @BAR_ITEM, @BAR_CTG, @BAR_SIZE, @BAR_TAX, @BAR_QTY, @BAR_MRP, @BAR_BATCHID);
END
GO
