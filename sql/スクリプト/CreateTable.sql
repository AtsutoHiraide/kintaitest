-- ① アカウントテーブル
CREATE TABLE Account (
    UserID NVARCHAR(50) PRIMARY KEY,
    PasswordHash NVARCHAR(255) NOT NULL,
    Role NVARCHAR(50) NOT NULL -- 'Admin', 'User'など
);

-- ② 部署マスタ
CREATE TABLE DepartmentMaster (
    DepartmentID INT PRIMARY KEY,
    DepartmentName NVARCHAR(100) NOT NULL
);


-- ③ 性別マスタ
CREATE TABLE GenderMaster (
    GenderCode CHAR(1) PRIMARY KEY,
    GenderName NVARCHAR(10) NOT NULL
);


-- ④ ユーザープロファイル
CREATE TABLE UserProfile (
    UserID NVARCHAR(50) PRIMARY KEY,
    LastName NVARCHAR(50),
    FirstName NVARCHAR(50),
    DepartmentID INT,
    GenderCode CHAR(1),
    Birthday DATE,
    FOREIGN KEY (UserID) REFERENCES Account(UserID),
    FOREIGN KEY (DepartmentID) REFERENCES DepartmentMaster(DepartmentID),
    FOREIGN KEY (GenderCode) REFERENCES GenderMaster(GenderCode)
);



-- ⑤ 仕事内容マスタ
CREATE TABLE WorkTypeMaster (
    WorkTypeCode INT PRIMARY KEY,
    WorkTypeName NVARCHAR(50) NOT NULL
);

-- ⑥ 日報（勤怠）テーブル
CREATE TABLE DailyReport (
    ReportID INT IDENTITY(1,1) PRIMARY KEY,
    UserID NVARCHAR(50) NOT NULL,
    WorkDate DATE NOT NULL,
    TotalActualTime FLOAT,      -- 実績工数の合計
    TotalPredictedTime FLOAT,   -- AIによる予測の合計
    DelayRiskScore INT,         -- AIによる遅延リスク（0〜100）
    IsSubmitted BIT DEFAULT 0,  -- 提出フラグ
    IsApproved BIT DEFAULT 0,   -- 承認フラグ
    CreatedAt DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserID) REFERENCES Account(UserID)
);

--⑦ 日報（勤怠）明細テーブル
CREATE TABLE DailyReportDetail (
    DetailID INT IDENTITY(1,1) PRIMARY KEY,
    ReportID INT NOT NULL,
    WorkTypeCode INT NOT NULL,
    Description NVARCHAR(500),
    StartTime TIME,
    EndTime TIME,
    ActualTime FLOAT,
    FOREIGN KEY (ReportID) REFERENCES DailyReport(ReportID) ON DELETE CASCADE,
    FOREIGN KEY (WorkTypeCode) REFERENCES WorkTypeMaster(WorkTypeCode)
);



-- ⑧（任意）AI推論ログ
CREATE TABLE PredictionLog (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    UserID NVARCHAR(50),
    InputData NVARCHAR(MAX),
    PredictedTime FLOAT,
    DelayRiskScore INT,
    Timestamp DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserID) REFERENCES Account(UserID)
);

-- ⑨（任意）再学習ログ
CREATE TABLE TrainingDataLog (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    InputData NVARCHAR(MAX),
    ActualTime FLOAT,
    Timestamp DATETIME DEFAULT GETDATE()
);

-- ⑩（任意）操作ログ（監査ログ）
CREATE TABLE AuditLog (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    UserID NVARCHAR(50),
    Operation NVARCHAR(200),
    TargetTable NVARCHAR(100),
    Timestamp DATETIME DEFAULT GETDATE(),
    FOREIGN KEY (UserID) REFERENCES Account(UserID)
);

