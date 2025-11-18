-- Sample data for testing report functions
-- Insert nhiều bản ghi Users
INSERT INTO dbo.Users (Username, PasswordHash, FullName, Email, Phone, Role, Status, CreatedDate)
VALUES
(N'admin002', N'hash_admin_002', N'Admin 2', N'admin2@qlht.edu.vn', N'0901111111', N'Admin', 1, GETDATE()),
(N'lecturer004', N'hash_lecturer_004', N'Giảng Viên 4', N'lecturer4@qlht.edu.vn', N'0902222222', N'Lecturer', 1, GETDATE()),
(N'lecturer005', N'hash_lecturer_005', N'Giảng Viên 5', N'lecturer5@qlht.edu.vn', N'0902222223', N'Lecturer', 1, GETDATE()),
(N'student002', N'hash_student_002', N'Sinh Viên 2', N'student2@qlht.edu.vn', N'0903333333', N'Student', 1, GETDATE()),
(N'student003', N'hash_student_003', N'Sinh Viên 3', N'student3@qlht.edu.vn', N'0903333334', N'Student', 1, GETDATE()),
(N'admin003', N'hash_admin_003', N'Admin 3', N'admin3@qlht.edu.vn', N'0901111112', N'Admin', 1, GETDATE()),
(N'lecturer006', N'hash_lecturer_006', N'Giảng Viên 6', N'lecturer6@qlht.edu.vn', N'0902222224', N'Lecturer', 1, GETDATE()),
(N'student004', N'hash_student_004', N'Sinh Viên 4', N'student4@qlht.edu.vn', N'0903333335', N'Student', 1, GETDATE()),
(N'lecturer007', N'hash_lecturer_007', N'Giảng Viên 7', N'lecturer7@qlht.edu.vn', N'0902222225', N'Lecturer', 1, GETDATE()),
(N'student005', N'hash_student_005', N'Sinh Viên 5', N'student5@qlht.edu.vn', N'0903333336', N'Student', 1, GETDATE());
GO

-- Insert Lecturers
INSERT INTO dbo.Lecturers (UserID, Department, Specialization, VerifiedBy, VerifiedDate)
VALUES
(6, N'CNTT', N'AI', 1, GETDATE()),
(7, N'CNTT', N'Data Science', 1, GETDATE()),
(11, N'CNTT', N'Cloud Computing', 1, GETDATE()),
(14, N'CNTT', N'Big Data', 1, GETDATE());
GO

-- Insert Subjects
INSERT INTO dbo.Subjects (SubjectName, Description, LecturerID)
VALUES
(N'Python Cơ Bản', N'Lập trình Python cho người mới bắt đầu', 4),
(N'Machine Learning', N'Nhập môn học máy', 5),
(N'Cloud Fundamentals', N'Nhập môn điện toán đám mây', 6),
(N'Big Data', N'Nhập môn Big Data', 7);
GO

-- Insert KnowledgeResources
INSERT INTO dbo.KnowledgeResources (Title, Description, FilePath, FileSize, FileType, UploadedBy, SubjectID, Status, ApprovedBy, ApprovedDate, ViewsCount, DownloadsCount)
VALUES
(N'Python Notes', N'Tài liệu Python', N'/uploads/python_notes.pdf', 1048576, N'PDF', 6, 4, N'Approved', 1, GETDATE(), 300, 120),
(N'ML Slides', N'Slide bài giảng ML', N'/uploads/ml_slides.pptx', 2048576, N'PPTX', 7, 5, N'Approved', 1, GETDATE(), 250, 90),
(N'Python Quiz', N'Bài tập Python', N'/uploads/python_quiz.docx', 512000, N'DOCX', 8, 4, N'Pending', NULL, NULL, 40, 10),
(N'Cloud Notes', N'Tài liệu về Cloud', N'/uploads/cloud_notes.pdf', 2048576, N'PDF', 11, 6, N'Approved', 1, GETDATE(), 180, 60),
(N'Cloud Quiz', N'Bài tập Cloud', N'/uploads/cloud_quiz.docx', 512000, N'DOCX', 12, 6, N'Pending', NULL, NULL, 20, 5),
(N'Big Data Notes', N'Tài liệu Big Data', N'/uploads/bigdata_notes.pdf', 2048576, N'PDF', 14, 7, N'Approved', 1, GETDATE(), 100, 40),
(N'Big Data Quiz', N'Bài tập Big Data', N'/uploads/bigdata_quiz.docx', 512000, N'DOCX', 15, 7, N'Pending', NULL, NULL, 10, 2);
GO

