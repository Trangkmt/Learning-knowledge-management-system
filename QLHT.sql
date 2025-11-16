-- =============================
-- T-SQL: Tạo schema / bảng
-- DB: SQL Server
-- =============================

-- Xóa database nếu đã tồn tại (force)
USE master;
GO

IF EXISTS (SELECT name FROM sys.databases WHERE name = 'QLHT')
BEGIN
    ALTER DATABASE QLHT SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
    DROP DATABASE QLHT;
END
GO

-- Tạo database mới
CREATE DATABASE QLHT
GO
USE QLHT
GO
SET NOCOUNT ON;
GO

-- -----------------------------
-- 1. Users
-- -----------------------------
CREATE TABLE dbo.Users (
    UserID INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(100) NOT NULL,
    PasswordHash NVARCHAR(256) NOT NULL,
    FullName NVARCHAR(200) NULL,
    Email NVARCHAR(150) NULL,
    Phone NVARCHAR(20) NULL,
    Role NVARCHAR(50) NOT NULL DEFAULT('Student'),
    Status BIT NOT NULL DEFAULT(0),
    CreatedDate DATETIME NOT NULL DEFAULT(GETDATE()),
    LastLogin DATETIME NULL,
    LastPasswordChange DATETIME NULL
);
GO

CREATE UNIQUE INDEX UX_Users_Username ON dbo.Users(Username);
CREATE UNIQUE INDEX UX_Users_Email ON dbo.Users(Email) WHERE Email IS NOT NULL;
GO

-- -----------------------------
-- 2. Lecturers
-- -----------------------------
CREATE TABLE dbo.Lecturers (
    LecturerID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NOT NULL UNIQUE,
    Department NVARCHAR(100) NULL,
    Specialization NVARCHAR(150) NULL,
    VerifiedBy INT NULL,
    VerifiedDate DATETIME NULL,
    CONSTRAINT FK_Lecturers_Users FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID) ON DELETE CASCADE
);
GO

ALTER TABLE dbo.Lecturers
ADD CONSTRAINT FK_Lecturers_VerifiedBy FOREIGN KEY (VerifiedBy) REFERENCES dbo.Users(UserID);
GO

-- -----------------------------
-- 3. Subjects
-- -----------------------------
CREATE TABLE dbo.Subjects (
    SubjectID INT IDENTITY(1,1) PRIMARY KEY,
    SubjectName NVARCHAR(150) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    LecturerID INT NULL,
    CONSTRAINT FK_Subjects_Lecturer FOREIGN KEY (LecturerID) REFERENCES dbo.Lecturers(LecturerID)
);
GO

-- -----------------------------
-- 4. KnowledgeResources
-- -----------------------------
CREATE TABLE dbo.KnowledgeResources (
    ResourceID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(250) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    FilePath NVARCHAR(500) NULL,
    FileSize BIGINT NULL,
    FileType NVARCHAR(50) NULL,
    UploadDate DATETIME NOT NULL DEFAULT(GETDATE()),
    UploadedBy INT NULL,
    SubjectID INT NULL,
    Status NVARCHAR(50) NOT NULL DEFAULT('Pending'),
    ApprovedBy INT NULL,
    ApprovedDate DATETIME NULL,
    ViewsCount INT NOT NULL DEFAULT(0),
    DownloadsCount INT NOT NULL DEFAULT(0),
    CONSTRAINT FK_Resources_UploadedBy FOREIGN KEY (UploadedBy) REFERENCES dbo.Users(UserID),
    CONSTRAINT FK_Resources_ApprovedBy FOREIGN KEY (ApprovedBy) REFERENCES dbo.Users(UserID),
    CONSTRAINT FK_Resources_Subject FOREIGN KEY (SubjectID) REFERENCES dbo.Subjects(SubjectID)
);
GO

CREATE INDEX IX_KnowledgeResources_SubjectID ON dbo.KnowledgeResources(SubjectID);
CREATE INDEX IX_KnowledgeResources_Status ON dbo.KnowledgeResources(Status);
GO

