namespace LEARNING_KNOWLEDGE_MANAGEMENT_SYSTEM
{
    partial class FrmReport
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea2 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend2 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.Windows.Forms.DataVisualization.Charting.Series series4 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.panel1 = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.groupBoxStats = new System.Windows.Forms.GroupBox();
            this.lblTotalUsers = new System.Windows.Forms.Label();
            this.lblTotalResources = new System.Windows.Forms.Label();
            this.lblTotalViews = new System.Windows.Forms.Label();
            this.lblTotalDownloads = new System.Windows.Forms.Label();
            this.lblPendingApproval = new System.Windows.Forms.Label();
            this.lblTotalComments = new System.Windows.Forms.Label();
            this.groupBoxReports = new System.Windows.Forms.GroupBox();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvTopResources = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            this.dgvTopUsers = new System.Windows.Forms.DataGridView();
            this.groupBoxFilters = new System.Windows.Forms.GroupBox();
            this.cboReportType = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.groupBoxCharts = new System.Windows.Forms.GroupBox();
            this.chartResourcesBySubject = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartResourceStatus = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.chartActivityTrend = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.panel1.SuspendLayout();
            this.groupBoxStats.SuspendLayout();
            this.groupBoxReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopResources)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopUsers)).BeginInit();
            this.groupBoxFilters.SuspendLayout();
            this.groupBoxCharts.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartResourcesBySubject)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartResourceStatus)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartActivityTrend)).BeginInit();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.panel1.Controls.Add(this.lblTitle);
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1664, 109);
            this.panel1.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(1664, 109);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "📊 REPORT - ANALYSIS";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBoxStats
            // 
            this.groupBoxStats.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxStats.BackColor = System.Drawing.Color.White;
            this.groupBoxStats.Controls.Add(this.lblTotalUsers);
            this.groupBoxStats.Controls.Add(this.lblTotalResources);
            this.groupBoxStats.Controls.Add(this.lblTotalViews);
            this.groupBoxStats.Controls.Add(this.lblTotalDownloads);
            this.groupBoxStats.Controls.Add(this.lblPendingApproval);
            this.groupBoxStats.Controls.Add(this.lblTotalComments);
            this.groupBoxStats.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBoxStats.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.groupBoxStats.Location = new System.Drawing.Point(30, 141);
            this.groupBoxStats.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBoxStats.Name = "groupBoxStats";
            this.groupBoxStats.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBoxStats.Size = new System.Drawing.Size(1604, 188);
            this.groupBoxStats.TabIndex = 1;
            this.groupBoxStats.TabStop = false;
            this.groupBoxStats.Text = "📈 THỐNG KÊ TỔNG QUAN";
            // 
            // lblTotalUsers
            // 
            this.lblTotalUsers.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTotalUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.lblTotalUsers.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalUsers.ForeColor = System.Drawing.Color.White;
            this.lblTotalUsers.Location = new System.Drawing.Point(-38, 47);
            this.lblTotalUsers.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalUsers.Name = "lblTotalUsers";
            this.lblTotalUsers.Size = new System.Drawing.Size(255, 109);
            this.lblTotalUsers.TabIndex = 0;
            this.lblTotalUsers.Text = "👥 Người Dùng\r\n0";
            this.lblTotalUsers.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalResources
            // 
            this.lblTotalResources.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTotalResources.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.lblTotalResources.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalResources.ForeColor = System.Drawing.Color.White;
            this.lblTotalResources.Location = new System.Drawing.Point(247, 47);
            this.lblTotalResources.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalResources.Name = "lblTotalResources";
            this.lblTotalResources.Size = new System.Drawing.Size(255, 109);
            this.lblTotalResources.TabIndex = 1;
            this.lblTotalResources.Text = "📚 Tài Liệu\r\n0";
            this.lblTotalResources.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalViews
            // 
            this.lblTotalViews.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTotalViews.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.lblTotalViews.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalViews.ForeColor = System.Drawing.Color.Black;
            this.lblTotalViews.Location = new System.Drawing.Point(532, 47);
            this.lblTotalViews.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalViews.Name = "lblTotalViews";
            this.lblTotalViews.Size = new System.Drawing.Size(255, 109);
            this.lblTotalViews.TabIndex = 2;
            this.lblTotalViews.Text = "👁️ Lượt Xem\r\n0";
            this.lblTotalViews.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalDownloads
            // 
            this.lblTotalDownloads.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTotalDownloads.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.lblTotalDownloads.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalDownloads.ForeColor = System.Drawing.Color.White;
            this.lblTotalDownloads.Location = new System.Drawing.Point(817, 47);
            this.lblTotalDownloads.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalDownloads.Name = "lblTotalDownloads";
            this.lblTotalDownloads.Size = new System.Drawing.Size(255, 109);
            this.lblTotalDownloads.TabIndex = 3;
            this.lblTotalDownloads.Text = "⬇️ Tải Xuống\r\n0";
            this.lblTotalDownloads.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblPendingApproval
            // 
            this.lblPendingApproval.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblPendingApproval.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.lblPendingApproval.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPendingApproval.ForeColor = System.Drawing.Color.White;
            this.lblPendingApproval.Location = new System.Drawing.Point(1102, 47);
            this.lblPendingApproval.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblPendingApproval.Name = "lblPendingApproval";
            this.lblPendingApproval.Size = new System.Drawing.Size(255, 109);
            this.lblPendingApproval.TabIndex = 4;
            this.lblPendingApproval.Text = "⏳ Chờ Duyệt\r\n0";
            this.lblPendingApproval.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalComments
            // 
            this.lblTotalComments.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.lblTotalComments.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblTotalComments.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalComments.ForeColor = System.Drawing.Color.White;
            this.lblTotalComments.Location = new System.Drawing.Point(1387, 47);
            this.lblTotalComments.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTotalComments.Name = "lblTotalComments";
            this.lblTotalComments.Size = new System.Drawing.Size(255, 109);
            this.lblTotalComments.TabIndex = 5;
            this.lblTotalComments.Text = "💬 Bình Luận\r\n0";
            this.lblTotalComments.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // groupBoxReports
            // 
            this.groupBoxReports.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxReports.BackColor = System.Drawing.Color.White;
            this.groupBoxReports.Controls.Add(this.label1);
            this.groupBoxReports.Controls.Add(this.dgvTopResources);
            this.groupBoxReports.Controls.Add(this.label2);
            this.groupBoxReports.Controls.Add(this.dgvTopUsers);
            this.groupBoxReports.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBoxReports.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.groupBoxReports.Location = new System.Drawing.Point(30, 516);
            this.groupBoxReports.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBoxReports.Name = "groupBoxReports";
            this.groupBoxReports.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBoxReports.Size = new System.Drawing.Size(1604, 3230);
            this.groupBoxReports.TabIndex = 3;
            this.groupBoxReports.TabStop = false;
            this.groupBoxReports.Text = "📋 BÁO CÁO CHI TIẾT";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label1.Location = new System.Drawing.Point(30, 47);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(399, 37);
            this.label1.TabIndex = 0;
            this.label1.Text = "🏆 Top 10 Tài Liệu Xem Nhiều";
            // 
            // dgvTopResources
            // 
            this.dgvTopResources.AllowUserToAddRows = false;
            this.dgvTopResources.AllowUserToDeleteRows = false;
            this.dgvTopResources.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTopResources.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopResources.BackgroundColor = System.Drawing.Color.White;
            this.dgvTopResources.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopResources.Location = new System.Drawing.Point(30, 94);
            this.dgvTopResources.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvTopResources.Name = "dgvTopResources";
            this.dgvTopResources.ReadOnly = true;
            this.dgvTopResources.RowHeadersWidth = 51;
            this.dgvTopResources.RowTemplate.Height = 24;
            this.dgvTopResources.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopResources.Size = new System.Drawing.Size(1544, 225);
            this.dgvTopResources.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.label2.Location = new System.Drawing.Point(30, 351);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(428, 37);
            this.label2.TabIndex = 2;
            this.label2.Text = "👑 Top 10 Người Dùng Tích Cực";
            // 
            // dgvTopUsers
            // 
            this.dgvTopUsers.AllowUserToAddRows = false;
            this.dgvTopUsers.AllowUserToDeleteRows = false;
            this.dgvTopUsers.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTopUsers.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvTopUsers.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTopUsers.Location = new System.Drawing.Point(30, 398);
            this.dgvTopUsers.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dgvTopUsers.Name = "dgvTopUsers";
            this.dgvTopUsers.ReadOnly = true;
            this.dgvTopUsers.RowHeadersWidth = 51;
            this.dgvTopUsers.RowTemplate.Height = 24;
            this.dgvTopUsers.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTopUsers.Size = new System.Drawing.Size(1544, 237);
            this.dgvTopUsers.TabIndex = 3;
            // 
            // groupBoxFilters
            // 
            this.groupBoxFilters.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxFilters.BackColor = System.Drawing.Color.White;
            this.groupBoxFilters.Controls.Add(this.cboReportType);
            this.groupBoxFilters.Controls.Add(this.label3);
            this.groupBoxFilters.Controls.Add(this.dtpFrom);
            this.groupBoxFilters.Controls.Add(this.dtpTo);
            this.groupBoxFilters.Controls.Add(this.label4);
            this.groupBoxFilters.Controls.Add(this.label5);
            this.groupBoxFilters.Controls.Add(this.btnRefresh);
            this.groupBoxFilters.Controls.Add(this.btnExport);
            this.groupBoxFilters.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBoxFilters.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.groupBoxFilters.Location = new System.Drawing.Point(30, 344);
            this.groupBoxFilters.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBoxFilters.Name = "groupBoxFilters";
            this.groupBoxFilters.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBoxFilters.Size = new System.Drawing.Size(1604, 156);
            this.groupBoxFilters.TabIndex = 2;
            this.groupBoxFilters.TabStop = false;
            this.groupBoxFilters.Text = "🔍 BỘ LỌC";
            // 
            // cboReportType
            // 
            this.cboReportType.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.cboReportType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cboReportType.FormattingEnabled = true;
            this.cboReportType.Location = new System.Drawing.Point(145, 55);
            this.cboReportType.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.cboReportType.Name = "cboReportType";
            this.cboReportType.Size = new System.Drawing.Size(265, 45);
            this.cboReportType.TabIndex = 0;
            // 
            // label3
            // 
            this.label3.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label3.Location = new System.Drawing.Point(-38, 59);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(175, 37);
            this.label3.TabIndex = 1;
            this.label3.Text = "Loại báo cáo:";
            // 
            // dtpFrom
            // 
            this.dtpFrom.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dtpFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFrom.Location = new System.Drawing.Point(550, 55);
            this.dtpFrom.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(223, 43);
            this.dtpFrom.TabIndex = 2;
            // 
            // dtpTo
            // 
            this.dtpTo.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.dtpTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpTo.Location = new System.Drawing.Point(915, 55);
            this.dtpTo.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(223, 43);
            this.dtpTo.TabIndex = 3;
            // 
            // label4
            // 
            this.label4.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label4.Location = new System.Drawing.Point(434, 59);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(118, 37);
            this.label4.TabIndex = 4;
            this.label4.Text = "Từ ngày:";
            // 
            // label5
            // 
            this.label5.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.label5.Location = new System.Drawing.Point(782, 59);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(136, 37);
            this.label5.TabIndex = 5;
            this.label5.Text = "Đến ngày:";
            // 
            // btnRefresh
            // 
            this.btnRefresh.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(123)))), ((int)(((byte)(255)))));
            this.btnRefresh.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRefresh.FlatAppearance.BorderSize = 0;
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(1177, 47);
            this.btnRefresh.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(225, 62);
            this.btnRefresh.TabIndex = 6;
            this.btnRefresh.Text = "🔄 Làm Mới";
            this.btnRefresh.UseVisualStyleBackColor = false;
            this.btnRefresh.Click += new System.EventHandler(this.btnRefresh_Click);
            // 
            // btnExport
            // 
            this.btnExport.Anchor = System.Windows.Forms.AnchorStyles.Top;
            this.btnExport.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(167)))), ((int)(((byte)(69)))));
            this.btnExport.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExport.FlatAppearance.BorderSize = 0;
            this.btnExport.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExport.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExport.ForeColor = System.Drawing.Color.White;
            this.btnExport.Location = new System.Drawing.Point(1417, 47);
            this.btnExport.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(225, 62);
            this.btnExport.TabIndex = 7;
            this.btnExport.Text = "📥 Xuất Excel";
            this.btnExport.UseVisualStyleBackColor = false;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            // 
            // groupBoxCharts
            // 
            this.groupBoxCharts.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBoxCharts.BackColor = System.Drawing.Color.White;
            this.groupBoxCharts.Controls.Add(this.chartResourcesBySubject);
            this.groupBoxCharts.Controls.Add(this.chartResourceStatus);
            this.groupBoxCharts.Controls.Add(this.chartActivityTrend);
            this.groupBoxCharts.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.groupBoxCharts.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(70)))), ((int)(((byte)(130)))), ((int)(((byte)(180)))));
            this.groupBoxCharts.Location = new System.Drawing.Point(30, 1200);
            this.groupBoxCharts.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBoxCharts.Name = "groupBoxCharts";
            this.groupBoxCharts.Padding = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.groupBoxCharts.Size = new System.Drawing.Size(1604, 900);
            this.groupBoxCharts.TabIndex = 4;
            this.groupBoxCharts.TabStop = false;
            this.groupBoxCharts.Text = "📊 BIỂU ĐỒ TRỰC QUAN";
            // 
            // chartResourcesBySubject
            // 
            this.chartResourcesBySubject.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea1.Name = "ChartArea1";
            this.chartResourcesBySubject.ChartAreas.Add(chartArea1);
            this.chartResourcesBySubject.Location = new System.Drawing.Point(653, 78);
            this.chartResourcesBySubject.Name = "chartResourcesBySubject";
            series1.ChartArea = "ChartArea1";
            series1.Name = "Series1";
            this.chartResourcesBySubject.Series.Add(series1);
            this.chartResourcesBySubject.Size = new System.Drawing.Size(921, 387);
            this.chartResourcesBySubject.TabIndex = 0;
            this.chartResourcesBySubject.Text = "chart1";
            // 
            // chartResourceStatus
            // 
            this.chartResourceStatus.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left)));
            chartArea2.Name = "ChartArea2";
            this.chartResourceStatus.ChartAreas.Add(chartArea2);
            legend1.Name = "Legend1";
            this.chartResourceStatus.Legends.Add(legend1);
            this.chartResourceStatus.Location = new System.Drawing.Point(30, 78);
            this.chartResourceStatus.Name = "chartResourceStatus";
            series2.ChartArea = "ChartArea2";
            series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series2.Legend = "Legend1";
            series2.Name = "Series1";
            this.chartResourceStatus.Series.Add(series2);
            this.chartResourceStatus.Size = new System.Drawing.Size(617, 333);
            this.chartResourceStatus.TabIndex = 1;
            this.chartResourceStatus.Text = "chart2";
            // 
            // chartActivityTrend
            // 
            this.chartActivityTrend.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            chartArea3.Name = "ChartArea3";
            this.chartActivityTrend.ChartAreas.Add(chartArea3);
            legend2.Name = "Legend1";
            this.chartActivityTrend.Legends.Add(legend2);
            this.chartActivityTrend.Location = new System.Drawing.Point(890, 471);
            this.chartActivityTrend.Name = "chartActivityTrend";
            series3.ChartArea = "ChartArea3";
            series3.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            series4.ChartArea = "ChartArea3";
            series4.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
            series4.Legend = "Legend1";
            series4.Name = "Series2";
            this.chartActivityTrend.Series.Add(series3);
            this.chartActivityTrend.Series.Add(series4);
            this.chartActivityTrend.Size = new System.Drawing.Size(684, 333);
            this.chartActivityTrend.TabIndex = 2;
            this.chartActivityTrend.Text = "chart3";
            this.chartActivityTrend.Visible = false;
            // 
            // FrmReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScroll = true;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1800, 1718);
            this.Controls.Add(this.groupBoxCharts);
            this.Controls.Add(this.groupBoxReports);
            this.Controls.Add(this.groupBoxFilters);
            this.Controls.Add(this.groupBoxStats);
            this.Controls.Add(this.panel1);
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "FrmReport";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo Cáo & Thống Kê";
            this.Load += new System.EventHandler(this.FrmReport_Load);
            this.panel1.ResumeLayout(false);
            this.groupBoxStats.ResumeLayout(false);
            this.groupBoxReports.ResumeLayout(false);
            this.groupBoxReports.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopResources)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopUsers)).EndInit();
            this.groupBoxFilters.ResumeLayout(false);
            this.groupBoxFilters.PerformLayout();
            this.groupBoxCharts.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartResourcesBySubject)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartResourceStatus)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartActivityTrend)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox groupBoxStats;
        private System.Windows.Forms.Label lblTotalUsers;
        private System.Windows.Forms.Label lblTotalResources;
        private System.Windows.Forms.Label lblTotalViews;
        private System.Windows.Forms.Label lblTotalDownloads;
        private System.Windows.Forms.Label lblPendingApproval;
        private System.Windows.Forms.Label lblTotalComments;
        private System.Windows.Forms.GroupBox groupBoxFilters;
        private System.Windows.Forms.ComboBox cboReportType;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.GroupBox groupBoxReports;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvTopResources;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.DataGridView dgvTopUsers;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.GroupBox groupBoxCharts;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResourcesBySubject;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartResourceStatus;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartActivityTrend;
    }
}