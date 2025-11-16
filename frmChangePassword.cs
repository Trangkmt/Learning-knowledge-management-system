using System;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace LEARNING_KNOWLEDGE_MANAGEMENT_SYSTEM
{
    public partial class frmChangePassword : Form
    {
        public frmChangePassword()
        {
            InitializeComponent();
        }

        private void btnChange_Click(object sender, EventArgs e)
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

                if (string.IsNullOrWhiteSpace(txtOldPassword.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu cũ!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtOldPassword.Focus();
                    return;
                }

                if (string.IsNullOrWhiteSpace(txtNewPassword.Text))
                {
                    MessageBox.Show("Vui lòng nhập mật khẩu mới!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtNewPassword.Focus();
                    return;
                }

                if (txtNewPassword.Text.Trim() != txtConfirmPassword.Text.Trim())
                {
                    MessageBox.Show("❌ Mật khẩu mới và xác nhận không khớp!", "Thông báo", 
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtConfirmPassword.Focus();
                    return;
                }

                // Check old password - QLHT schema uses Username and PasswordHash
                string checkQuery = @"
                    SELECT COUNT(*) 
                    FROM Users 
                    WHERE (Email = @EmailOrUsername OR Username = @EmailOrUsername) 
                    AND PasswordHash = @OldPassword";

                SqlParameter[] checkParams = {
                    DatabaseHelper.CreateParameter("@EmailOrUsername", txtEmail.Text.Trim()),
                    DatabaseHelper.CreateParameter("@OldPassword", txtOldPassword.Text.Trim())
                };

                int count = Convert.ToInt32(DatabaseHelper.ExecuteScalar(checkQuery, checkParams));

                if (count == 0)
                {
                    MessageBox.Show("❌ Email/Username hoặc mật khẩu cũ không chính xác!", "Lỗi", 
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // Update password
                string updateQuery = @"
                    UPDATE Users 
                    SET PasswordHash = @NewPassword 
                    WHERE Email = @EmailOrUsername OR Username = @EmailOrUsername";

                SqlParameter[] updateParams = {
                    DatabaseHelper.CreateParameter("@NewPassword", txtNewPassword.Text.Trim()),
                    DatabaseHelper.CreateParameter("@EmailOrUsername", txtEmail.Text.Trim())
                };

                int result = DatabaseHelper.ExecuteNonQuery(updateQuery, updateParams);

                if (result > 0)
                {
                    MessageBox.Show("✅ Đổi mật khẩu thành công!", "Thành công", 
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    this.Hide();
                    frmLogin login = new frmLogin();
                    login.Show();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            this.Hide();
            login.Show();
        }

        private void frmChangePassword_Load(object sender, EventArgs e)
        {

        }
    }
}