-- Insert Comments
INSERT INTO dbo.Comments (ResourceID, UserID, Content, CommentDate, IsDeleted)
VALUES
(4, 9, N'Hay quá thầy ơi!', GETDATE(), 0),
(5, 10, N'Bài giảng dễ hiểu', DATEADD(HOUR, -1, GETDATE()), 0),
(6, 9, N'Em cần thêm ví dụ!', DATEADD(HOUR, -2, GETDATE()), 0),
(7, 13, N'Bổ ích quá!', GETDATE(), 0),
(8, 12, N'Em thích chủ đề này!', DATEADD(HOUR, -3, GETDATE()), 0),
(9, 15, N'Bài này khó quá!', GETDATE(), 0),
(10, 14, N'Em cần thêm ví dụ thực tế!', DATEADD(HOUR, -4, GETDATE()), 0);
GO

-- Insert Ratings
INSERT INTO dbo.Ratings (ResourceID, UserID, Score, RatingDate, Comment)
VALUES
(4, 9, 5, GETDATE(), N'Rất tốt'),
(5, 10, 4, GETDATE(), N'Ổn'),
(6, 9, 3, GETDATE(), N'Chờ duyệt'),
(7, 13, 4, GETDATE(), N'Khá tốt'),
(8, 12, 5, GETDATE(), N'Xuất sắc'),
(9, 15, 5, GETDATE(), N'Rất hữu ích'),
(10, 14, 3, GETDATE(), N'Chờ duyệt');
GO

-- Insert ActivityLogs
INSERT INTO dbo.ActivityLogs (UserID, Action, TargetID, Timestamp, IPAddress, DeviceInfo)
VALUES
(6, N'Upload', 4, DATEADD(MINUTE, -60, GETDATE()), N'192.168.1.103', N'Linux - Firefox'),
(9, N'Download', 4, DATEADD(MINUTE, -30, GETDATE()), N'192.168.1.104', N'Windows 10 - Edge'),
(10, N'Comment', 5, DATEADD(MINUTE, -10, GETDATE()), N'192.168.1.105', N'MacOS - Safari'),
(11, N'Upload', 7, DATEADD(MINUTE, -90, GETDATE()), N'192.168.1.106', N'Windows 11 - Chrome'),
(13, N'Download', 7, DATEADD(MINUTE, -45, GETDATE()), N'192.168.1.107', N'Linux - Firefox'),
(14, N'Upload', 9, DATEADD(MINUTE, -120, GETDATE()), N'192.168.1.108', N'Windows 10 - Edge'),
(15, N'Download', 9, DATEADD(MINUTE, -60, GETDATE()), N'192.168.1.109', N'Linux - Firefox');
GO

-- Insert Reports
INSERT INTO dbo.Reports (Title, CreatedBy, CreatedDate, ReportType, FilePath)
VALUES
(N'Báo Cáo Python', 1, GETDATE(), N'Python Report', N'/reports/python_report.pdf'),
(N'Báo Cáo ML', 1, DATEADD(DAY, -3, GETDATE()), N'ML Report', N'/reports/ml_report.xlsx'),
(N'Báo Cáo Sinh Viên', 1, DATEADD(DAY, -7, GETDATE()), N'Student Report', N'/reports/student_report.pdf'),
(N'Báo Cáo Cloud', 1, GETDATE(), N'Cloud Report', N'/reports/cloud_report.pdf'),
(N'Báo Cáo Big Data', 1, GETDATE(), N'Big Data Report', N'/reports/bigdata_report.pdf');
GO

-- Thêm nhiều bản ghi hơn nếu cần để test report
