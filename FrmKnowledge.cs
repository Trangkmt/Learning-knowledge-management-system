using System;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Windows.Forms;

namespace LEARNING_KNOWLEDGE_MANAGEMENT_SYSTEM
{
    public partial class FrmKnowledge : Form
    {
        private int currentUserID = 0;
        private string currentUserRole = "";
        private string selectedFilePath = "";

        public FrmKnowledge()
        {
            InitializeComponent();
            // Default to Student if no role specified
            currentUserRole = "Student";
        }

        public FrmKnowledge(int userID, string role)
        {
            InitializeComponent();
            currentUserID = userID;
            currentUserRole = role;
        }

        private void FrmKnowledge_Load(object sender, EventArgs e)
        {
            LoadSubjects();
            LoadStatusFilter();
            LoadKnowledgeResources();
            SetPermissions();
        }

        /// <summary>
        /// Thiết lập quyền dựa trên role
        /// </summary>
        private void SetPermissions()
        {
            if (currentUserRole == "Admin")
            {
                // Admin có full quyền
                btnAdd.Visible = true;
                btnEdit.Visible = true;
                btnDelete.Visible = true;
                btnApprove.Visible = true;
                btnReject.Visible = true;
                btnBrowseFile.Visible = true;
                btnClear.Visible = true;
                
                txtTitle.ReadOnly = false;
                txtDescription.ReadOnly = false;
                cboSubject.Enabled = true;
                
                groupBox1.Visible = true;  // Hiện nhóm thông tin tài nguyên
                groupBox2.Visible = true;  // Hiện nhóm chức năng
            }
            else if (currentUserRole == "Lecturer")
            {
                // Lecturer có thể thêm, sửa, xóa tài liệu của mình
                btnAdd.Visible = true;
                btnEdit.Visible = true;
                btnDelete.Visible = true;
                btnApprove.Visible = false;
                btnReject.Visible = false;
                btnBrowseFile.Visible = true;
                btnClear.Visible = true;
                
                txtTitle.ReadOnly = false;
                txtDescription.ReadOnly = false;
                cboSubject.Enabled = true;
                
                groupBox1.Visible = true;
                groupBox2.Visible = true;
            }
            else // Student
            {
                // Student chỉ xem và tìm kiếm
                btnAdd.Visible = false;
                btnEdit.Visible = false;
                btnDelete.Visible = false;
                btnApprove.Visible = false;
                btnReject.Visible = false;
                btnBrowseFile.Visible = false;
                btnClear.Visible = false;
                
                txtTitle.ReadOnly = true;
                txtDescription.ReadOnly = true;
                cboSubject.Enabled = false;
                
                // Ẩn hoàn toàn các nhóm không cần thiết cho Student
                groupBox1.Visible = false;  // Ẩn nhóm thông tin tài nguyên
                groupBox2.Visible = false;  // Ẩn nhóm chức năng
                
                // Mở rộng panel phải để chiếm toàn bộ không gian
                panelLeft.Visible = false;
                panelRight.Dock = DockStyle.Fill;
                
                // Chỉ hiển thị tài nguyên đã được duyệt cho Student
                cboStatusFilter.SelectedIndex = cboStatusFilter.FindString("Approved");
                cboStatusFilter.Enabled = false; // Không cho student thay đổi filter trạng thái
                
                // Update title để phản ánh role
                lblTitle.Text = "📚 TÀI NGUYÊN TRI THỨC";
            }
        }