-- -----------------------------
-- 5. Comments
-- -----------------------------
CREATE TABLE dbo.Comments (
    CommentID INT IDENTITY(1,1) PRIMARY KEY,
    ResourceID INT NOT NULL,
    UserID INT NULL,
    Content NVARCHAR(MAX) NOT NULL,
    CommentDate DATETIME NOT NULL DEFAULT(GETDATE()),
    IsDeleted BIT NOT NULL DEFAULT(0),
    CONSTRAINT FK_Comments_Resource FOREIGN KEY (ResourceID) REFERENCES dbo.KnowledgeResources(ResourceID) ON DELETE CASCADE,
    CONSTRAINT FK_Comments_User FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID)
);
GO

CREATE INDEX IX_Comments_ResourceID ON dbo.Comments(ResourceID);
GO

-- -----------------------------
-- 6. Ratings
-- -----------------------------
CREATE TABLE dbo.Ratings (
    RatingID INT IDENTITY(1,1) PRIMARY KEY,
    ResourceID INT NOT NULL,
    UserID INT NOT NULL,
    Score INT NOT NULL CHECK (Score BETWEEN 1 AND 5),
    RatingDate DATETIME NOT NULL DEFAULT(GETDATE()),
    Comment NVARCHAR(500) NULL,
    CONSTRAINT FK_Ratings_Resource FOREIGN KEY (ResourceID) REFERENCES dbo.KnowledgeResources(ResourceID) ON DELETE CASCADE,
    CONSTRAINT FK_Ratings_User FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID) ON DELETE CASCADE
);
GO

CREATE UNIQUE INDEX UX_Ratings_Resource_User ON dbo.Ratings(ResourceID, UserID);
CREATE INDEX IX_Ratings_ResourceID ON dbo.Ratings(ResourceID);
GO

-- -----------------------------
-- 7. ActivityLogs
-- -----------------------------
CREATE TABLE dbo.ActivityLogs (
    LogID INT IDENTITY(1,1) PRIMARY KEY,
    UserID INT NULL,
    Action NVARCHAR(200) NOT NULL,
    TargetID INT NULL,
    Timestamp DATETIME NOT NULL DEFAULT(GETDATE()),
    IPAddress NVARCHAR(50) NULL,
    DeviceInfo NVARCHAR(200) NULL,
    CONSTRAINT FK_ActivityLogs_User FOREIGN KEY (UserID) REFERENCES dbo.Users(UserID)
);
GO

CREATE INDEX IX_ActivityLogs_UserID ON dbo.ActivityLogs(UserID);
CREATE INDEX IX_ActivityLogs_Timestamp ON dbo.ActivityLogs(Timestamp);
GO

-- -----------------------------
-- 8. Reports
-- -----------------------------
CREATE TABLE dbo.Reports (
    ReportID INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    CreatedBy INT NULL,
    CreatedDate DATETIME NOT NULL DEFAULT(GETDATE()),
    ReportType NVARCHAR(100) NULL,
    FilePath NVARCHAR(500) NULL,
    CONSTRAINT FK_Reports_CreatedBy FOREIGN KEY (CreatedBy) REFERENCES dbo.Users(UserID)
);
GO

-- =============================
-- Trigger: Password Change
-- =============================
IF OBJECT_ID('dbo.trg_Users_PasswordChange', 'TR') IS NOT NULL
    DROP TRIGGER dbo.trg_Users_PasswordChange;
GO

CREATE TRIGGER dbo.trg_Users_PasswordChange
ON dbo.Users
AFTER UPDATE
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.Users
    SET LastPasswordChange = GETDATE()
    FROM dbo.Users u
    INNER JOIN inserted i ON u.UserID = i.UserID
    INNER JOIN deleted d ON i.UserID = d.UserID
    WHERE ISNULL(i.PasswordHash,'') <> ISNULL(d.PasswordHash,'');

    INSERT INTO dbo.ActivityLogs (UserID, Action, TargetID, Timestamp, IPAddress)
    SELECT i.UserID, 'ChangePassword', NULL, GETDATE(), NULL
    FROM inserted i
    INNER JOIN deleted d ON i.UserID = d.UserID
    WHERE ISNULL(i.PasswordHash,'') <> ISNULL(d.PasswordHash,'');
