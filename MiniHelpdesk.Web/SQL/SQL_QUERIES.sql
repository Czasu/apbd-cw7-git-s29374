IF DB_ID('MiniHelpdesk') IS NULL
BEGIN
    CREATE DATABASE MiniHelpdesk;
END
GO

USE MiniHelpdesk;
GO

IF OBJECT_ID('dbo.TicketComments', 'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.TicketComments;
END
GO

IF OBJECT_ID('dbo.Tickets', 'U') IS NOT NULL
BEGIN
    DROP TABLE dbo.Tickets;
END
GO

CREATE TABLE dbo.Tickets
(
    Id INT IDENTITY(1,1) NOT NULL,
    Title NVARCHAR(200) NOT NULL,
    Description NVARCHAR(MAX) NOT NULL,
    Status NVARCHAR(50) NOT NULL
        CONSTRAINT DF_Tickets_Status DEFAULT N'Open',
    CreatedAt DATETIME2 NOT NULL
        CONSTRAINT DF_Tickets_CreatedAt DEFAULT SYSUTCDATETIME(),

    CONSTRAINT PK_Tickets PRIMARY KEY (Id),
    CONSTRAINT CK_Tickets_Status CHECK (Status IN (N'Open', N'InProgress', N'Closed'))
);
GO

CREATE TABLE dbo.TicketComments
(
    Id INT IDENTITY(1,1) NOT NULL,
    TicketId INT NOT NULL,
    Author NVARCHAR(100) NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME2 NOT NULL
        CONSTRAINT DF_TicketComments_CreatedAt DEFAULT SYSUTCDATETIME(),

    CONSTRAINT PK_TicketComments PRIMARY KEY (Id),
    CONSTRAINT FK_TicketComments_Tickets
        FOREIGN KEY (TicketId)
        REFERENCES dbo.Tickets(Id)
        ON DELETE CASCADE
);
GO

CREATE INDEX IX_TicketComments_TicketId
ON dbo.TicketComments (TicketId);
GO