        /// <summary>
        /// Load danh sách môn học
        /// </summary>
        private void LoadSubjects()
        {
            try
            {
                string query = "SELECT SubjectID, SubjectName FROM Subjects ORDER BY SubjectName";
                DataTable dt = DatabaseHelper.GetDataTable(query);
                
                cboSubject.DisplayMember = "SubjectName";
                cboSubject.ValueMember = "SubjectID";
                cboSubject.DataSource = dt;
                
                if (cboSubject.Items.Count > 0)
                    cboSubject.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách môn học: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Load trạng thái filter
        /// </summary>
        private void LoadStatusFilter()
        {
            cboStatusFilter.Items.Add("-- Tất Cả --");
            cboStatusFilter.Items.Add("Pending");
            cboStatusFilter.Items.Add("Approved");
            cboStatusFilter.Items.Add("Rejected");
            cboStatusFilter.SelectedIndex = 0;
        }

        /// <summary>
        /// Tải danh sách tài nguyên tri thức
        /// </summary>
        private void LoadKnowledgeResources(string searchKeyword = "", string statusFilter = "")
        {
            try
            {
                // Student chỉ xem được tài nguyên đã approved
                if (currentUserRole == "Student" && string.IsNullOrEmpty(statusFilter))
                {
                    statusFilter = "Approved";
                }

                string query = @"
                    SELECT 
                        kr.ResourceID,
                        kr.Title AS [Tiêu Đề],
                        kr.Description AS [Mô Tả],
                        s.SubjectName AS [Môn Học],
                        kr.FileType AS [Loại File],
                        kr.FileSize AS [Kích Thước],
                        kr.UploadDate AS [Ngày Tải],
                        u.FullName AS [Người Tải],
                        kr.Status AS [Trạng Thái],
                        kr.ViewsCount AS [Lượt Xem],
                        kr.DownloadsCount AS [Lượt Tải],
                        ISNULL(AVG(CAST(r.Score AS FLOAT)), 0) AS [Đánh Giá],
                        kr.FilePath,
                        kr.UploadedBy,
                        kr.SubjectID
                    FROM KnowledgeResources kr
                    LEFT JOIN Users u ON kr.UploadedBy = u.UserID
                    LEFT JOIN Subjects s ON kr.SubjectID = s.SubjectID
                    LEFT JOIN Ratings r ON kr.ResourceID = r.ResourceID
                    WHERE 1=1";

                // Apply search filter
                if (!string.IsNullOrEmpty(searchKeyword))
                {
                    query += " AND (kr.Title LIKE @Search OR kr.Description LIKE @Search)";
                }

                // Apply status filter
                if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "-- Tất Cả --")
                {
                    query += " AND kr.Status = @Status";
                }

                query += @"
                    GROUP BY 
                        kr.ResourceID, kr.Title, kr.Description, kr.FilePath,
                        kr.FileType, kr.FileSize, kr.UploadDate, kr.UploadedBy,
                        u.FullName, s.SubjectName, kr.Status, kr.SubjectID,
                        kr.ViewsCount, kr.DownloadsCount
                    ORDER BY kr.UploadDate DESC";

                SqlParameter[] parameters = null;
                
                if (!string.IsNullOrEmpty(searchKeyword) && !string.IsNullOrEmpty(statusFilter) && statusFilter != "-- Tất Cả --")
                {
                    parameters = new SqlParameter[] {
                        DatabaseHelper.CreateParameter("@Search", "%" + searchKeyword + "%"),
                        DatabaseHelper.CreateParameter("@Status", statusFilter)
                    };
                }
                else if (!string.IsNullOrEmpty(searchKeyword))
                {
                    parameters = new SqlParameter[] {
                        DatabaseHelper.CreateParameter("@Search", "%" + searchKeyword + "%")
                    };
                }
                else if (!string.IsNullOrEmpty(statusFilter) && statusFilter != "-- Tất Cả --")
                {
                    parameters = new SqlParameter[] {
                        DatabaseHelper.CreateParameter("@Status", statusFilter)
                    };
                }

                DataTable dt = DatabaseHelper.GetDataTable(query, parameters);
                dgvKnowledge.DataSource = dt;
                
                // Hide unnecessary columns
                if (dgvKnowledge.Columns.Contains("ResourceID"))
                    dgvKnowledge.Columns["ResourceID"].Visible = false;
                if (dgvKnowledge.Columns.Contains("FilePath"))
                    dgvKnowledge.Columns["FilePath"].Visible = false;
                if (dgvKnowledge.Columns.Contains("UploadedBy"))
                    dgvKnowledge.Columns["UploadedBy"].Visible = false;
                if (dgvKnowledge.Columns.Contains("SubjectID"))
                    dgvKnowledge.Columns["SubjectID"].Visible = false;

                // Student không cần thấy trạng thái vì chỉ xem approved
                if (currentUserRole == "Student" && dgvKnowledge.Columns.Contains("Trạng Thái"))
                    dgvKnowledge.Columns["Trạng Thái"].Visible = false;

                // Format columns
                if (dgvKnowledge.Columns.Contains("Kích Thước"))
                {
                    dgvKnowledge.Columns["Kích Thước"].DefaultCellStyle.Format = "N0";
                }
                if (dgvKnowledge.Columns.Contains("Đánh Giá"))
                {
                    dgvKnowledge.Columns["Đánh Giá"].DefaultCellStyle.Format = "N2";
                }

                // Update status bar or label
                string roleText = currentUserRole == "Student" ? " (Chỉ xem)" : "";
                this.Text = $"Quản Lý Tài Nguyên Tri Thức - {dt.Rows.Count} tài nguyên{roleText}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Xử lý khi click vào ô trong DataGridView
        /// </summary>
        private void dgvKnowledge_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                // Student không cần load thông tin chi tiết vào form
                if (currentUserRole == "Student")
                    return;

                DataGridViewRow row = dgvKnowledge.Rows[e.RowIndex];
                
                lblResourceID.Text = row.Cells["ResourceID"].Value?.ToString() ?? "0";
                txtTitle.Text = row.Cells["Tiêu Đề"].Value?.ToString() ?? "";
                txtDescription.Text = row.Cells["Mô Tả"].Value?.ToString() ?? "";
                txtFilePath.Text = row.Cells["FilePath"].Value?.ToString() ?? "";
                
                // Set subject
                if (row.Cells["SubjectID"].Value != null && row.Cells["SubjectID"].Value != DBNull.Value)
                {
                    cboSubject.SelectedValue = Convert.ToInt32(row.Cells["SubjectID"].Value);
                }
            }
        }

        /// <summary>
        /// Xử lý khi double click vào ô - xem chi tiết và tăng views
        /// </summary>
        private void dgvKnowledge_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int resourceID = Convert.ToInt32(dgvKnowledge.Rows[e.RowIndex].Cells["ResourceID"].Value);
                string filePath = dgvKnowledge.Rows[e.RowIndex].Cells["FilePath"].Value?.ToString();
                string title = dgvKnowledge.Rows[e.RowIndex].Cells["Tiêu Đề"].Value?.ToString();
                
                // Increment view count
                IncrementViews(resourceID);
                
                // Show file info or open file
                if (!string.IsNullOrEmpty(filePath) && File.Exists(filePath))
                {
                    try
                    {
                        System.Diagnostics.Process.Start(filePath);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Không thể mở tệp: " + ex.Message, "Lỗi", 
                            MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    // Hiển thị thông tin cho student nếu không có file
                    string message = $"Tài nguyên: {title}\n\n";
                    message += "Tệp không tồn tại hoặc đường dẫn không hợp lệ!\n";
                    message += "Vui lòng liên hệ giảng viên hoặc quản trị viên.";
                    
                    MessageBox.Show(message, "Thông tin tài nguyên", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                
                LoadKnowledgeResources();
            }
        }

        /// <summary>
        /// Chọn file
        /// </summary>
        private void btnBrowseFile_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "All Files (*.*)|*.*|PDF (*.pdf)|*.pdf|Word (*.doc;*.docx)|*.doc;*.docx|PowerPoint (*.ppt;*.pptx)|*.ppt;*.pptx|Video (*.mp4;*.avi)|*.mp4;*.avi";
            openFileDialog.Title = "Chọn tệp tài liệu";
            
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                selectedFilePath = openFileDialog.FileName;
                txtFilePath.Text = selectedFilePath;
            }
        }

