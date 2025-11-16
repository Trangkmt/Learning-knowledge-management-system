using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LEARNING_KNOWLEDGE_MANAGEMENT_SYSTEM
{
    public partial class MDIMain : Form
    {
        private int childFormNumber = 0;
        private int currentUserID = 0;
        private string currentUserRole = "";

        public MDIMain()
        {
            InitializeComponent();
        }

        public MDIMain(int userID, string role)
        {
            InitializeComponent();
            currentUserID = userID;
            currentUserRole = role;
        }

        private void MDIMain_Load(object sender, EventArgs e)
        {
            // Test connection
            if (DatabaseHelper.TestConnection())
            {
                toolStripStatusLabel.Text = "✅ Đã kết nối database QLHT";
                LoadInitialData();
            }
            else
            {
                toolStripStatusLabel.Text = "❌ Lỗi kết nối database";
                MessageBox.Show("Không thể kết nối đến database QLHT. Vui lòng kiểm tra lại!", "Lỗi kết nối", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

            // Set permissions based on role
            SetPermissions();
            
            // Update title with user info
            this.Text = $"Learning Knowledge Management System - {currentUserRole}";
        }

        private void LoadInitialData()
        {
            try
            {
                // Lấy thống kê tổng quan
                DataTable stats = GetDashboardStats();
                
                if (stats != null && stats.Rows.Count > 0)
                {
                    string statusText = "📊 ";
                    foreach (DataRow row in stats.Rows)
                    {
                        statusText += $"{row["Metric"]}: {row["Value"]} | ";
                    }
                    toolStripStatusLabel.Text = statusText.TrimEnd('|', ' ');
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải dữ liệu ban đầu: " + ex.Message);
            }
        }

        private DataTable GetDashboardStats()
        {
            string query = @"
                SELECT 'Users' AS Metric, COUNT(*) AS Value FROM Users
                UNION ALL
                SELECT 'Resources', COUNT(*) FROM KnowledgeResources
                UNION ALL
                SELECT 'Subjects', COUNT(*) FROM Subjects";
            
            return DatabaseHelper.GetDataTable(query);
        }

        private void SetPermissions()
        {
            // Thiết lập quyền truy cập dựa trên role
            if (currentUserRole == "Admin")
            {
                // Admin có full quyền
                quảnLýNgườiDùngToolStripMenuItem.Enabled = true;
                quảnLýTriThứcToolStripMenuItem.Enabled = true;
                đánhGiáVàBáoCáoToolStripMenuItem.Enabled = true;
            }
            else if (currentUserRole == "Lecturer")
            {
                // Lecturer không thể quản lý người dùng
                quảnLýNgườiDùngToolStripMenuItem.Enabled = false;
                quảnLýTriThứcToolStripMenuItem.Enabled = true;
                đánhGiáVàBáoCáoToolStripMenuItem.Enabled = true;
            }
            else // Student
            {
                // Student chỉ xem
                quảnLýNgườiDùngToolStripMenuItem.Enabled = false;
                quảnLýTriThứcToolStripMenuItem.Enabled = true;
                đánhGiáVàBáoCáoToolStripMenuItem.Enabled = false;
            }
        }

        private void ShowNewForm(object sender, EventArgs e)
        {
            Form childForm = new Form();
            childForm.MdiParent = this;
            childForm.Text = "Window " + childFormNumber++;
            childForm.Show();
        }

        private void OpenFile(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            openFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (openFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = openFileDialog.FileName;
            }
        }

        private void SaveAsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Personal);
            saveFileDialog.Filter = "Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (saveFileDialog.ShowDialog(this) == DialogResult.OK)
            {
                string FileName = saveFileDialog.FileName;
            }
        }

        private void ExitToolsStripMenuItem_Click(object sender, EventArgs e)
        {
            // Log activity
            if (currentUserID > 0)
            {
                LogActivity(currentUserID, "Logout", null);
            }
            
            // Close all child forms
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
            
            this.Close();
        }

        private void CutToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void CopyToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void PasteToolStripMenuItem_Click(object sender, EventArgs e)
        {
        }

        private void ToolBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            toolStrip.Visible = toolBarToolStripMenuItem.Checked;
        }

        private void StatusBarToolStripMenuItem_Click(object sender, EventArgs e)
        {
            statusStrip.Visible = statusBarToolStripMenuItem.Checked;
        }

        private void CascadeToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.Cascade);
        }

        private void TileVerticalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileVertical);
        }

        private void TileHorizontalToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.TileHorizontal);
        }

        private void ArrangeIconsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            LayoutMdi(MdiLayout.ArrangeIcons);
        }

        private void CloseAllToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (Form childForm in MdiChildren)
            {
                childForm.Close();
            }
        }

        private void quảnLýNgườiDùngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Close existing frmUser if open
            foreach (Form childForm in MdiChildren)
            {
                if (childForm is frmUser)
                {
                    childForm.Activate();
                    return;
                }
            }

            // Open User Management form
            frmUser userForm = new frmUser();
            userForm.MdiParent = this;
            userForm.Show();
            
            LogActivity(currentUserID, "OpenUserManagement", null);
        }

        private void quảnLýTriThứcToolStripMenuItem_Click(object sender, EventArgs e)
        {
          
        }

        private void đánhGiáVàBáoCáoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // Close existing FrmReport if open
            foreach (Form childForm in MdiChildren)
            {
                if (childForm is FrmReport)
                {
                    childForm.Activate();
                    return;
                }
            }

            // Mở FrmReport
            FrmReport frmReport = new FrmReport();
            frmReport.MdiParent = this;
            frmReport.Show();
            
            LogActivity(currentUserID, "OpenReportForm", null);
        }

        private void fileMenu_Click(object sender, EventArgs e)
        {
        }

        /// <summary>
        /// Ghi log hoạt động người dùng
        /// </summary>
        private void LogActivity(int userID, string action, int? targetID)
        {
            try
            {
                string query = @"
                    INSERT INTO ActivityLogs (UserID, Action, TargetID, IPAddress)
                    VALUES (@UserID, @Action, @TargetID, @IPAddress)";

                SqlParameter[] parameters = {
                    DatabaseHelper.CreateParameter("@UserID", userID),
                    DatabaseHelper.CreateParameter("@Action", action),
                    DatabaseHelper.CreateParameter("@TargetID", targetID),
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

        private void quảnLýTriThứcToolStripMenuItem_Click_1(object sender, EventArgs e)
        {
            // Close existing FrmKnowledge if open
            foreach (Form childForm in MdiChildren)
            {
                if (childForm is FrmKnowledge)
                {
                    childForm.Activate();
                    return;
                }
            }

            // Mở FrmKnowledge với thông tin user
            FrmKnowledge frmKnowledge = new FrmKnowledge(currentUserID, currentUserRole);
            frmKnowledge.MdiParent = this;
            frmKnowledge.Show();

            LogActivity(currentUserID, "OpenKnowledgeForm", null);
        }
    }
}
