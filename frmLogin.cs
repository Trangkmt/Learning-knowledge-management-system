using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LEARNING_KNOWLEDGE_MANAGEMENT_SYSTEM
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Vui lòng nhập Email/Username!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtEmail.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtPassword.Text))
                {
                    MessageBox.Show("Vui lòng nhập Password!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtPassword.Focus();
                    return;
                }

                // Query to authenticate user - QLHT schema uses Username and Email
                string query = @"
                    SELECT UserID, FullName, Role, Status 
                    FROM Users 
                    WHERE (Email = @EmailOrUsername OR Username = @EmailOrUsername) 
                    AND PasswordHash = @Password";

                SqlParameter[] parameters = {
                    DatabaseHelper.CreateParameter("@EmailOrUsername", txtEmail.Text.Trim()),
                    DatabaseHelper.CreateParameter("@Password", txtPassword.Text.Trim())
                };

                DataTable dt = DatabaseHelper.GetDataTable(query, parameters);

                if (dt.Rows.Count > 0)
                {
                    DataRow row = dt.Rows[0];
                    int userID = Convert.ToInt32(row["UserID"]);
                    string fullName = row["FullName"].ToString();
                    string role = row["Role"].ToString();
                    bool status = Convert.ToBoolean(row["Status"]);

                    if (!status)
                    {
                        MessageBox.Show("❌ Tài khoản của bạn đã bị vô hiệu hóa!", "Thông báo", 
                            MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }

                    MessageBox.Show($"🎉 Đăng nhập thành công!\nXin chào, {fullName} ({role})", 
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Log activity
                    LogLoginActivity(userID);

                    // Update last login
                    UpdateLastLogin(userID);

                    // Open main form
                    MDIMain mainForm = new MDIMain(userID, role);
                    this.Hide();
                    mainForm.FormClosed += (s, args) => this.Close();
                    mainForm.Show();
                }
                else
                {
                    MessageBox.Show("❌ Email/Username hoặc Password không đúng!", "Lỗi đăng nhập", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txtPassword.Clear();
                    txtPassword.Focus();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đăng nhập: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            frmRegister reg = new frmRegister();
            reg.Show();
            this.Hide();
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            // Test connection on load
            if (!DatabaseHelper.TestConnection())
            {
                MessageBox.Show("⚠️ Không thể kết nối database QLHT!\nVui lòng kiểm tra:\n" +
                    "1. SQL Server LocalDB đã cài đặt\n" +
                    "2. Database QLHT đã được tạo (chạy QLHT.sql)", 
                    "Lỗi kết nối", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            
            // Set initial focus
            if (txtEmail != null)
                txtEmail.Focus();
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            frmChangePassword cp = new frmChangePassword();
            cp.Show();
            this.Hide();
        }

        /// <summary>
        /// Log hoạt động đăng nhập
        /// </summary>
        private void LogLoginActivity(int userID)
        {
            try
            {
                string query = @"
                    INSERT INTO ActivityLogs (UserID, Action, IPAddress)
                    VALUES (@UserID, @Action, @IPAddress)";

                SqlParameter[] parameters = {
                    DatabaseHelper.CreateParameter("@UserID", userID),
                    DatabaseHelper.CreateParameter("@Action", "Login"),
                    DatabaseHelper.CreateParameter("@IPAddress", GetLocalIPAddress())
                };

                DatabaseHelper.ExecuteNonQuery(query, parameters);
            }
            catch
            {
                // Silent fail for logging
            }
        }

        /// <summary>
        /// Cập nhật thời gian đăng nhập cuối
        /// </summary>
        private void UpdateLastLogin(int userID)
        {
            try
            {
                string query = "UPDATE Users SET LastLogin = GETDATE() WHERE UserID = @UserID";
                DatabaseHelper.ExecuteNonQuery(query, DatabaseHelper.CreateParameter("@UserID", userID));
            }
            catch
            {
                // Silent fail
            }
        }

        /// <summary>
        /// Lấy địa chỉ IP local
        /// </summary>
        private string GetLocalIPAddress()
        {
            try
            {
                var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
                return "127.0.0.1";
            }
            catch
            {
                return "Unknown";
            }
        }

        private void lblPassword_Click(object sender, EventArgs e)
        {

        }
    }
}