        /// <summary>
        /// Thêm tài nguyên tri thức mới
        /// </summary>
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Vui lòng nhập tiêu đề!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTitle.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtFilePath.Text))
                {
                    MessageBox.Show("Vui lòng chọn tệp!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cboSubject.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng chọn môn học!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Get file info
                FileInfo fileInfo = new FileInfo(txtFilePath.Text);
                string fileType = fileInfo.Extension;
                long fileSize = fileInfo.Length;

                string query = @"
                    INSERT INTO KnowledgeResources 
                        (Title, Description, FilePath, FileType, FileSize, UploadedBy, SubjectID, Status)
                    VALUES 
                        (@Title, @Description, @FilePath, @FileType, @FileSize, @UploadedBy, @SubjectID, @Status)";

                SqlParameter[] parameters = {
                    DatabaseHelper.CreateParameter("@Title", txtTitle.Text.Trim()),
                    DatabaseHelper.CreateParameter("@Description", txtDescription.Text.Trim()),
                    DatabaseHelper.CreateParameter("@FilePath", txtFilePath.Text),
                    DatabaseHelper.CreateParameter("@FileType", fileType),
                    DatabaseHelper.CreateParameter("@FileSize", fileSize),
                    DatabaseHelper.CreateParameter("@UploadedBy", currentUserID > 0 ? currentUserID : 1),
                    DatabaseHelper.CreateParameter("@SubjectID", Convert.ToInt32(cboSubject.SelectedValue)),
                    DatabaseHelper.CreateParameter("@Status", "Pending")
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                
                if (result > 0)
                {
                    MessageBox.Show("✅ Thêm tài nguyên thành công! Đang chờ phê duyệt.", "Thành công", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadKnowledgeResources();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm tài nguyên: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Sửa tài nguyên
        /// </summary>
        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblResourceID.Text == "0" || string.IsNullOrEmpty(lblResourceID.Text))
                {
                    MessageBox.Show("Vui lòng chọn tài nguyên cần sửa!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int resourceID = Convert.ToInt32(lblResourceID.Text);
                
                // Check permissions - Lecturer can only edit their own resources
                if (currentUserRole == "Lecturer" && dgvKnowledge.CurrentRow != null)
                {
                    int uploadedBy = Convert.ToInt32(dgvKnowledge.CurrentRow.Cells["UploadedBy"].Value);
                    if (uploadedBy != currentUserID)
                    {
                        MessageBox.Show("Bạn chỉ có thể sửa tài nguyên của mình!", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // Validation
                if (string.IsNullOrWhiteSpace(txtTitle.Text))
                {
                    MessageBox.Show("Vui lòng nhập tiêu đề!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtTitle.Focus();
                    return;
                }

                string query = @"
                    UPDATE KnowledgeResources 
                    SET Title = @Title, 
                        Description = @Description, 
                        SubjectID = @SubjectID";

                // If file path changed, update file info
                if (!string.IsNullOrEmpty(selectedFilePath) && selectedFilePath != txtFilePath.Text)
                {
                    query += ", FilePath = @FilePath, FileType = @FileType, FileSize = @FileSize";
                }

                query += " WHERE ResourceID = @ResourceID";

                SqlParameter[] parameters;
                
                if (!string.IsNullOrEmpty(selectedFilePath) && selectedFilePath != txtFilePath.Text)
                {
                    FileInfo fileInfo = new FileInfo(selectedFilePath);
                    parameters = new SqlParameter[] {
                        DatabaseHelper.CreateParameter("@Title", txtTitle.Text.Trim()),
                        DatabaseHelper.CreateParameter("@Description", txtDescription.Text.Trim()),
                        DatabaseHelper.CreateParameter("@SubjectID", Convert.ToInt32(cboSubject.SelectedValue)),
                        DatabaseHelper.CreateParameter("@FilePath", selectedFilePath),
                        DatabaseHelper.CreateParameter("@FileType", fileInfo.Extension),
                        DatabaseHelper.CreateParameter("@FileSize", fileInfo.Length),
                        DatabaseHelper.CreateParameter("@ResourceID", resourceID)
                    };
                }
                else
                {
                    parameters = new SqlParameter[] {
                        DatabaseHelper.CreateParameter("@Title", txtTitle.Text.Trim()),
                        DatabaseHelper.CreateParameter("@Description", txtDescription.Text.Trim()),
                        DatabaseHelper.CreateParameter("@SubjectID", Convert.ToInt32(cboSubject.SelectedValue)),
                        DatabaseHelper.CreateParameter("@ResourceID", resourceID)
                    };
                }

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                
                if (result > 0)
                {
                    MessageBox.Show("✅ Cập nhật tài nguyên thành công!", "Thành công", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadKnowledgeResources();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi cập nhật tài nguyên: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Xóa tài nguyên
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblResourceID.Text == "0" || string.IsNullOrEmpty(lblResourceID.Text))
                {
                    MessageBox.Show("Vui lòng chọn tài nguyên cần xóa!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int resourceID = Convert.ToInt32(lblResourceID.Text);
                
                // Check permissions - Lecturer can only delete their own resources
                if (currentUserRole == "Lecturer" && dgvKnowledge.CurrentRow != null)
                {
                    int uploadedBy = Convert.ToInt32(dgvKnowledge.CurrentRow.Cells["UploadedBy"].Value);
                    if (uploadedBy != currentUserID)
                    {
                        MessageBox.Show("Bạn chỉ có thể xóa tài nguyên của mình!", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                var confirm = MessageBox.Show("Bạn có chắc muốn xóa tài nguyên này?", "Xác nhận", 
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                
                if (confirm == DialogResult.Yes)
                {
                    string query = "DELETE FROM KnowledgeResources WHERE ResourceID = @ResourceID";
                    SqlParameter[] parameters = {
                        DatabaseHelper.CreateParameter("@ResourceID", resourceID)
                    };

                    int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                    
                    if (result > 0)
                    {
                        MessageBox.Show("🗑️ Đã xóa tài nguyên!", "Thành công", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        ClearForm();
                        LoadKnowledgeResources();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa tài nguyên: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Phê duyệt tài nguyên
        /// </summary>
        private void btnApprove_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblResourceID.Text == "0" || string.IsNullOrEmpty(lblResourceID.Text))
                {
                    MessageBox.Show("Vui lòng chọn tài nguyên cần phê duyệt!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int resourceID = Convert.ToInt32(lblResourceID.Text);
                
                string query = @"
                    UPDATE KnowledgeResources 
                    SET Status = @Status, 
                        ApprovedBy = @ApprovedBy, 
                        ApprovedDate = GETDATE()
                    WHERE ResourceID = @ResourceID";

                SqlParameter[] parameters = {
                    DatabaseHelper.CreateParameter("@Status", "Approved"),
                    DatabaseHelper.CreateParameter("@ApprovedBy", currentUserID > 0 ? currentUserID : 1),
                    DatabaseHelper.CreateParameter("@ResourceID", resourceID)
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                
                if (result > 0)
                {
                    MessageBox.Show("✅ Đã phê duyệt tài nguyên!", "Thành công", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadKnowledgeResources();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi phê duyệt: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Từ chối tài nguyên
        /// </summary>
        private void btnReject_Click(object sender, EventArgs e)
        {
            try
            {
                if (lblResourceID.Text == "0" || string.IsNullOrEmpty(lblResourceID.Text))
                {
                    MessageBox.Show("Vui lòng chọn tài nguyên cần từ chối!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int resourceID = Convert.ToInt32(lblResourceID.Text);
                
                string query = @"
                    UPDATE KnowledgeResources 
                    SET Status = @Status, 
                        ApprovedBy = @ApprovedBy, 
                        ApprovedDate = GETDATE()
                    WHERE ResourceID = @ResourceID";

                SqlParameter[] parameters = {
                    DatabaseHelper.CreateParameter("@Status", "Rejected"),
                    DatabaseHelper.CreateParameter("@ApprovedBy", currentUserID > 0 ? currentUserID : 1),
                    DatabaseHelper.CreateParameter("@ResourceID", resourceID)
                };

                int result = DatabaseHelper.ExecuteNonQuery(query, parameters);
                
                if (result > 0)
                {
                    MessageBox.Show("❌ Đã từ chối tài nguyên!", "Thành công", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearForm();
                    LoadKnowledgeResources();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi từ chối: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Tìm kiếm
        /// </summary>
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string searchKeyword = txtSearch.Text.Trim();
            string statusFilter = cboStatusFilter.SelectedItem?.ToString();
            
            // Student luôn chỉ search trong approved
            if (currentUserRole == "Student")
            {
                statusFilter = "Approved";
            }
            
            LoadKnowledgeResources(searchKeyword, statusFilter);
        }

        /// <summary>
        /// Làm mới danh sách
        /// </summary>
        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            
            if (currentUserRole != "Student")
            {
                cboStatusFilter.SelectedIndex = 0;
            }
            else
            {
                // Student giữ filter Approved
                cboStatusFilter.SelectedIndex = cboStatusFilter.FindString("Approved");
            }
            
            LoadKnowledgeResources();
        }

        /// <summary>
        /// Làm mới form
        /// </summary>
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        /// <summary>
        /// Clear form inputs
        /// </summary>
        private void ClearForm()
        {
            lblResourceID.Text = "0";
            txtTitle.Clear();
            txtDescription.Clear();
            txtFilePath.Clear();
            selectedFilePath = "";
            if (cboSubject.Items.Count > 0)
                cboSubject.SelectedIndex = 0;
        }

        /// <summary>
        /// Tăng số lượt xem
        /// </summary>
        private void IncrementViews(int resourceID)
        {
            try
            {
                string query = "UPDATE KnowledgeResources SET ViewsCount = ViewsCount + 1 WHERE ResourceID = @ResourceID";
                DatabaseHelper.ExecuteNonQuery(query, DatabaseHelper.CreateParameter("@ResourceID", resourceID));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error incrementing views: " + ex.Message);
            }
        }

        /// <summary>
        /// Tăng số lượt tải
        /// </summary>
        public void IncrementDownloads(int resourceID)
        {
            try
            {
                string query = "UPDATE KnowledgeResources SET DownloadsCount = DownloadsCount + 1 WHERE ResourceID = @ResourceID";
                DatabaseHelper.ExecuteNonQuery(query, DatabaseHelper.CreateParameter("@ResourceID", resourceID));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Error incrementing downloads: " + ex.Message);
            }
        }

        private void dgvKnowledge_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
