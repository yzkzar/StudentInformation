namespace StudentInformation.UI.Dashboard
{
    partial class DashboardPage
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.root = new System.Windows.Forms.TableLayoutPanel();
            this.headerPanel = new System.Windows.Forms.Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.previewTag = new System.Windows.Forms.Label();
            this.refreshButton = new StudentInformation.UI.Theme.RoundedButton();
            this.refreshStatus = new System.Windows.Forms.Label();
            this.bannerCard = new StudentInformation.UI.Theme.CardPanel();
            this.bannerLabel = new System.Windows.Forms.Label();
            this.summaryCard = new StudentInformation.UI.Theme.CardPanel();
            this.summaryTitle = new System.Windows.Forms.Label();
            this.summarySubtitle = new System.Windows.Forms.Label();
            this.sampleTag = new System.Windows.Forms.Label();
            this.summaryTable = new System.Windows.Forms.TableLayoutPanel();
            this.bottomTable = new System.Windows.Forms.TableLayoutPanel();
            this.studentsCard = new StudentInformation.UI.Theme.CardPanel();
            this.studentsTable = new System.Windows.Forms.TableLayoutPanel();
            this.studentsTitle = new System.Windows.Forms.Label();
            this.studentsSubtitle = new System.Windows.Forms.Label();
            this.studentsGrid = new System.Windows.Forms.DataGridView();
            this.studentColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.programColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.sectionsCard = new StudentInformation.UI.Theme.CardPanel();
            this.sectionsTable = new System.Windows.Forms.TableLayoutPanel();
            this.sectionsTitle = new System.Windows.Forms.Label();
            this.sectionsSubtitle = new System.Windows.Forms.Label();
            this.sectionsGrid = new System.Windows.Forms.DataGridView();
            this.sectionColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.scheduleColumn = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.root.SuspendLayout();
            this.headerPanel.SuspendLayout();
            this.bannerCard.SuspendLayout();
            this.summaryCard.SuspendLayout();
            this.bottomTable.SuspendLayout();
            this.studentsCard.SuspendLayout();
            this.studentsTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.studentsGrid)).BeginInit();
            this.sectionsCard.SuspendLayout();
            this.sectionsTable.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.sectionsGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // root
            // 
            this.root.ColumnCount = 1;
            this.root.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.Controls.Add(this.headerPanel, 0, 0);
            this.root.Controls.Add(this.bannerCard, 0, 1);
            this.root.Controls.Add(this.summaryCard, 0, 2);
            this.root.Controls.Add(this.bottomTable, 0, 3);
            this.root.Dock = System.Windows.Forms.DockStyle.Fill;
            this.root.Location = new System.Drawing.Point(0, 0);
            this.root.Name = "root";
            this.root.RowCount = 4;
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 88F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 68F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 300F));
            this.root.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.root.Size = new System.Drawing.Size(1040, 740);
            this.root.TabIndex = 0;
            // 
            // headerPanel
            // 
            this.headerPanel.Controls.Add(this.titleLabel);
            this.headerPanel.Controls.Add(this.subtitleLabel);
            this.headerPanel.Controls.Add(this.previewTag);
            this.headerPanel.Controls.Add(this.refreshButton);
            this.headerPanel.Controls.Add(this.refreshStatus);
            this.headerPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.headerPanel.Location = new System.Drawing.Point(0, 0);
            this.headerPanel.Margin = new System.Windows.Forms.Padding(0);
            this.headerPanel.Name = "headerPanel";
            this.headerPanel.Size = new System.Drawing.Size(1040, 88);
            this.headerPanel.TabIndex = 0;
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Century Gothic", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.titleLabel.Location = new System.Drawing.Point(0, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(160, 32);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Dashboard";
            // 
            // subtitleLabel
            // 
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.Font = new System.Drawing.Font("Century Gothic", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(128)))), ((int)(((byte)(150)))));
            this.subtitleLabel.Location = new System.Drawing.Point(2, 38);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(438, 17);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Active-term enrollment, section assignments, and grade completion.";
            // 
            // previewTag
            // 
            this.previewTag.AutoSize = true;
            this.previewTag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(243)))), ((int)(((byte)(251)))));
            this.previewTag.Font = new System.Drawing.Font("Century Gothic", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.previewTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(166)))));
            this.previewTag.Location = new System.Drawing.Point(2, 64);
            this.previewTag.Name = "previewTag";
            this.previewTag.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.previewTag.Size = new System.Drawing.Size(106, 18);
            this.previewTag.TabIndex = 2;
            this.previewTag.Text = "LAYOUT PREVIEW";
            // 
            // refreshButton
            // 
            this.refreshButton.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.refreshButton.BackColor = System.Drawing.Color.Transparent;
            this.refreshButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.refreshButton.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.refreshButton.Location = new System.Drawing.Point(926, 2);
            this.refreshButton.Name = "refreshButton";
            this.refreshButton.Radius = 8;
            this.refreshButton.Size = new System.Drawing.Size(108, 38);
            this.refreshButton.TabIndex = 3;
            this.refreshButton.Text = "Refresh";
            this.refreshButton.Variant = StudentInformation.UI.Theme.ButtonVariant.Secondary;
            // 
            // refreshStatus
            // 
            this.refreshStatus.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.refreshStatus.Font = new System.Drawing.Font("Century Gothic", 7.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.refreshStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(128)))), ((int)(((byte)(150)))));
            this.refreshStatus.Location = new System.Drawing.Point(834, 44);
            this.refreshStatus.Name = "refreshStatus";
            this.refreshStatus.Size = new System.Drawing.Size(200, 18);
            this.refreshStatus.TabIndex = 4;
            this.refreshStatus.Text = "Sample data";
            this.refreshStatus.TextAlign = System.Drawing.ContentAlignment.TopRight;
            // 
            // bannerCard
            // 
            this.bannerCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(207)))), ((int)(((byte)(226)))), ((int)(((byte)(245)))));
            this.bannerCard.Controls.Add(this.bannerLabel);
            this.bannerCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bannerCard.Location = new System.Drawing.Point(0, 94);
            this.bannerCard.Margin = new System.Windows.Forms.Padding(0, 6, 0, 10);
            this.bannerCard.Name = "bannerCard";
            this.bannerCard.Padding = new System.Windows.Forms.Padding(16);
            this.bannerCard.Radius = 8;
            this.bannerCard.Size = new System.Drawing.Size(1040, 52);
            this.bannerCard.SurfaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(243)))), ((int)(((byte)(251)))));
            this.bannerCard.TabIndex = 1;
            // 
            // bannerLabel
            // 
            this.bannerLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bannerLabel.Font = new System.Drawing.Font("Century Gothic", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bannerLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(28)))), ((int)(((byte)(80)))), ((int)(((byte)(137)))));
            this.bannerLabel.Location = new System.Drawing.Point(16, 16);
            this.bannerLabel.Name = "bannerLabel";
            this.bannerLabel.Size = new System.Drawing.Size(1008, 20);
            this.bannerLabel.TabIndex = 0;
            this.bannerLabel.Text = "Preview layout — the desktop build currently connects to the account table only. Academic counts and lists below are sample data until their modules are ported.";
            this.bannerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // summaryCard
            // 
            this.summaryCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(239)))));
            this.summaryCard.Controls.Add(this.summaryTitle);
            this.summaryCard.Controls.Add(this.summarySubtitle);
            this.summaryCard.Controls.Add(this.sampleTag);
            this.summaryCard.Controls.Add(this.summaryTable);
            this.summaryCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.summaryCard.Location = new System.Drawing.Point(0, 162);
            this.summaryCard.Margin = new System.Windows.Forms.Padding(0, 6, 0, 10);
            this.summaryCard.Name = "summaryCard";
            this.summaryCard.Padding = new System.Windows.Forms.Padding(0);
            this.summaryCard.Radius = 12;
            this.summaryCard.Size = new System.Drawing.Size(1040, 284);
            this.summaryCard.TabIndex = 2;
            // 
            // summaryTitle
            // 
            this.summaryTitle.AutoSize = true;
            this.summaryTitle.Font = new System.Drawing.Font("Century Gothic", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.summaryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.summaryTitle.Location = new System.Drawing.Point(22, 16);
            this.summaryTitle.Name = "summaryTitle";
            this.summaryTitle.Size = new System.Drawing.Size(186, 18);
            this.summaryTitle.TabIndex = 0;
            this.summaryTitle.Text = "Academic term overview";
            // 
            // summarySubtitle
            // 
            this.summarySubtitle.AutoSize = true;
            this.summarySubtitle.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.summarySubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(128)))), ((int)(((byte)(150)))));
            this.summarySubtitle.Location = new System.Drawing.Point(22, 38);
            this.summarySubtitle.Name = "summarySubtitle";
            this.summarySubtitle.Size = new System.Drawing.Size(469, 16);
            this.summarySubtitle.TabIndex = 1;
            this.summarySubtitle.Text = "Sample counts for the active term. Live values replace these as modules are connected.";
            // 
            // sampleTag
            // 
            this.sampleTag.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.sampleTag.AutoSize = true;
            this.sampleTag.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(234)))), ((int)(((byte)(243)))), ((int)(((byte)(251)))));
            this.sampleTag.Font = new System.Drawing.Font("Century Gothic", 7F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sampleTag.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(99)))), ((int)(((byte)(166)))));
            this.sampleTag.Location = new System.Drawing.Point(930, 18);
            this.sampleTag.Name = "sampleTag";
            this.sampleTag.Padding = new System.Windows.Forms.Padding(8, 3, 8, 3);
            this.sampleTag.Size = new System.Drawing.Size(88, 18);
            this.sampleTag.TabIndex = 2;
            this.sampleTag.Text = "SAMPLE DATA";
            // 
            // summaryTable
            // 
            this.summaryTable.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.summaryTable.ColumnCount = 1;
            this.summaryTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.summaryTable.Location = new System.Drawing.Point(22, 64);
            this.summaryTable.Name = "summaryTable";
            this.summaryTable.RowCount = 4;
            this.summaryTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.summaryTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.summaryTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.summaryTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.summaryTable.Size = new System.Drawing.Size(996, 198);
            this.summaryTable.TabIndex = 3;
            // 
            // bottomTable
            // 
            this.bottomTable.ColumnCount = 2;
            this.bottomTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.bottomTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 50F));
            this.bottomTable.Controls.Add(this.studentsCard, 0, 0);
            this.bottomTable.Controls.Add(this.sectionsCard, 1, 0);
            this.bottomTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bottomTable.Location = new System.Drawing.Point(0, 456);
            this.bottomTable.Margin = new System.Windows.Forms.Padding(0);
            this.bottomTable.Name = "bottomTable";
            this.bottomTable.RowCount = 1;
            this.bottomTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.bottomTable.Size = new System.Drawing.Size(1040, 284);
            this.bottomTable.TabIndex = 3;
            // 
            // studentsCard
            // 
            this.studentsCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(239)))));
            this.studentsCard.Controls.Add(this.studentsTable);
            this.studentsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.studentsCard.Location = new System.Drawing.Point(0, 0);
            this.studentsCard.Margin = new System.Windows.Forms.Padding(0, 0, 10, 0);
            this.studentsCard.Name = "studentsCard";
            this.studentsCard.Padding = new System.Windows.Forms.Padding(18);
            this.studentsCard.Radius = 12;
            this.studentsCard.Size = new System.Drawing.Size(510, 284);
            this.studentsCard.TabIndex = 0;
            // 
            // studentsTable
            // 
            this.studentsTable.ColumnCount = 1;
            this.studentsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.studentsTable.Controls.Add(this.studentsTitle, 0, 0);
            this.studentsTable.Controls.Add(this.studentsSubtitle, 0, 1);
            this.studentsTable.Controls.Add(this.studentsGrid, 0, 2);
            this.studentsTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.studentsTable.Location = new System.Drawing.Point(18, 18);
            this.studentsTable.Name = "studentsTable";
            this.studentsTable.RowCount = 3;
            this.studentsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.studentsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.studentsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.studentsTable.Size = new System.Drawing.Size(474, 248);
            this.studentsTable.TabIndex = 0;
            // 
            // studentsTitle
            // 
            this.studentsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.studentsTitle.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.studentsTitle.Location = new System.Drawing.Point(0, 0);
            this.studentsTitle.Margin = new System.Windows.Forms.Padding(0);
            this.studentsTitle.Name = "studentsTitle";
            this.studentsTitle.Size = new System.Drawing.Size(474, 24);
            this.studentsTitle.TabIndex = 0;
            this.studentsTitle.Text = "Students without an enrollment";
            // 
            // studentsSubtitle
            // 
            this.studentsSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.studentsSubtitle.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.studentsSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(128)))), ((int)(((byte)(150)))));
            this.studentsSubtitle.Location = new System.Drawing.Point(0, 24);
            this.studentsSubtitle.Margin = new System.Windows.Forms.Padding(0);
            this.studentsSubtitle.Name = "studentsSubtitle";
            this.studentsSubtitle.Size = new System.Drawing.Size(474, 24);
            this.studentsSubtitle.TabIndex = 1;
            this.studentsSubtitle.Text = "Active records with no enrolled subjects this term.";
            // 
            // studentsGrid
            // 
            this.studentsGrid.AllowUserToAddRows = false;
            this.studentsGrid.AllowUserToDeleteRows = false;
            this.studentsGrid.AllowUserToResizeRows = false;
            this.studentsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.studentsGrid.BackgroundColor = System.Drawing.Color.White;
            this.studentsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.studentsGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.studentsGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.studentsGrid.ColumnHeadersHeight = 40;
            this.studentsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.studentsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.studentColumn,
            this.programColumn});
            this.studentsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.studentsGrid.EnableHeadersVisualStyles = false;
            this.studentsGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(239)))));
            this.studentsGrid.Location = new System.Drawing.Point(0, 48);
            this.studentsGrid.Margin = new System.Windows.Forms.Padding(0);
            this.studentsGrid.MultiSelect = false;
            this.studentsGrid.Name = "studentsGrid";
            this.studentsGrid.ReadOnly = true;
            this.studentsGrid.RowHeadersVisible = false;
            this.studentsGrid.RowTemplate.Height = 40;
            this.studentsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.studentsGrid.Size = new System.Drawing.Size(474, 200);
            this.studentsGrid.TabIndex = 2;
            // 
            // studentColumn
            // 
            this.studentColumn.FillWeight = 62F;
            this.studentColumn.HeaderText = "Student";
            this.studentColumn.Name = "studentColumn";
            this.studentColumn.ReadOnly = true;
            // 
            // programColumn
            // 
            this.programColumn.FillWeight = 38F;
            this.programColumn.HeaderText = "Program / year";
            this.programColumn.Name = "programColumn";
            this.programColumn.ReadOnly = true;
            // 
            // sectionsCard
            // 
            this.sectionsCard.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(239)))));
            this.sectionsCard.Controls.Add(this.sectionsTable);
            this.sectionsCard.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sectionsCard.Location = new System.Drawing.Point(530, 0);
            this.sectionsCard.Margin = new System.Windows.Forms.Padding(10, 0, 0, 0);
            this.sectionsCard.Name = "sectionsCard";
            this.sectionsCard.Padding = new System.Windows.Forms.Padding(18);
            this.sectionsCard.Radius = 12;
            this.sectionsCard.Size = new System.Drawing.Size(510, 284);
            this.sectionsCard.TabIndex = 1;
            // 
            // sectionsTable
            // 
            this.sectionsTable.ColumnCount = 1;
            this.sectionsTable.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.sectionsTable.Controls.Add(this.sectionsTitle, 0, 0);
            this.sectionsTable.Controls.Add(this.sectionsSubtitle, 0, 1);
            this.sectionsTable.Controls.Add(this.sectionsGrid, 0, 2);
            this.sectionsTable.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sectionsTable.Location = new System.Drawing.Point(18, 18);
            this.sectionsTable.Name = "sectionsTable";
            this.sectionsTable.RowCount = 3;
            this.sectionsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.sectionsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Absolute, 24F));
            this.sectionsTable.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.sectionsTable.Size = new System.Drawing.Size(474, 248);
            this.sectionsTable.TabIndex = 0;
            // 
            // sectionsTitle
            // 
            this.sectionsTitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sectionsTitle.Font = new System.Drawing.Font("Century Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sectionsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.sectionsTitle.Location = new System.Drawing.Point(0, 0);
            this.sectionsTitle.Margin = new System.Windows.Forms.Padding(0);
            this.sectionsTitle.Name = "sectionsTitle";
            this.sectionsTitle.Size = new System.Drawing.Size(474, 24);
            this.sectionsTitle.TabIndex = 0;
            this.sectionsTitle.Text = "Sections without an instructor";
            // 
            // sectionsSubtitle
            // 
            this.sectionsSubtitle.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sectionsSubtitle.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.sectionsSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(128)))), ((int)(((byte)(150)))));
            this.sectionsSubtitle.Location = new System.Drawing.Point(0, 24);
            this.sectionsSubtitle.Margin = new System.Windows.Forms.Padding(0);
            this.sectionsSubtitle.Name = "sectionsSubtitle";
            this.sectionsSubtitle.Size = new System.Drawing.Size(474, 24);
            this.sectionsSubtitle.TabIndex = 1;
            this.sectionsSubtitle.Text = "Sections that still need a faculty assignment.";
            // 
            // sectionsGrid
            // 
            this.sectionsGrid.AllowUserToAddRows = false;
            this.sectionsGrid.AllowUserToDeleteRows = false;
            this.sectionsGrid.AllowUserToResizeRows = false;
            this.sectionsGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.sectionsGrid.BackgroundColor = System.Drawing.Color.White;
            this.sectionsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.sectionsGrid.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.sectionsGrid.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            this.sectionsGrid.ColumnHeadersHeight = 40;
            this.sectionsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            this.sectionsGrid.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.sectionColumn,
            this.scheduleColumn});
            this.sectionsGrid.Dock = System.Windows.Forms.DockStyle.Fill;
            this.sectionsGrid.EnableHeadersVisualStyles = false;
            this.sectionsGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(239)))));
            this.sectionsGrid.Location = new System.Drawing.Point(0, 48);
            this.sectionsGrid.Margin = new System.Windows.Forms.Padding(0);
            this.sectionsGrid.MultiSelect = false;
            this.sectionsGrid.Name = "sectionsGrid";
            this.sectionsGrid.ReadOnly = true;
            this.sectionsGrid.RowHeadersVisible = false;
            this.sectionsGrid.RowTemplate.Height = 40;
            this.sectionsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.sectionsGrid.Size = new System.Drawing.Size(474, 200);
            this.sectionsGrid.TabIndex = 2;
            // 
            // sectionColumn
            // 
            this.sectionColumn.FillWeight = 42F;
            this.sectionColumn.HeaderText = "Section";
            this.sectionColumn.Name = "sectionColumn";
            this.sectionColumn.ReadOnly = true;
            // 
            // scheduleColumn
            // 
            this.scheduleColumn.FillWeight = 58F;
            this.scheduleColumn.HeaderText = "Schedule";
            this.scheduleColumn.Name = "scheduleColumn";
            this.scheduleColumn.ReadOnly = true;
            // 
            // DashboardPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.Controls.Add(this.root);
            this.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "DashboardPage";
            this.Size = new System.Drawing.Size(1040, 740);
            this.root.ResumeLayout(false);
            this.headerPanel.ResumeLayout(false);
            this.headerPanel.PerformLayout();
            this.bannerCard.ResumeLayout(false);
            this.summaryCard.ResumeLayout(false);
            this.summaryCard.PerformLayout();
            this.bottomTable.ResumeLayout(false);
            this.studentsCard.ResumeLayout(false);
            this.studentsTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.studentsGrid)).EndInit();
            this.sectionsCard.ResumeLayout(false);
            this.sectionsTable.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.sectionsGrid)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.TableLayoutPanel root;
        private System.Windows.Forms.Panel headerPanel;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Label previewTag;
        private StudentInformation.UI.Theme.RoundedButton refreshButton;
        private System.Windows.Forms.Label refreshStatus;
        private StudentInformation.UI.Theme.CardPanel bannerCard;
        private System.Windows.Forms.Label bannerLabel;
        private StudentInformation.UI.Theme.CardPanel summaryCard;
        private System.Windows.Forms.Label summaryTitle;
        private System.Windows.Forms.Label summarySubtitle;
        private System.Windows.Forms.Label sampleTag;
        private System.Windows.Forms.TableLayoutPanel summaryTable;
        private System.Windows.Forms.TableLayoutPanel bottomTable;
        private StudentInformation.UI.Theme.CardPanel studentsCard;
        private System.Windows.Forms.TableLayoutPanel studentsTable;
        private System.Windows.Forms.Label studentsTitle;
        private System.Windows.Forms.Label studentsSubtitle;
        private System.Windows.Forms.DataGridView studentsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn studentColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn programColumn;
        private StudentInformation.UI.Theme.CardPanel sectionsCard;
        private System.Windows.Forms.TableLayoutPanel sectionsTable;
        private System.Windows.Forms.Label sectionsTitle;
        private System.Windows.Forms.Label sectionsSubtitle;
        private System.Windows.Forms.DataGridView sectionsGrid;
        private System.Windows.Forms.DataGridViewTextBoxColumn sectionColumn;
        private System.Windows.Forms.DataGridViewTextBoxColumn scheduleColumn;
    }
}
