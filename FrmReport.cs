using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LEARNING_KNOWLEDGE_MANAGEMENT_SYSTEM
{
    public partial class FrmReport : Form
    {
        public FrmReport()
        {
            InitializeComponent();
        }

        private void FrmReport_Load(object sender, EventArgs e)
        {
            LoadReports();
        }

        /// <summary>
        /// Tải danh sách báo cáo
        /// </summary>
        private void LoadReports()
        {
            try
            {
                string query = @"
                    SELECT 
                        r.ReportID,
                        r.Title,
                        r.ReportType,
                        r.CreatedDate,
                        u.FullName AS CreatedBy,
                        r.FilePath
                    FROM Reports r
                    LEFT JOIN Users u ON r.CreatedBy = u.UserID
                    ORDER BY r.CreatedDate DESC";

                DataTable dt = DatabaseHelper.GetDataTable(query);
                
                MessageBox.Show($"Đã tải {dt.Rows.Count} báo cáo", "Thông tin", 
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải báo cáo: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Báo cáo thống kê người dùng
        /// </summary>
        public DataTable GetUserStatistics()
        {
            try
            {
                string query = @"
                    SELECT 
                        Role,
                        COUNT(*) AS TotalUsers,
                        SUM(CASE WHEN Status = 1 THEN 1 ELSE 0 END) AS ActiveUsers,
                        SUM(CASE WHEN Status = 0 THEN 1 ELSE 0 END) AS InactiveUsers,
                        SUM(CASE WHEN CreatedDate >= DATEADD(MONTH, -1, GETDATE()) THEN 1 ELSE 0 END) AS NewUsersThisMonth
                    FROM Users
                    GROUP BY Role";

                return DatabaseHelper.GetDataTable(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy thống kê người dùng: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// Báo cáo thống kê tài nguyên tri thức
        /// </summary>
        public DataTable GetResourceStatistics()
        {
            try
            {
                string query = @"
                    SELECT 
                        s.SubjectName,
                        COUNT(kr.ResourceID) AS TotalResources,
                        SUM(CASE WHEN kr.Status = 'Approved' THEN 1 ELSE 0 END) AS ApprovedResources,
                        SUM(CASE WHEN kr.Status = 'Pending' THEN 1 ELSE 0 END) AS PendingResources,
                        SUM(CASE WHEN kr.Status = 'Rejected' THEN 1 ELSE 0 END) AS RejectedResources,
                        SUM(kr.ViewsCount) AS TotalViews,
                        SUM(kr.DownloadsCount) AS TotalDownloads,
                        AVG(CAST(r.Score AS FLOAT)) AS AverageRating
                    FROM Subjects s
                    LEFT JOIN KnowledgeResources kr ON s.SubjectID = kr.SubjectID
                    LEFT JOIN Ratings r ON kr.ResourceID = r.ResourceID
                    GROUP BY s.SubjectName, s.SubjectID
                    ORDER BY TotalResources DESC";

                return DatabaseHelper.GetDataTable(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy thống kê tài nguyên: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// Báo cáo hoạt động người dùng
        /// </summary>
        public DataTable GetUserActivityReport(DateTime fromDate, DateTime toDate)
        {
            try
            {
                string query = @"
                    SELECT 
                        u.FullName,
                        u.Role,
                        al.Action,
                        COUNT(*) AS ActionCount,
                        MIN(al.Timestamp) AS FirstAction,
                        MAX(al.Timestamp) AS LastAction
                    FROM ActivityLogs al
                    LEFT JOIN Users u ON al.UserID = u.UserID
                    WHERE al.Timestamp BETWEEN @FromDate AND @ToDate
                    GROUP BY u.UserID, u.FullName, u.Role, al.Action
                    ORDER BY u.FullName, al.Action";

                SqlParameter[] parameters = {
                    DatabaseHelper.CreateParameter("@FromDate", fromDate),
                    DatabaseHelper.CreateParameter("@ToDate", toDate)
                };

                return DatabaseHelper.GetDataTable(query, parameters);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy báo cáo hoạt động: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// Báo cáo top tài nguyên được xem nhiều nhất
        /// </summary>
        public DataTable GetTopViewedResources(int topN = 10)
        {
            try
            {
                string query = @"
                    SELECT TOP (@TopN)
                        kr.ResourceID,
                        kr.Title,
                        s.SubjectName,
                        u.FullName AS UploadedBy,
                        kr.ViewsCount,
                        kr.DownloadsCount,
                        AVG(CAST(r.Score AS FLOAT)) AS AverageRating,
                        COUNT(DISTINCT c.CommentID) AS CommentsCount
                    FROM KnowledgeResources kr
                    LEFT JOIN Subjects s ON kr.SubjectID = s.SubjectID
                    LEFT JOIN Users u ON kr.UploadedBy = u.UserID
                    LEFT JOIN Ratings r ON kr.ResourceID = r.ResourceID
                    LEFT JOIN Comments c ON kr.ResourceID = c.ResourceID AND c.IsDeleted = 0
                    WHERE kr.Status = 'Approved'
                    GROUP BY kr.ResourceID, kr.Title, s.SubjectName, u.FullName, kr.ViewsCount, kr.DownloadsCount
                    ORDER BY kr.ViewsCount DESC";

                return DatabaseHelper.GetDataTable(query, DatabaseHelper.CreateParameter("@TopN", topN));
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy top tài nguyên: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        /// <summary>
        /// Tạo báo cáo mới
        /// </summary>
        public void CreateReport(string title, string reportType, int createdBy, string filePath = null)
        {
            try
            {
                string query = @"
                    INSERT INTO Reports (Title, ReportType, CreatedBy, FilePath)
                    VALUES (@Title, @ReportType, @CreatedBy, @FilePath)";

                SqlParameter[] parameters = {
                    DatabaseHelper.CreateParameter("@Title", title),
                    DatabaseHelper.CreateParameter("@ReportType", reportType),
                    DatabaseHelper.CreateParameter("@CreatedBy", createdBy),
                    DatabaseHelper.CreateParameter("@FilePath", filePath)
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                
                if (result > 0)
                {
                    MessageBox.Show("✅ Tạo báo cáo thành công!", "Thành công", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadReports();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tạo báo cáo: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Lấy thống kê tổng quan
        /// </summary>
        public DataTable GetDashboardStatistics()
        {
            try
            {
                string query = @"
                    SELECT 
                        'TotalUsers' AS Metric,
                        COUNT(*) AS Value
                    FROM Users
                    UNION ALL
                    SELECT 'TotalResources', COUNT(*) FROM KnowledgeResources
                    UNION ALL
                    SELECT 'ApprovedResources', COUNT(*) FROM KnowledgeResources WHERE Status = 'Approved'
                    UNION ALL
                    SELECT 'PendingResources', COUNT(*) FROM KnowledgeResources WHERE Status = 'Pending'
                    UNION ALL
                    SELECT 'TotalComments', COUNT(*) FROM Comments WHERE IsDeleted = 0
                    UNION ALL
                    SELECT 'TotalRatings', COUNT(*) FROM Ratings
                    UNION ALL
                    SELECT 'TotalSubjects', COUNT(*) FROM Subjects
                    UNION ALL
                    SELECT 'TotalLecturers', COUNT(*) FROM Lecturers";

                return DatabaseHelper.GetDataTable(query);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lấy thống kê tổng quan: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return null;
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
