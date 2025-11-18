using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace LEARNING_KNOWLEDGE_MANAGEMENT_SYSTEM
{
    public partial class FrmReport : Form
    {
        public FrmReport()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            // Khởi tạo ComboBox loại báo cáo
            cboReportType.Items.AddRange(new object[] {
                "Tất cả",
                "Tài liệu phổ biến",
                "Người dùng tích cực",
                "Hoạt động hệ thống"
            });
            cboReportType.SelectedIndex = 0;

            // Khởi tạo DateTimePicker
            dtpFrom.Value = DateTime.Now.AddMonths(-1);
            dtpTo.Value = DateTime.Now;

            // Khởi tạo các biểu đồ
            InitializeCharts();

            // Gắn sự kiện
            btnRefresh.Click += btnRefresh_Click;
            btnExport.Click += btnExport_Click;
            cboReportType.SelectedIndexChanged += CboReportType_SelectedIndexChanged;
            dtpFrom.ValueChanged += DateFilter_ValueChanged;
            dtpTo.ValueChanged += DateFilter_ValueChanged;
        }

        private void FrmReport_Load(object sender, EventArgs e)
        {
            LoadAllStatistics();
        }

        /// <summary>
        /// Tải tất cả thống kê
        /// </summary>
        private void LoadAllStatistics()
        {
            try
            {
                LoadDashboardStats();
                LoadTopResources();
                LoadTopUsers();
                LoadChartData(); // Tải dữ liệu cho biểu đồ
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thống kê: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tải thống kê tổng quan
        /// </summary>
        private void LoadDashboardStats()
        {
            try
            {
                // Tổng số người dùng
                string queryUsers = "SELECT COUNT(*) FROM Users WHERE Status = 1";
                object totalUsers = DatabaseHelper.ExecuteScalar(queryUsers);
                lblTotalUsers.Text = $"👥 Người Dùng\n{totalUsers}";

                // Tổng số tài liệu
                string queryResources = "SELECT COUNT(*) FROM KnowledgeResources WHERE Status = 'Approved'";
                object totalResources = DatabaseHelper.ExecuteScalar(queryResources);
                lblTotalResources.Text = $"📚 Tài Liệu\n{totalResources}";

                // Tổng lượt xem
                string queryViews = "SELECT ISNULL(SUM(ViewsCount), 0) FROM KnowledgeResources";
                object totalViews = DatabaseHelper.ExecuteScalar(queryViews);
                lblTotalViews.Text = $"👁️ Lượt Xem\n{totalViews}";

                // Tổng lượt tải
                string queryDownloads = "SELECT ISNULL(SUM(DownloadsCount), 0) FROM KnowledgeResources";
                object totalDownloads = DatabaseHelper.ExecuteScalar(queryDownloads);
                lblTotalDownloads.Text = $"⬇️ Tải Xuống\n{totalDownloads}";

                // Tài liệu chờ duyệt
                string queryPending = "SELECT COUNT(*) FROM KnowledgeResources WHERE Status = 'Pending'";
                object pendingCount = DatabaseHelper.ExecuteScalar(queryPending);
                lblPendingApproval.Text = $"⏳ Chờ Duyệt\n{pendingCount}";

                // Tổng bình luận
                string queryComments = "SELECT COUNT(*) FROM Comments";
                object totalComments = DatabaseHelper.ExecuteScalar(queryComments);
                lblTotalComments.Text = $"💬 Bình Luận\n{totalComments}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải thống kê tổng quan: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tải top 10 tài liệu được xem nhiều nhất
        /// </summary>
        private void LoadTopResources()
        {
            try
            {
                string query = @"
                    SELECT TOP 10
                        ROW_NUMBER() OVER (ORDER BY kr.ViewsCount DESC) AS [#],
                        kr.Title AS [Tiêu Đề],
                        s.SubjectName AS [Môn Học],
                        u.FullName AS [Tác Giả],
                        kr.ViewsCount AS [Lượt Xem],
                        kr.DownloadsCount AS [Tải Xuống],
                        (SELECT AVG(CAST(Score AS FLOAT)) FROM Ratings WHERE ResourceID = kr.ResourceID) AS [Đánh Giá]
                    FROM KnowledgeResources kr
                    LEFT JOIN Subjects s ON kr.SubjectID = s.SubjectID
                    LEFT JOIN Users u ON kr.UploadedBy = u.UserID
                    WHERE kr.Status = 'Approved'
                    ORDER BY kr.ViewsCount DESC";

                DataTable dt = DatabaseHelper.GetDataTable(query);
                dgvTopResources.DataSource = dt;

                // Format DataGridView
                if (dgvTopResources.Columns.Count > 0)
                {
                    dgvTopResources.Columns["#"].Width = 40;
                    dgvTopResources.Columns["Tiêu Đề"].Width = 180;
                    dgvTopResources.Columns["Môn Học"].Width = 100;
                    dgvTopResources.Columns["Tác Giả"].Width = 120;
                    dgvTopResources.Columns["Lượt Xem"].Width = 80;
                    dgvTopResources.Columns["Tải Xuống"].Width = 80;
                    dgvTopResources.Columns["Đánh Giá"].Width = 80;
                    
                    if (dgvTopResources.Columns["Đánh Giá"] != null)
                    {
                        dgvTopResources.Columns["Đánh Giá"].DefaultCellStyle.Format = "0.0";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải top tài liệu: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tải top 10 người dùng tích cực nhất
        /// </summary>
        private void LoadTopUsers()
        {
            try
            {
                string query = @"
                    SELECT TOP 10
                        ROW_NUMBER() OVER (ORDER BY (
                            ISNULL((SELECT COUNT(*) FROM KnowledgeResources WHERE UploadedBy = u.UserID), 0) +
                            ISNULL((SELECT COUNT(*) FROM Comments WHERE UserID = u.UserID), 0) +
                            ISNULL((SELECT COUNT(*) FROM Ratings WHERE UserID = u.UserID), 0)
                        ) DESC) AS [#],
                        u.FullName AS [Họ Tên],
                        u.Role AS [Vai Trò],
                        ISNULL((SELECT COUNT(*) FROM KnowledgeResources WHERE UploadedBy = u.UserID), 0) AS [Tài Liệu],
                        ISNULL((SELECT COUNT(*) FROM Comments WHERE UserID = u.UserID), 0) AS [Bình Luận],
                        ISNULL((SELECT COUNT(*) FROM Ratings WHERE UserID = u.UserID), 0) AS [Đánh Giá],
                        (
                            ISNULL((SELECT COUNT(*) FROM KnowledgeResources WHERE UploadedBy = u.UserID), 0) +
                            ISNULL((SELECT COUNT(*) FROM Comments WHERE UserID = u.UserID), 0) +
                            ISNULL((SELECT COUNT(*) FROM Ratings WHERE UserID = u.UserID), 0)
                        ) AS [Tổng Hoạt Động]
                    FROM Users u
                    WHERE u.Status = 1
                    ORDER BY [Tổng Hoạt Động] DESC";

                DataTable dt = DatabaseHelper.GetDataTable(query);
                dgvTopUsers.DataSource = dt;

                // Format DataGridView
                if (dgvTopUsers.Columns.Count > 0)
                {
                    dgvTopUsers.Columns["#"].Width = 40;
                    dgvTopUsers.Columns["Họ Tên"].Width = 150;
                    dgvTopUsers.Columns["Vai Trò"].Width = 100;
                    dgvTopUsers.Columns["Tài Liệu"].Width = 80;
                    dgvTopUsers.Columns["Bình Luận"].Width = 90;
                    dgvTopUsers.Columns["Đánh Giá"].Width = 80;
                    dgvTopUsers.Columns["Tổng Hoạt Động"].Width = 120;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải top người dùng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Sự kiện nút Làm mới
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadAllStatistics();
            MessageBox.Show("✅ Đã làm mới thống kê!", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        /// <summary>
        /// Sự kiện thay đổi loại báo cáo
        /// </summary>
        private void CboReportType_SelectedIndexChanged(object sender, EventArgs e)
        {
            ApplyFilters();
        }

        /// <summary>
        /// Sự kiện thay đổi ngày lọc
        /// </summary>
        private void DateFilter_ValueChanged(object sender, EventArgs e)
        {
            if (dtpFrom.Value > dtpTo.Value)
            {
                MessageBox.Show("Ngày bắt đầu không thể lớn hơn ngày kết thúc!", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            ApplyFilters();
        }

        /// <summary>
        /// Áp dụng bộ lọc
        /// </summary>
        private void ApplyFilters()
        {
            try
            {
                string selectedType = cboReportType.SelectedItem?.ToString();
                DateTime fromDate = dtpFrom.Value.Date; // Bắt đầu từ 00:00:00
                DateTime toDate = dtpTo.Value.Date.AddDays(1).AddTicks(-1); // Kết thúc tại 23:59:59.9999999

                // Luôn load dashboard stats trước
                LoadDashboardStats();

                switch (selectedType)
                {
                    case "Tất cả":
                        // Load tất cả nhưng vẫn áp dụng filter theo ngày
                        LoadTopResourcesFiltered(fromDate, toDate);
                        LoadTopUsersFiltered(fromDate, toDate);
                        break;
                    case "Tài liệu phổ biến":
                        LoadTopResourcesFiltered(fromDate, toDate);
                        LoadTopUsers(); // Load top users bình thường
                        break;
                    case "Người dùng tích cực":
                        LoadTopResources(); // Load top resources bình thường
                        LoadTopUsersFiltered(fromDate, toDate);
                        break;
                    case "Hoạt động hệ thống":
                        LoadActivityReport(fromDate, toDate);
                        break;
                    default:
                        LoadTopResources();
                        LoadTopUsers();
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi áp dụng bộ lọc: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tải top tài liệu theo khoảng thời gian
        /// </summary>
        private void LoadTopResourcesFiltered(DateTime fromDate, DateTime toDate)
        {
            try
            {
                string query = @"
                    SELECT TOP 10
                        ROW_NUMBER() OVER (ORDER BY kr.ViewsCount DESC) AS [#],
                        kr.Title AS [Tiêu Đề],
                        s.SubjectName AS [Môn Học],
                        u.FullName AS [Tác Giả],
                        kr.ViewsCount AS [Lượt Xem],
                        kr.DownloadsCount AS [Tải Xuống],
                        (SELECT AVG(CAST(Score AS FLOAT)) FROM Ratings WHERE ResourceID = kr.ResourceID) AS [Đánh Giá],
                        kr.UploadDate AS [Ngày Tải]
                    FROM KnowledgeResources kr
                    LEFT JOIN Subjects s ON kr.SubjectID = s.SubjectID
                    LEFT JOIN Users u ON kr.UploadedBy = u.UserID
                    WHERE kr.Status = 'Approved' 
                        AND CAST(kr.UploadDate AS DATE) BETWEEN CAST(@FromDate AS DATE) AND CAST(@ToDate AS DATE)
                    ORDER BY kr.ViewsCount DESC";

                SqlParameter[] parameters = {
                    DatabaseHelper.CreateParameter("@FromDate", fromDate),
                    DatabaseHelper.CreateParameter("@ToDate", toDate)
                };

                DataTable dt = DatabaseHelper.GetDataTable(query, parameters);
                dgvTopResources.DataSource = dt;

                if (dgvTopResources.Columns.Count > 0)
                {
                    dgvTopResources.Columns["#"].Width = 40;
                    dgvTopResources.Columns["Tiêu Đề"].Width = 150;
                    dgvTopResources.Columns["Môn Học"].Width = 100;
                    dgvTopResources.Columns["Tác Giả"].Width = 100;
                    dgvTopResources.Columns["Lượt Xem"].Width = 80;
                    dgvTopResources.Columns["Tải Xuống"].Width = 80;
                    dgvTopResources.Columns["Đánh Giá"].Width = 70;
                    dgvTopResources.Columns["Ngày Tải"].Width = 100;
                    
                    if (dgvTopResources.Columns["Đánh Giá"] != null)
                    {
                        dgvTopResources.Columns["Đánh Giá"].DefaultCellStyle.Format = "0.0";
                    }
                    if (dgvTopResources.Columns["Ngày Tải"] != null)
                    {
                        dgvTopResources.Columns["Ngày Tải"].DefaultCellStyle.Format = "dd/MM/yyyy";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải tài liệu theo thời gian: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tải top người dùng theo khoảng thời gian
        /// </summary>
        private void LoadTopUsersFiltered(DateTime fromDate, DateTime toDate)
        {
            try
            {

                string query = @"
                    SELECT TOP 10
                        ROW_NUMBER() OVER (ORDER BY TotalActivity DESC) AS [#],
                        u.FullName AS [Họ Tên],
                        u.Role AS [Vai Trò],
                        ResourceCount AS [Tài Liệu],
                        CommentCount AS [Bình Luận],
                        RatingCount AS [Đánh Giá],
                        TotalActivity AS [Tổng Hoạt Động]
                    FROM Users u
                    CROSS APPLY (
                        SELECT 
                            ISNULL((SELECT COUNT(*) FROM KnowledgeResources 
                                    WHERE UploadedBy = u.UserID 
                                    AND CAST(UploadDate AS DATE) BETWEEN CAST(@FromDate AS DATE) AND CAST(@ToDate AS DATE)), 0) AS ResourceCount,
                            ISNULL((SELECT COUNT(*) FROM Comments 
                                    WHERE UserID = u.UserID 
                                    AND CAST(CommentDate AS DATE) BETWEEN CAST(@FromDate AS DATE) AND CAST(@ToDate AS DATE)), 0) AS CommentCount,
                            ISNULL((SELECT COUNT(*) FROM Ratings 
                                    WHERE UserID = u.UserID 
                                    AND CAST(RatingDate AS DATE) BETWEEN CAST(@FromDate AS DATE) AND CAST(@ToDate AS DATE)), 0) AS RatingCount
                    ) AS Counts
                    CROSS APPLY (
                        SELECT (ResourceCount + CommentCount + RatingCount) AS TotalActivity
                    ) AS Total
                    WHERE u.Status = 1 AND TotalActivity > 0
                    ORDER BY TotalActivity DESC";

                SqlParameter[] parameters = {
                    DatabaseHelper.CreateParameter("@FromDate", fromDate),
                    DatabaseHelper.CreateParameter("@ToDate", toDate)
                };

                DataTable dt = DatabaseHelper.GetDataTable(query, parameters);
                dgvTopUsers.DataSource = dt;

                if (dgvTopUsers.Columns.Count > 0)
                {
                    dgvTopUsers.Columns["#"].Width = 40;
                    dgvTopUsers.Columns["Họ Tên"].Width = 150;
                    dgvTopUsers.Columns["Vai Trò"].Width = 100;
                    dgvTopUsers.Columns["Tài Liệu"].Width = 80;
                    dgvTopUsers.Columns["Bình Luận"].Width = 90;
                    dgvTopUsers.Columns["Đánh Giá"].Width = 80;
                    dgvTopUsers.Columns["Tổng Hoạt Động"].Width = 120;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải người dùng theo thời gian: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tải báo cáo hoạt động hệ thống
        /// </summary>
        private void LoadActivityReport(DateTime fromDate, DateTime toDate)
        {
            try
            {
                // Load hoạt động tài liệu
                string queryResources = @"
                    SELECT TOP 10
                        ROW_NUMBER() OVER (ORDER BY kr.UploadDate DESC) AS [#],
                        kr.Title AS [Tiêu Đề],
                        u.FullName AS [Người Tải],
                        kr.UploadDate AS [Ngày Tải],
                        kr.Status AS [Trạng Thái],
                        kr.ViewsCount AS [Lượt Xem]
                    FROM KnowledgeResources kr
                    LEFT JOIN Users u ON kr.UploadedBy = u.UserID
                    WHERE CAST(kr.UploadDate AS DATE) BETWEEN CAST(@FromDate AS DATE) AND CAST(@ToDate AS DATE)
                    ORDER BY kr.UploadDate DESC";

                SqlParameter[] parameters = {
                    DatabaseHelper.CreateParameter("@FromDate", fromDate),
                    DatabaseHelper.CreateParameter("@ToDate", toDate)
                };

                DataTable dt = DatabaseHelper.GetDataTable(queryResources, parameters);
                dgvTopResources.DataSource = dt;

                if (dgvTopResources.Columns.Count > 0)
                {
                    dgvTopResources.Columns["#"].Width = 40;
                    dgvTopResources.Columns["Tiêu Đề"].Width = 200;
                    dgvTopResources.Columns["Người Tải"].Width = 150;
                    dgvTopResources.Columns["Ngày Tải"].Width = 100;
                    dgvTopResources.Columns["Trạng Thái"].Width = 100;
                    dgvTopResources.Columns["Lượt Xem"].Width = 80;
                    
                    if (dgvTopResources.Columns["Ngày Tải"] != null)
                    {
                        dgvTopResources.Columns["Ngày Tải"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm";
                    }
                }

                // Load hoạt động người dùng
                string queryUsers = @"
                    SELECT TOP 10
                        ROW_NUMBER() OVER (ORDER BY al.Timestamp DESC) AS [#],
                        u.FullName AS [Người Dùng],
                        al.Action AS [Hành Động],
                        al.Timestamp AS [Thời Gian],
                        al.IPAddress AS [IP Address]
                    FROM ActivityLogs al
                    LEFT JOIN Users u ON al.UserID = u.UserID
                    WHERE CAST(al.Timestamp AS DATE) BETWEEN CAST(@FromDate AS DATE) AND CAST(@ToDate AS DATE)
                    ORDER BY al.Timestamp DESC";

                DataTable dtUsers = DatabaseHelper.GetDataTable(queryUsers, parameters);
                dgvTopUsers.DataSource = dtUsers;

                if (dgvTopUsers.Columns.Count > 0)
                {
                    dgvTopUsers.Columns["#"].Width = 40;
                    dgvTopUsers.Columns["Người Dùng"].Width = 150;
                    dgvTopUsers.Columns["Hành Động"].Width = 120;
                    dgvTopUsers.Columns["Thời Gian"].Width = 130;
                    dgvTopUsers.Columns["IP Address"].Width = 100;
                    
                    if (dgvTopUsers.Columns["Thời Gian"] != null)
                    {
                        dgvTopUsers.Columns["Thời Gian"].DefaultCellStyle.Format = "dd/MM/yyyy HH:mm:ss";
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải báo cáo hoạt động: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Sự kiện nút Xuất Excel
        /// </summary>
        private void btnExport_Click(object sender, EventArgs e)
        {
            try
            {
                SaveFileDialog saveDialog = new SaveFileDialog
                {
                    Filter = "CSV Files (*.csv)|*.csv|All Files (*.*)|*.*",
                    Title = "Xuất báo cáo",
                    FileName = $"BaoCao_{DateTime.Now:yyyyMMdd_HHmmss}.csv",
                    DefaultExt = "csv"
                };

                if (saveDialog.ShowDialog() == DialogResult.OK)
                {
                    ExportToCSV(saveDialog.FileName);
                    MessageBox.Show("✅ Xuất báo cáo thành công!\n\nFile: " + saveDialog.FileName, 
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // Mở file sau khi xuất
                    if (MessageBox.Show("Bạn có muốn mở file ngay bây giờ?", "Xác nhận",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        System.Diagnostics.Process.Start(saveDialog.FileName);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xuất báo cáo: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Xuất dữ liệu ra file CSV
        /// </summary>
        private void ExportToCSV(string filePath)
        {
            using (System.IO.StreamWriter writer = new System.IO.StreamWriter(filePath, false, System.Text.Encoding.UTF8))
            {
                // Xuất thống kê tổng quan
                writer.WriteLine("=== THỐNG KÊ TỔNG QUAN ===");
                writer.WriteLine($"Người Dùng,{lblTotalUsers.Text.Split('\n')[1]}");
                writer.WriteLine($"Tài Liệu,{lblTotalResources.Text.Split('\n')[1]}");
                writer.WriteLine($"Lượt Xem,{lblTotalViews.Text.Split('\n')[1]}");
                writer.WriteLine($"Tải Xuống,{lblTotalDownloads.Text.Split('\n')[1]}");
                writer.WriteLine($"Chờ Duyệt,{lblPendingApproval.Text.Split('\n')[1]}");
                writer.WriteLine($"Bình Luận,{lblTotalComments.Text.Split('\n')[1]}");
                writer.WriteLine();

                // Xuất Top Tài Liệu
                writer.WriteLine("=== TOP TÀI LIỆU ===");
                if (dgvTopResources.DataSource != null)
                {
                    DataTable dtResources = (DataTable)dgvTopResources.DataSource;
                    
                    // Ghi header
                    for (int i = 0; i < dtResources.Columns.Count; i++)
                    {
                        writer.Write(dtResources.Columns[i].ColumnName);
                        if (i < dtResources.Columns.Count - 1)
                            writer.Write(",");
                    }
                    writer.WriteLine();

                    // Ghi dữ liệu
                    foreach (DataRow row in dtResources.Rows)
                    {
                        for (int i = 0; i < dtResources.Columns.Count; i++)
                        {
                            string value = row[i].ToString().Replace(",", ";");
                            writer.Write(value);
                            if (i < dtResources.Columns.Count - 1)
                                writer.Write(",");
                        }
                        writer.WriteLine();
                    }
                }
                writer.WriteLine();

                // Xuất Top Người Dùng
                writer.WriteLine("=== TOP NGƯỜI DÙNG ===");
                if (dgvTopUsers.DataSource != null)
                {
                    DataTable dtUsers = (DataTable)dgvTopUsers.DataSource;
                    
                    // Ghi header
                    for (int i = 0; i < dtUsers.Columns.Count; i++)
                    {
                        writer.Write(dtUsers.Columns[i].ColumnName);
                        if (i < dtUsers.Columns.Count - 1)
                            writer.Write(",");
                    }
                    writer.WriteLine();

                    // Ghi dữ liệu
                    foreach (DataRow row in dtUsers.Rows)
                    {
                        for (int i = 0; i < dtUsers.Columns.Count; i++)
                        {
                            string value = row[i].ToString().Replace(",", ";");
                            writer.Write(value);
                            if (i < dtUsers.Columns.Count - 1)
                                writer.Write(",");
                        }
                        writer.WriteLine();
                    }
                }

                // Thông tin bổ sung
                writer.WriteLine();
                writer.WriteLine("=== THÔNG TIN BÁO CÁO ===");
                writer.WriteLine($"Loại báo cáo,{cboReportType.SelectedItem}");
                writer.WriteLine($"Từ ngày,{dtpFrom.Value:dd/MM/yyyy}");
                writer.WriteLine($"Đến ngày,{dtpTo.Value:dd/MM/yyyy}");
                writer.WriteLine($"Thời gian xuất,{DateTime.Now:dd/MM/yyyy HH:mm:ss}");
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
                        Role AS [Vai Trò],
                        COUNT(*) AS [Tổng Số],
                        SUM(CASE WHEN Status = 1 THEN 1 ELSE 0 END) AS [Hoạt Động],
                        SUM(CASE WHEN Status = 0 THEN 1 ELSE 0 END) AS [Không Hoạt Động],
                        SUM(CASE WHEN CreatedDate >= DATEADD(MONTH, -1, GETDATE()) THEN 1 ELSE 0 END) AS [Mới Tháng Này]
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
                        s.SubjectName AS [Môn Học],
                        COUNT(kr.ResourceID) AS [Tổng Tài Liệu],
                        SUM(CASE WHEN kr.Status = 'Approved' THEN 1 ELSE 0 END) AS [Đã Duyệt],
                        SUM(CASE WHEN kr.Status = 'Pending' THEN 1 ELSE 0 END) AS [Chờ Duyệt],
                        SUM(CASE WHEN kr.Status = 'Rejected' THEN 1 ELSE 0 END) AS [Từ Chối],
                        ISNULL(SUM(kr.ViewsCount), 0) AS [Lượt Xem],
                        ISNULL(SUM(kr.DownloadsCount), 0) AS [Tải Xuống],
                        AVG(CAST(r.Score AS FLOAT)) AS [Đánh Giá TB]
                    FROM Subjects s
                    LEFT JOIN KnowledgeResources kr ON s.SubjectID = kr.SubjectID
                    LEFT JOIN Ratings r ON kr.ResourceID = r.ResourceID
                    GROUP BY s.SubjectName, s.SubjectID
                    ORDER BY COUNT(kr.ResourceID) DESC";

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
        /// Báo cáo hoạt động người dùng theo thời gian
        /// </summary>
        public DataTable GetUserActivityReport(DateTime fromDate, DateTime toDate)
        {
            try
            {
                string query = @"
                    SELECT 
                        u.FullName AS [Người Dùng],
                        u.Role AS [Vai Trò],
                        al.Action AS [Hành Động],
                        COUNT(*) AS [Số Lần],
                        MIN(al.Timestamp) AS [Lần Đầu],
                        MAX(al.Timestamp) AS [Lần Cuối]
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

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        #region Chart Methods

        /// <summary>
        /// Khởi tạo các biểu đồ
        /// </summary>
        private void InitializeCharts()
        {
            try
            {
                // Khởi tạo Chart 1: Biểu đồ cột - Tài liệu theo môn học
                chartResourcesBySubject.Series.Clear();
                chartResourcesBySubject.ChartAreas.Clear();
                
                ChartArea area1 = new ChartArea("MainArea1");
                area1.AxisX.Title = "Môn Học";
                area1.AxisY.Title = "Tổng Lượt Xem";
                area1.AxisX.LabelStyle.Angle = -45;
                area1.AxisX.Interval = 1;
                chartResourcesBySubject.ChartAreas.Add(area1);

                Series series1 = new Series("Lượt Xem");
                series1.ChartType = SeriesChartType.Column;
                series1.IsValueShownAsLabel = true;
                series1.Color = Color.FromArgb(70, 130, 180);
                chartResourcesBySubject.Series.Add(series1);

                chartResourcesBySubject.Titles.Clear();
                chartResourcesBySubject.Titles.Add("Tổng Lượt Xem Theo Môn Học");
                chartResourcesBySubject.Titles[0].Font = new Font("Segoe UI", 12, FontStyle.Bold);

                // Khởi tạo Chart 2: Biểu đồ tròn - Trạng thái tài liệu
                chartResourceStatus.Series.Clear();
                chartResourceStatus.ChartAreas.Clear();
                
                ChartArea area2 = new ChartArea("MainArea2");
                chartResourceStatus.ChartAreas.Add(area2);

                Series series2 = new Series("Trạng Thái");
                series2.ChartType = SeriesChartType.Pie;
                series2.IsValueShownAsLabel = true;
                series2.Label = "#PERCENT{P1}";
                series2.LegendText = "#VALX";
                series2.Legend = "Default";
                chartResourceStatus.Series.Add(series2);

                chartResourceStatus.Titles.Clear();
                chartResourceStatus.Titles.Add("Phân Bố Trạng Thái Tài Liệu");
                chartResourceStatus.Titles[0].Font = new Font("Segoe UI", 12, FontStyle.Bold);

                chartResourceStatus.Legends.Clear();
                Legend legend = new Legend("Default");
                legend.Docking = Docking.Right;
                chartResourceStatus.Legends.Add(legend);

                // Khởi tạo Chart 3: Biểu đồ đường - Hoạt động theo thời gian
                chartActivityTrend.Series.Clear();
                chartActivityTrend.ChartAreas.Clear();
                
                ChartArea area3 = new ChartArea("MainArea3");
                area3.AxisX.Title = "Ngày";
                area3.AxisY.Title = "Số Lượng";
                area3.AxisX.LabelStyle.Angle = -45;
                area3.AxisX.IntervalType = DateTimeIntervalType.Days;
                area3.AxisX.Interval = 1;
                chartActivityTrend.ChartAreas.Add(area3);

                Series series3 = new Series("Lượt Xem");
                series3.ChartType = SeriesChartType.Line;
                series3.BorderWidth = 3;
                series3.Color = Color.FromArgb(40, 167, 69);
                series3.MarkerStyle = MarkerStyle.Circle;
                series3.MarkerSize = 8;
                series3.Legend = "Default";
                chartActivityTrend.Series.Add(series3);

                Series series4 = new Series("Tải Xuống");
                series4.ChartType = SeriesChartType.Line;
                series4.BorderWidth = 3;
                series4.Color = Color.FromArgb(220, 53, 69);
                series4.MarkerStyle = MarkerStyle.Square;
                series4.MarkerSize = 8;
                series4.Legend = "Default";
                chartActivityTrend.Series.Add(series4);

                chartActivityTrend.Titles.Clear();
                chartActivityTrend.Titles.Add("📈 Xu Hướng Hoạt Động 7 Ngày Gần Đây");
                chartActivityTrend.Titles[0].Font = new Font("Segoe UI", 12, FontStyle.Bold);

                chartActivityTrend.Legends.Clear();
                Legend legend3 = new Legend("Default");
                legend3.Docking = Docking.Top;
                chartActivityTrend.Legends.Add(legend3);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi khởi tạo biểu đồ: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tải dữ liệu cho các biểu đồ
        /// </summary>
        private void LoadChartData()
        {
            try
            {
                LoadResourcesBySubjectChart();
                LoadResourceStatusChart();
                LoadActivityTrendChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu biểu đồ: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tải biểu đồ tài liệu theo môn học
        /// </summary>
        private void LoadResourcesBySubjectChart()
        {
            try
            {
                string query = @"
                    SELECT TOP 10
                        s.SubjectName,
                        ISNULL(SUM(kr.ViewsCount), 0) AS TotalViews
                    FROM Subjects s
                    LEFT JOIN KnowledgeResources kr ON s.SubjectID = kr.SubjectID
                    WHERE kr.Status = 'Approved'
                    GROUP BY s.SubjectName, s.SubjectID
                    HAVING SUM(kr.ViewsCount) > 0
                    ORDER BY TotalViews DESC";

                DataTable dt = DatabaseHelper.GetDataTable(query);
                
                chartResourcesBySubject.Series[0].Points.Clear();
                
                foreach (DataRow row in dt.Rows)
                {
                    string subjectName = row["SubjectName"].ToString();
                    int totalViews = Convert.ToInt32(row["TotalViews"]);
                    chartResourcesBySubject.Series[0].Points.AddXY(subjectName, totalViews);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải biểu đồ môn học: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tải biểu đồ trạng thái tài liệu
        /// </summary>
        private void LoadResourceStatusChart()
        {
            try
            {
                string query = @"
                    SELECT 
                        Status,
                        COUNT(*) AS Count
                    FROM KnowledgeResources
                    GROUP BY Status";

                DataTable dt = DatabaseHelper.GetDataTable(query);
                
                chartResourceStatus.Series[0].Points.Clear();

                Color[] colors = { 
                    Color.FromArgb(40, 167, 69),   // Approved - Green
                    Color.FromArgb(255, 193, 7),   // Pending - Yellow
                    Color.FromArgb(220, 53, 69)    // Rejected - Red
                };

                string[] statusLabels = { "✅ Đã Duyệt", "⏳ Chờ Duyệt", "❌ Từ Chối" };
                int colorIndex = 0;

                foreach (DataRow row in dt.Rows)
                {
                    string status = row["Status"].ToString();
                    int count = Convert.ToInt32(row["Count"]);
                    
                    string label = status == "Approved" ? statusLabels[0] :
                                   status == "Pending" ? statusLabels[1] : statusLabels[2];
                    
                    DataPoint point = new DataPoint();
                    point.SetValueXY(label, count);
                    point.Color = colors[colorIndex % colors.Length];
                    chartResourceStatus.Series[0].Points.Add(point);
                    colorIndex++;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải biểu đồ trạng thái: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tải biểu đồ xu hướng hoạt động
        /// </summary>
        private void LoadActivityTrendChart()
        {
            try
            {
                string query = @"
                    SELECT 
                        CAST(al.Timestamp AS DATE) AS LogDay,
                        SUM(CASE WHEN al.Action = 'View' THEN 1 ELSE 0 END) AS ViewCount,
                        SUM(CASE WHEN al.Action = 'Download' THEN 1 ELSE 0 END) AS DownloadCount
                    FROM ActivityLogs al
                    WHERE al.Timestamp >= DATEADD(DAY, -7, GETDATE())
                    GROUP BY CAST(al.Timestamp AS DATE)
                    ORDER BY LogDay";

                DataTable dt = DatabaseHelper.GetDataTable(query);
                
                chartActivityTrend.Series["Lượt Xem"].Points.Clear();
                chartActivityTrend.Series["Tải Xuống"].Points.Clear();

                foreach (DataRow row in dt.Rows)
                {
                    DateTime date = Convert.ToDateTime(row["LogDay"]);
                    int viewCount = Convert.ToInt32(row["ViewCount"]);
                    int downloadCount = Convert.ToInt32(row["DownloadCount"]);
                    
                    chartActivityTrend.Series["Lượt Xem"].Points.AddXY(date.ToString("dd/MM"), viewCount);
                    chartActivityTrend.Series["Tải Xuống"].Points.AddXY(date.ToString("dd/MM"), downloadCount);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải biểu đồ xu hướng: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        #endregion

    }
}
