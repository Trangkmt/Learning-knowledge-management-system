using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LEARNING_KNOWLEDGE_MANAGEMENT_SYSTEM
{
    public partial class frmUser : Form
    {
        public frmUser()
        {
            InitializeComponent();
        }

        private void frmUser_Load(object sender, EventArgs e)
        {
            cboRole.Items.AddRange(new string[] { "Admin", "Lecturer", "Student" });
            cboRole.SelectedIndex = 2;
            LoadUsers();
        }

        private void LoadUsers()
        {
            try
            {
                // QLHT schema uses Username and PasswordHash
                string query = @"
                    SELECT 
                        UserID, 
                        Username, 
                        FullName, 
                        Email, 
                        Phone, 
                        PasswordHash AS Password, 
                        Role, 
                        Status, 
                        CreatedDate,
                        LastLogin
                    FROM Users 
                    ORDER BY CreatedDate DESC";

                DataTable dt = DatabaseHelper.GetDataTable(query);
                dgvUsers.DataSource = dt;

                // Hide sensitive columns
                if (dgvUsers.Columns.Contains("Password"))
                    dgvUsers.Columns["Password"].Visible = false;
                if (dgvUsers.Columns.Contains("UserID"))
                    dgvUsers.Columns["UserID"].Width = 50;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách người dùng: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Vui lòng nhập Họ tên!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Vui lòng nhập Email!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Vui lòng nhập Password!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Generate username from email
                string username = txtEmail.Text.Trim().Split('@')[0];
                
                // Check if username exists
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, 
                    DatabaseHelper.CreateParameter("@Username", username)));

                if (count > 0)
                {
                    username = username + DateTime.Now.ToString("yyyyMMddHHmmss");
                }

                // Insert user - QLHT schema
                string query = @"
                    INSERT INTO Users (Username, PasswordHash, FullName, Email, Phone, Role, Status) 
                    VALUES (@Username, @PasswordHash, @FullName, @Email, @Phone, @Role, 1)";

                SqlParameter[] parameters = {
                    DatabaseHelper.CreateParameter("@Username", username),
                    DatabaseHelper.CreateParameter("@PasswordHash", txtPassword.Text.Trim()),
                    DatabaseHelper.CreateParameter("@FullName", txtFullName.Text.Trim()),
                    DatabaseHelper.CreateParameter("@Email", txtEmail.Text.Trim()),
                    DatabaseHelper.CreateParameter("@Phone", txtPhone.Text.Trim()),
                    DatabaseHelper.CreateParameter("@Role", cboRole.Text)
                };

                int rows = DatabaseHelper.ExecuteNonQuery(query, parameters);
                
                if (rows > 0)
                {
                    MessageBox.Show($"✅ Thêm người dùng thành công!\nUsername: {username}", "Thành công", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                txtFullName.Text = row.Cells["FullName"].Value?.ToString() ?? "";
                txtEmail.Text = row.Cells["Email"].Value?.ToString() ?? "";
                txtPhone.Text = row.Cells["Phone"].Value?.ToString() ?? "";
                txtPassword.Text = row.Cells["Password"].Value?.ToString() ?? "";
                cboRole.Text = row.Cells["Role"].Value?.ToString() ?? "Student";
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsers.CurrentRow != null)
                {
                    int userID = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
                    
                    string query = @"
                        UPDATE Users 
                        SET FullName = @FullName, 
                            Email = @Email, 
                            Phone = @Phone, 
                            PasswordHash = @Password, 
                            Role = @Role 
                        WHERE UserID = @UserID";

                    SqlParameter[] parameters = {
                        DatabaseHelper.CreateParameter("@FullName", txtFullName.Text.Trim()),
                        DatabaseHelper.CreateParameter("@Email", txtEmail.Text.Trim()),
                        DatabaseHelper.CreateParameter("@Phone", txtPhone.Text.Trim()),
                        DatabaseHelper.CreateParameter("@Password", txtPassword.Text.Trim()),
                        DatabaseHelper.CreateParameter("@Role", cboRole.Text),
                        DatabaseHelper.CreateParameter("@UserID", userID)
                    };

                    DatabaseHelper.ExecuteNonQuery(query, parameters);
                    MessageBox.Show("✅ Cập nhật thành công!", "Thành công", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsers.CurrentRow != null)
                {
                    int userID = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
                    var confirm = MessageBox.Show("Bạn có chắc muốn xóa người dùng này?", "Xác nhận", 
                        MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    
                    if (confirm == DialogResult.Yes)
                    {
                        string query = "DELETE FROM Users WHERE UserID = @UserID";
                        DatabaseHelper.ExecuteNonQuery(query, 
                            DatabaseHelper.CreateParameter("@UserID", userID));
                        
                        MessageBox.Show("🗑️ Đã xóa người dùng!", "Thành công", 
                            MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadUsers();
                        ClearForm();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnVerify_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvUsers.CurrentRow != null)
                {
                    int userID = Convert.ToInt32(dgvUsers.CurrentRow.Cells["UserID"].Value);
                    
                    string query = "UPDATE Users SET Status = 1 WHERE UserID = @UserID";
                    DatabaseHelper.ExecuteNonQuery(query, 
                        DatabaseHelper.CreateParameter("@UserID", userID));
                    
                    MessageBox.Show("✅ Tài khoản đã được kích hoạt!", "Thành công", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadUsers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearForm()
        {
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtPassword.Clear();
            cboRole.SelectedIndex = 2;
        }
    }
}
