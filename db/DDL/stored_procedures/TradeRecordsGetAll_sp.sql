DROP PROCEDURE IF EXISTS dbo.TradeRecordsGetAll_sp;
GO

CREATE PROCEDURE dbo.TradeRecordsGetAll_sp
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
    ORDER BY [Timestamp], Id;
END;
