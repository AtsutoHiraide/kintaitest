--① SystemMessage（お知らせ本体）
CREATE TABLE SystemMessage (
    MessageID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(100) NOT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    TargetRole NVARCHAR(50) NOT NULL DEFAULT 'All', -- 'User', 'Admin', 'All'
    IsImportant BIT NOT NULL DEFAULT 0,
    PostedAt DATETIME NOT NULL DEFAULT GETDATE(),
    ExpireAt DATETIME NULL
);
go

--② SystemMessageRead（既読管理、任意）
CREATE TABLE SystemMessageRead (
    MessageID INT,
    UserID NVARCHAR(50),
    ReadAt DATETIME DEFAULT GETDATE(),
    PRIMARY KEY (MessageID, UserID),
    FOREIGN KEY (MessageID) REFERENCES SystemMessage(MessageID),
    FOREIGN KEY (UserID) REFERENCES Account(UserID)
);

go
--③ vw_VisibleSystemMessages
CREATE VIEW vw_VisibleSystemMessages AS
SELECT 
    MessageID,
    Title,
    Content,
    TargetRole,
    IsImportant,
    PostedAt,
    ExpireAt
FROM 
    SystemMessage
WHERE 
    ExpireAt IS NULL OR ExpireAt >= GETDATE()

go
--④ sp_GetSystemMessages
CREATE PROCEDURE sp_GetSystemMessages
    @Role NVARCHAR(50)
AS
BEGIN
    SELECT 
        MessageID,
        Title,
        Content,
        IsImportant,
        PostedAt,
        ExpireAt
    FROM 
        SystemMessage
    WHERE 
        (TargetRole = @Role OR TargetRole = 'All')
        AND (ExpireAt IS NULL OR ExpireAt >= GETDATE())
    ORDER BY 
        IsImportant DESC, PostedAt DESC;
END

go
--⑤ sp_MarkMessageAsRead
CREATE PROCEDURE sp_MarkMessageAsRead
    @UserID NVARCHAR(50),
    @MessageID INT
AS
BEGIN
    IF NOT EXISTS (
        SELECT 1 FROM SystemMessageRead WHERE UserID = @UserID AND MessageID = @MessageID
    )
    BEGIN
        INSERT INTO SystemMessageRead (UserID, MessageID) VALUES (@UserID, @MessageID);
    END
END



