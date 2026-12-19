DROP PROCEDURE IF EXISTS dbo.TradeRecordsGet_sp;
GO

CREATE PROCEDURE dbo.TradeRecordsGet_sp
    @Symbol VARCHAR(200)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        Id,
        Symbol,
        Side,
        Quantity,
        Price,
        [Timestamp]
    FROM dbo.TradeRecord
    WHERE Symbol = @Symbol
    ORDER BY [Timestamp], Id;
END;
