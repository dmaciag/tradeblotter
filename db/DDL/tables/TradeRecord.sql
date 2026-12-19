CREATE TABLE dbo.TradeRecord
(
    Id          INT             IDENTITY(1,1)   NOT NULL,
    Symbol      VARCHAR(200)                    NOT NULL,
    Side        VARCHAR(20)                     NOT NULL,
    Quantity    BIGINT                          NOT NULL,
    Price       DECIMAL(18,4)                   NOT NULL,
    [Timestamp] DATETIME2                       NOT NULL,
    CONSTRAINT PK_TradeRecord PRIMARY KEY CLUSTERED (Id)
);
