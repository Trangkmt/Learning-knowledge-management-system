using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LEARNING_KNOWLEDGE_MANAGEMENT_SYSTEM
{
    public partial class frmRegister : Form
    {
        public frmRegister()
        {
            InitializeComponent();
        }

        private void frmRegister_Load(object sender, EventArgs e)
        {
            cboRole.Items.AddRange(new string[] { "Admin", "Lecturer", "Student" });
            cboRole.SelectedIndex = 2;
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            try
            {
                // Validation
                if (string.IsNullOrWhiteSpace(txtFullName.Text))
                {
                    MessageBox.Show("Vui lòng nhập Họ tên!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtFullName.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtEmail.Text))
                {
                    MessageBox.Show("Vui lòng nhập Email!", "Thông báo",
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

                // Generate username from email
                string username = txtEmail.Text.Trim().Split('@')[0];

                // Check if email already exists
                string checkEmailQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                int emailCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkEmailQuery,
                    DatabaseHelper.CreateParameter("@Email", txtEmail.Text.Trim())));

                if (emailCount > 0)
                {
                    MessageBox.Show("❌ Email đã tồn tại, vui lòng chọn email khác!", "Thông báo",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Check if username already exists
                string checkUsernameQuery = "SELECT COUNT(*) FROM Users WHERE Username = @Username";
                int usernameCount = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkUsernameQuery,
                    DatabaseHelper.CreateParameter("@Username", username)));

                if (usernameCount > 0)
                {
                    // Add a number to make it unique
                    username = username + DateTime.Now.ToString("yyyyMMddHHmmss");
                }

                // Insert new user - QLHT schema uses Username and PasswordHash
                string insertQuery = @"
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

                int result = DatabaseHelper.ExecuteNonQuery(insertQuery, parameters);

                if (result > 0)
                {
                    MessageBox.Show($"✅ Đăng ký thành công!\nUsername: {username}\nBạn có thể đăng nhập ngay.",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    // Return to login
                    frmLogin login = new frmLogin();
                    this.Hide();
                    login.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi đăng ký: " + ex.Message, "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            this.Hide();
            login.Show();
        }

        private void txtFullName_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtEmail_TextChanged(object sender, EventArgs e)
        {

        }

        private void lblFullName_Click(object sender, EventArgs e)
        {

        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }
    }
}
