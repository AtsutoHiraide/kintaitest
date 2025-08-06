-- 部署マスタ
INSERT INTO DepartmentMaster (DepartmentID, DepartmentName) VALUES
(1, '開発1部'),
(2, '総務部'),
(3, '営業部');

-- 性別マスタ
INSERT INTO GenderMaster (GenderCode, GenderName) VALUES
('M', '男性'),
('F', '女性'),
('X', 'その他');

-- 仕事内容マスタ
INSERT INTO WorkTypeMaster (WorkTypeCode, WorkTypeName) VALUES
(1, '開発'),
(2, '会議'),
(3, 'ドキュメント作成'),
(4, '調査・検証');

-- アカウント
INSERT INTO Account (UserID, PasswordHash, Role) VALUES
('tanaka', 'hashed_password_1', 'Admin'),
('yamada', 'hashed_password_2', 'User'),
('suzuki', 'hashed_password_3', 'User');

-- ユーザープロファイル
INSERT INTO UserProfile (UserID, LastName, FirstName, DepartmentID, GenderCode, Birthday) VALUES
('tanaka', '田中', '太郎', 1, 'M', '1990-01-01'),
('yamada', '山田', '花子', 2, 'F', '1992-06-15'),
('suzuki', '鈴木', '次郎', 3, 'M', '1988-09-20');

-- 日報
INSERT INTO DailyReport (UserID, WorkDate, WorkTypeCode, Description, ActualTime, PredictedTime, DelayRiskScore) VALUES
('tanaka', '2025-06-20', 1, 'ログイン画面のバグ修正', 2.5, 2.0, 10),
('yamada', '2025-06-20', 2, '定例会議（営業方針）', 1.0, 1.2, 5),
('suzuki', '2025-06-20', 4, '競合調査レポート作成', 3.0, 2.8, 20);

-- AI予測ログ
INSERT INTO PredictionLog (UserID, InputData, PredictedTime, DelayRiskScore) VALUES
('tanaka', '{"WorkType":"開発","Description":"ログイン修正"}', 2.0, 10),
('yamada', '{"WorkType":"会議","Description":"営業会議"}', 1.2, 5);

-- モデル学習ログ
INSERT INTO TrainingDataLog (InputData, ActualTime) VALUES
('{"WorkType":"開発","Description":"DB設計"}', 3.5),
('{"WorkType":"調査","Description":"クラウド比較"}', 2.8);

-- 操作ログ
INSERT INTO AuditLog (UserID, Operation, TargetTable) VALUES
('tanaka', '日報登録', 'DailyReport'),
('yamada', 'パスワード変更', 'Account');