END
GO

-- =============================
-- Stored Procedure: Change Password
-- =============================
IF OBJECT_ID('dbo.usp_ChangePassword', 'P') IS NOT NULL
    DROP PROCEDURE dbo.usp_ChangePassword;
GO

CREATE PROCEDURE dbo.usp_ChangePassword
    @UserID INT,
    @NewPasswordHash NVARCHAR(256)
AS
BEGIN
    SET NOCOUNT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        UPDATE dbo.Users
        SET PasswordHash = @NewPasswordHash
        WHERE UserID = @UserID;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        IF @@TRANCOUNT > 0 ROLLBACK TRANSACTION;
        THROW;
    END CATCH
END
GO

-- =============================
-- Additional Indexes
-- =============================
CREATE INDEX IX_Users_Role_Status ON dbo.Users(Role, Status);
CREATE INDEX IX_Resources_UploadedBy ON dbo.KnowledgeResources(UploadedBy);
GO

-- =============================
-- Kiểm tra bảng đã tạo
-- =============================
SELECT name FROM sys.tables 
WHERE name IN ('Users','Lecturers','Subjects','KnowledgeResources','Comments','Ratings','ActivityLogs','Reports')
ORDER BY name;
GO

-- =============================
-- Thêm dữ liệu mẫu (3 bản ghi cho mỗi bảng)
-- =============================

-- 1. Insert Users (Admin, 2 Lecturers, 1 Student)
INSERT INTO dbo.Users (Username, PasswordHash, FullName, Email, Phone, Role, Status, CreatedDate)
VALUES 
(N'admin001', N'hash_admin_password_123', N'Nguyễn Văn Admin', N'admin@qlht.edu.vn', N'0901234567', N'Admin', 1, GETDATE()),
(N'lecturer001', N'hash_lecturer_password_123', N'Trần Thị Giảng Viên 1', N'lecturer1@qlht.edu.vn', N'0902234567', N'Lecturer', 1, GETDATE()),
(N'lecturer002', N'hash_lecturer_password_456', N'Phạm Văn Giảng Viên 2', N'lecturer2@qlht.edu.vn', N'0902234568', N'Lecturer', 1, GETDATE()),
(N'lecturer003', N'hash_lecturer_password_789', N'Hoàng Thị Giảng Viên 3', N'lecturer3@qlht.edu.vn', N'0902234569', N'Lecturer', 1, GETDATE()),
(N'student001', N'hash_student_password_123', N'Lê Văn Sinh Viên', N'student@qlht.edu.vn', N'0903234567', N'Student', 1, GETDATE());
GO

-- 2. Insert Lecturers (3 lecturers tương ứng với UserID 2, 3, 4)
INSERT INTO dbo.Lecturers (UserID, Department, Specialization, VerifiedBy, VerifiedDate)
VALUES 
(2, N'Khoa Công Nghệ Thông Tin', N'Trí Tuệ Nhân Tạo', 1, GETDATE()),
(3, N'Khoa Công Nghệ Thông Tin', N'Khoa Học Dữ Liệu', 1, GETDATE()),
(4, N'Khoa Công Nghệ Thông Tin', N'An Toàn Thông Tin', 1, GETDATE());
GO

-- 3. Insert Subjects (3 subjects tương ứng LecturerID 1, 2, 3)
INSERT INTO dbo.Subjects (SubjectName, Description, LecturerID)
VALUES 
(N'Lập Trình C#', N'Môn học lập trình hướng đối tượng với C#', 1),
(N'Cơ Sở Dữ Liệu', N'Thiết kế và quản trị cơ sở dữ liệu SQL Server', 2),
(N'Phát Triển Web', N'Xây dựng ứng dụng web với ASP.NET Core', 3);
GO

