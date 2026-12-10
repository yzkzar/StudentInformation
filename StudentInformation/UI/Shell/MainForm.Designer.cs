namespace StudentInformation.UI.Shell
{
    partial class MainForm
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
            this.components = new System.ComponentModel.Container();
            this.sidebar = new System.Windows.Forms.Panel();
            this.navFlow = new System.Windows.Forms.FlowLayoutPanel();
            this.sidebarFooter = new System.Windows.Forms.Panel();
            this.noteTitle = new System.Windows.Forms.Label();
            this.noteText = new System.Windows.Forms.Label();
            this.brandPanel = new System.Windows.Forms.Panel();
            this.brandMark = new StudentInformation.UI.Theme.BrandMark();
            this.brandTitle = new System.Windows.Forms.Label();
            this.brandSubtitle = new System.Windows.Forms.Label();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.pageHost = new System.Windows.Forms.Panel();
            this.topbar = new System.Windows.Forms.Panel();
            this.topbarBorder = new System.Windows.Forms.Panel();
            this.officeLabel = new System.Windows.Forms.Label();
            this.contextLabel = new System.Windows.Forms.Label();
            this.accountButton = new StudentInformation.UI.Theme.AccountButton();
            this.accountMenu = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.changePasswordItem = new System.Windows.Forms.ToolStripMenuItem();
            this.signOutSeparator = new System.Windows.Forms.ToolStripSeparator();
            this.signOutItem = new System.Windows.Forms.ToolStripMenuItem();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.sidebar.SuspendLayout();
            this.sidebarFooter.SuspendLayout();
            this.brandPanel.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.topbar.SuspendLayout();
            this.accountMenu.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebar
            // 
            this.sidebar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.sidebar.Controls.Add(this.navFlow);
            this.sidebar.Controls.Add(this.sidebarFooter);
            this.sidebar.Controls.Add(this.brandPanel);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(330, 1075);
            this.sidebar.TabIndex = 0;
            // 
            // navFlow
            // 
            this.navFlow.AutoScroll = true;
            this.navFlow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.navFlow.Dock = System.Windows.Forms.DockStyle.Fill;
            this.navFlow.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.navFlow.Location = new System.Drawing.Point(0, 90);
            this.navFlow.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.navFlow.Name = "navFlow";
            this.navFlow.Padding = new System.Windows.Forms.Padding(15, 8, 15, 8);
            this.navFlow.Size = new System.Drawing.Size(330, 915);
            this.navFlow.TabIndex = 1;
            this.navFlow.WrapContents = false;
            // 
            // sidebarFooter
            // 
            this.sidebarFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.sidebarFooter.Controls.Add(this.noteTitle);
            this.sidebarFooter.Controls.Add(this.noteText);
            this.sidebarFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.sidebarFooter.Location = new System.Drawing.Point(0, 1005);
            this.sidebarFooter.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.sidebarFooter.Name = "sidebarFooter";
            this.sidebarFooter.Padding = new System.Windows.Forms.Padding(15, 15, 15, 15);
            this.sidebarFooter.Size = new System.Drawing.Size(330, 70);
            this.sidebarFooter.TabIndex = 2;
            // 
            // noteTitle
            // 
            this.noteTitle.AutoSize = true;
            this.noteTitle.Font = new System.Drawing.Font("Century Gothic", 7.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.noteTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(204)))), ((int)(((byte)(224)))));
            this.noteTitle.Location = new System.Drawing.Point(20, 12);
            this.noteTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.noteTitle.Name = "noteTitle";
            this.noteTitle.Size = new System.Drawing.Size(195, 16);
            this.noteTitle.TabIndex = 0;
            this.noteTitle.Text = "Desktop build · preview data";
            // 
            // noteText
            // 
            this.noteText.Font = new System.Drawing.Font("Century Gothic", 7.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.noteText.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(126)))), ((int)(((byte)(151)))), ((int)(((byte)(179)))));
            this.noteText.Location = new System.Drawing.Point(20, 35);
            this.noteText.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.noteText.Name = "noteText";
            this.noteText.Size = new System.Drawing.Size(290, 22);
            this.noteText.TabIndex = 1;
            this.noteText.Text = "Academic modules connect in stages.";
            // 
            // brandPanel
            // 
            this.brandPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.brandPanel.Controls.Add(this.brandMark);
            this.brandPanel.Controls.Add(this.brandTitle);
            this.brandPanel.Controls.Add(this.brandSubtitle);
            this.brandPanel.Dock = System.Windows.Forms.DockStyle.Top;
            this.brandPanel.Location = new System.Drawing.Point(0, 0);
            this.brandPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.brandPanel.Name = "brandPanel";
            this.brandPanel.Size = new System.Drawing.Size(330, 90);
            this.brandPanel.TabIndex = 0;
            // 
            // brandMark
            // 
            this.brandMark.AccessibleName = "Northbridge College";
            this.brandMark.AccessibleRole = System.Windows.Forms.AccessibleRole.Graphic;
            this.brandMark.BackColor = System.Drawing.Color.Transparent;
            this.brandMark.Location = new System.Drawing.Point(22, 20);
            this.brandMark.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.brandMark.MarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(166)))));
            this.brandMark.Name = "brandMark";
            this.brandMark.Size = new System.Drawing.Size(50, 50);
            this.brandMark.TabIndex = 0;
            // 
            // brandTitle
            // 
            this.brandTitle.AutoSize = true;
            this.brandTitle.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.brandTitle.ForeColor = System.Drawing.Color.White;
            this.brandTitle.Location = new System.Drawing.Point(85, 20);
            this.brandTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.brandTitle.Name = "brandTitle";
            this.brandTitle.Size = new System.Drawing.Size(167, 19);
            this.brandTitle.TabIndex = 1;
            this.brandTitle.Text = "Northbridge College";
            // 
            // brandSubtitle
            // 
            this.brandSubtitle.AutoSize = true;
            this.brandSubtitle.Font = new System.Drawing.Font("Century Gothic", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.brandSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(204)))), ((int)(((byte)(224)))));
            this.brandSubtitle.Location = new System.Drawing.Point(85, 45);
            this.brandSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.brandSubtitle.Name = "brandSubtitle";
            this.brandSubtitle.Size = new System.Drawing.Size(183, 17);
            this.brandSubtitle.TabIndex = 2;
            this.brandSubtitle.Text = "Student Information System";
            // 
            // contentPanel
            // 
            this.contentPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.contentPanel.Controls.Add(this.pageHost);
            this.contentPanel.Controls.Add(this.topbar);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(330, 0);
            this.contentPanel.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(1370, 1075);
            this.contentPanel.TabIndex = 1;
            // 
            // pageHost
            // 
            this.pageHost.AutoScroll = true;
            this.pageHost.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.pageHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageHost.Location = new System.Drawing.Point(0, 80);
            this.pageHost.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.pageHost.Name = "pageHost";
            this.pageHost.Padding = new System.Windows.Forms.Padding(35, 35, 35, 35);
            this.pageHost.Size = new System.Drawing.Size(1370, 995);
            this.pageHost.TabIndex = 1;
            // 
            // topbar
            // 
            this.topbar.BackColor = System.Drawing.Color.White;
            this.topbar.Controls.Add(this.topbarBorder);
            this.topbar.Controls.Add(this.officeLabel);
            this.topbar.Controls.Add(this.contextLabel);
            this.topbar.Controls.Add(this.accountButton);
            this.topbar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topbar.Location = new System.Drawing.Point(0, 0);
            this.topbar.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.topbar.Name = "topbar";
            this.topbar.Size = new System.Drawing.Size(1370, 80);
            this.topbar.TabIndex = 0;
            // 
            // topbarBorder
            // 
            this.topbarBorder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(239)))));
            this.topbarBorder.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.topbarBorder.Location = new System.Drawing.Point(0, 79);
            this.topbarBorder.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.topbarBorder.Name = "topbarBorder";
            this.topbarBorder.Size = new System.Drawing.Size(1370, 1);
            this.topbarBorder.TabIndex = 3;
            // 
            // officeLabel
            // 
            this.officeLabel.AutoSize = true;
            this.officeLabel.Font = new System.Drawing.Font("Century Gothic", 9.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.officeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.officeLabel.Location = new System.Drawing.Point(35, 16);
            this.officeLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.officeLabel.Name = "officeLabel";
            this.officeLabel.Size = new System.Drawing.Size(169, 19);
            this.officeLabel.TabIndex = 0;
            this.officeLabel.Text = "Office of the Registrar";
            // 
            // contextLabel
            // 
            this.contextLabel.AutoSize = true;
            this.contextLabel.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contextLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(128)))), ((int)(((byte)(150)))));
            this.contextLabel.Location = new System.Drawing.Point(35, 42);
            this.contextLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.contextLabel.Name = "contextLabel";
            this.contextLabel.Size = new System.Drawing.Size(348, 19);
            this.contextLabel.TabIndex = 1;
            this.contextLabel.Text = "Northbridge College · Student Information System";
            // 
            // accountButton
            // 
            this.accountButton.AccessibleName = "Account menu for admin";
            this.accountButton.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.accountButton.AccountName = "admin";
            this.accountButton.AccountRole = "Administrator";
            this.accountButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.accountButton.Font = new System.Drawing.Font("Century Gothic", 9.25F, System.Drawing.FontStyle.Bold);
            this.accountButton.Location = new System.Drawing.Point(1028, 12);
            this.accountButton.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.accountButton.Name = "accountButton";
            this.accountButton.Size = new System.Drawing.Size(338, 55);
            this.accountButton.TabIndex = 2;
            this.accountButton.Click += new System.EventHandler(this.accountButton_Click);
            // 
            // accountMenu
            // 
            this.accountMenu.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.accountMenu.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.accountMenu.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.changePasswordItem,
            this.signOutSeparator,
            this.signOutItem});
            this.accountMenu.Name = "accountMenu";
            this.accountMenu.ShowImageMargin = false;
            this.accountMenu.Size = new System.Drawing.Size(204, 58);
            // 
            // changePasswordItem
            // 
            this.changePasswordItem.Name = "changePasswordItem";
            this.changePasswordItem.Size = new System.Drawing.Size(203, 24);
            this.changePasswordItem.Text = "Change password…";
            this.changePasswordItem.Click += new System.EventHandler(this.changePasswordItem_Click);
            // 
            // signOutSeparator
            // 
            this.signOutSeparator.Name = "signOutSeparator";
            this.signOutSeparator.Size = new System.Drawing.Size(200, 6);
            // 
            // signOutItem
            // 
            this.signOutItem.Name = "signOutItem";
            this.signOutItem.Size = new System.Drawing.Size(203, 24);
            this.signOutItem.Text = "Sign out";
            this.signOutItem.Click += new System.EventHandler(this.signOutItem_Click);
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1700, 1075);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.sidebar);
            this.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MinimumSize = new System.Drawing.Size(1396, 938);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Northbridge College — Student Information System";
            this.sidebar.ResumeLayout(false);
            this.sidebarFooter.ResumeLayout(false);
            this.sidebarFooter.PerformLayout();
            this.brandPanel.ResumeLayout(false);
            this.brandPanel.PerformLayout();
            this.contentPanel.ResumeLayout(false);
            this.topbar.ResumeLayout(false);
            this.topbar.PerformLayout();
            this.accountMenu.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel sidebar;
        private System.Windows.Forms.FlowLayoutPanel navFlow;
        private System.Windows.Forms.Panel sidebarFooter;
        private System.Windows.Forms.Label noteTitle;
        private System.Windows.Forms.Label noteText;
        private System.Windows.Forms.Panel brandPanel;
        private StudentInformation.UI.Theme.BrandMark brandMark;
        private System.Windows.Forms.Label brandTitle;
        private System.Windows.Forms.Label brandSubtitle;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Panel pageHost;
        private System.Windows.Forms.Panel topbar;
        private System.Windows.Forms.Panel topbarBorder;
        private System.Windows.Forms.Label officeLabel;
        private System.Windows.Forms.Label contextLabel;
        private StudentInformation.UI.Theme.AccountButton accountButton;
        private System.Windows.Forms.ContextMenuStrip accountMenu;
        private System.Windows.Forms.ToolStripMenuItem changePasswordItem;
        private System.Windows.Forms.ToolStripSeparator signOutSeparator;
        private System.Windows.Forms.ToolStripMenuItem signOutItem;
        private System.Windows.Forms.ToolTip toolTip;
    }
}
