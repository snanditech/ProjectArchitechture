IF OBJECT_ID(N'dbo.ApplicationLogs', N'U') IS NULL
BEGIN
    CREATE TABLE dbo.ApplicationLogs
    (
        Id UNIQUEIDENTIFIER NOT NULL PRIMARY KEY,
        LoggedUtc DATETIMEOFFSET NOT NULL,
        Level NVARCHAR(32) NOT NULL,
        Category NVARCHAR(256) NOT NULL,
        Message NVARCHAR(MAX) NOT NULL,
        Exception NVARCHAR(MAX) NULL,
        TraceId NVARCHAR(64) NULL,
        SpanId NVARCHAR(64) NULL,
        CorrelationId NVARCHAR(128) NULL,
        RequestPath NVARCHAR(512) NULL,
        HttpMethod NVARCHAR(16) NULL,
        StatusCode INT NULL,
        UserId NVARCHAR(256) NULL,
        AdditionalDataJson NVARCHAR(MAX) NULL
    );

    CREATE INDEX IX_ApplicationLogs_LoggedUtc ON dbo.ApplicationLogs (LoggedUtc DESC);
    CREATE INDEX IX_ApplicationLogs_CorrelationId ON dbo.ApplicationLogs (CorrelationId);
    CREATE INDEX IX_ApplicationLogs_Level ON dbo.ApplicationLogs (Level, LoggedUtc DESC);
END;