-- 4. Insert KnowledgeResources (3 resources tương ứng SubjectID 1, 2, 3)
INSERT INTO dbo.KnowledgeResources (Title, Description, FilePath, FileSize, FileType, UploadedBy, SubjectID, Status, ApprovedBy, ApprovedDate, ViewsCount, DownloadsCount)
VALUES 
(N'Giáo Trình C# Cơ Bản', N'Tài liệu hướng dẫn lập trình C# từ cơ bản đến nâng cao', N'/uploads/csharp_basic.pdf', 2048576, N'PDF', 2, 1, N'Approved', 1, GETDATE(), 150, 45),
(N'Bài Tập SQL Server', N'Tổng hợp bài tập thực hành SQL Server', N'/uploads/sql_exercises.pdf', 1024768, N'PDF', 3, 2, N'Approved', 1, GETDATE(), 200, 80),
(N'Slide ASP.NET Core MVC', N'Slide bài giảng về ASP.NET Core MVC Pattern', N'/uploads/aspnet_slides.pptx', 5242880, N'PPTX', 4, 3, N'Pending', NULL, NULL, 50, 15);
GO

-- 5. Insert Comments (3 comments cho ResourceID 1, 2, 3)
INSERT INTO dbo.Comments (ResourceID, UserID, Content, CommentDate, IsDeleted)
VALUES 
(1, 5, N'Tài liệu rất chi tiết và dễ hiểu, cảm ơn thầy!', GETDATE(), 0),
(2, 5, N'Bài tập hay, giúp em hiểu rõ hơn về SQL', DATEADD(HOUR, -2, GETDATE()), 0),
(3, 5, N'Có thể bổ sung thêm ví dụ về Dependency Injection được không ạ?', DATEADD(HOUR, -5, GETDATE()), 0);
GO

-- 6. Insert Ratings (3 ratings cho ResourceID 1, 2, 3 từ student UserID 5)
INSERT INTO dbo.Ratings (ResourceID, UserID, Score, RatingDate, Comment)
VALUES 
(1, 5, 5, GETDATE(), N'Xuất sắc, đáng 5 sao'),
(2, 5, 4, GETDATE(), N'Tốt, nhưng cần thêm đáp án chi tiết'),
(3, 5, 3, GETDATE(), N'Tạm được, chờ phê duyệt');
GO

-- 7. Insert ActivityLogs
INSERT INTO dbo.ActivityLogs (UserID, Action, TargetID, Timestamp, IPAddress, DeviceInfo)
VALUES 
(1, N'Login', NULL, GETDATE(), N'192.168.1.100', N'Windows 11 - Chrome'),
(2, N'Upload', 1, DATEADD(MINUTE, -30, GETDATE()), N'192.168.1.101', N'MacOS - Safari'),
(5, N'Download', 1, DATEADD(MINUTE, -15, GETDATE()), N'192.168.1.102', N'Windows 10 - Edge');
GO

-- 8. Insert Reports
INSERT INTO dbo.Reports (Title, CreatedBy, CreatedDate, ReportType, FilePath)
VALUES 
(N'Báo Cáo Hoạt Động Tháng 11/2024', 1, GETDATE(), N'Monthly Activity', N'/reports/monthly_202411.pdf'),
(N'Thống Kê Tài Liệu Tải Nhiều Nhất', 1, DATEADD(DAY, -7, GETDATE()), N'Resource Statistics', N'/reports/top_resources.xlsx'),
(N'Báo Cáo Người Dùng Mới', 1, DATEADD(DAY, -14, GETDATE()), N'User Report', N'/reports/new_users.pdf');
GO

-- =============================
-- Kiểm tra dữ liệu đã insert
-- =============================
PRINT 'Số lượng bản ghi trong các bảng:';
SELECT 'Users' AS TableName, COUNT(*) AS RecordCount FROM dbo.Users
UNION ALL
SELECT 'Lecturers', COUNT(*) FROM dbo.Lecturers
UNION ALL
SELECT 'Subjects', COUNT(*) FROM dbo.Subjects
UNION ALL
SELECT 'KnowledgeResources', COUNT(*) FROM dbo.KnowledgeResources
UNION ALL
SELECT 'Comments', COUNT(*) FROM dbo.Comments
UNION ALL
SELECT 'Ratings', COUNT(*) FROM dbo.Ratings
UNION ALL
SELECT 'ActivityLogs', COUNT(*) FROM dbo.ActivityLogs
UNION ALL
SELECT 'Reports', COUNT(*) FROM dbo.Reports;
GO