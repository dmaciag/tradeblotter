DROP PROCEDURE IF EXISTS dbo.TradeRecordInsert_sp;
GO

CREATE PROCEDURE dbo.TradeRecordInsert_sp
    @Symbol    VARCHAR(200),
    @Side      VARCHAR(20),
    @Quantity  BIGINT,
    @Price     DECIMAL(18,4),
    @Timestamp DATETIME2,
    @Id        INT = NULL OUTPUT
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.TradeRecord (Symbol, Side, Quantity, Price, [Timestamp])
    VALUES (@Symbol, @Side, @Quantity, @Price, @Timestamp);

    SET @Id = SCOPE_IDENTITY();
END;
