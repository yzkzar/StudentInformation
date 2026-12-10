namespace StudentInformation.UI.Auth
{
    partial class LoginForm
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
            this.card = new StudentInformation.UI.Theme.CardPanel();
            this.brandMark = new StudentInformation.UI.Theme.BrandMark();
            this.brandName = new System.Windows.Forms.Label();
            this.brandSystem = new System.Windows.Forms.Label();
            this.headingLabel = new System.Windows.Forms.Label();
            this.leadLabel = new System.Windows.Forms.Label();
            this.alertPanel = new StudentInformation.UI.Theme.CardPanel();
            this.alertLabel = new System.Windows.Forms.Label();
            this.emailLabel = new System.Windows.Forms.Label();
            this.emailField = new StudentInformation.UI.Theme.FlatTextBox();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.passwordField = new StudentInformation.UI.Theme.FlatTextBox();
            this.showPasswordCheckBox = new System.Windows.Forms.CheckBox();
            this.loginButton = new StudentInformation.UI.Theme.RoundedButton();
            this.noticeLabel = new System.Windows.Forms.Label();
            this.footerLabel = new System.Windows.Forms.Label();
            this.card.SuspendLayout();
            this.alertPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // card
            // 
            this.card.BackColor = System.Drawing.Color.White;
            this.card.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(239)))));
            this.card.Controls.Add(this.brandMark);
            this.card.Controls.Add(this.brandName);
            this.card.Controls.Add(this.brandSystem);
            this.card.Controls.Add(this.headingLabel);
            this.card.Controls.Add(this.leadLabel);
            this.card.Controls.Add(this.alertPanel);
            this.card.Controls.Add(this.emailLabel);
            this.card.Controls.Add(this.emailField);
            this.card.Controls.Add(this.passwordLabel);
            this.card.Controls.Add(this.passwordField);
            this.card.Controls.Add(this.showPasswordCheckBox);
            this.card.Controls.Add(this.loginButton);
            this.card.Controls.Add(this.noticeLabel);
            this.card.Location = new System.Drawing.Point(362, 75);
            this.card.Margin = new System.Windows.Forms.Padding(4);
            this.card.Name = "card";
            this.card.Padding = new System.Windows.Forms.Padding(20);
            this.card.Radius = 14;
            this.card.Size = new System.Drawing.Size(575, 745);
            this.card.SurfaceColor = System.Drawing.Color.White;
            this.card.TabIndex = 0;
            // 
            // brandMark
            // 
            this.brandMark.AccessibleName = "Northbridge College";
            this.brandMark.AccessibleRole = System.Windows.Forms.AccessibleRole.Graphic;
            this.brandMark.BackColor = System.Drawing.Color.Transparent;
            this.brandMark.Location = new System.Drawing.Point(50, 42);
            this.brandMark.Margin = new System.Windows.Forms.Padding(4);
            this.brandMark.MarkColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.brandMark.Name = "brandMark";
            this.brandMark.Size = new System.Drawing.Size(55, 55);
            this.brandMark.TabIndex = 0;
            // 
            // brandName
            // 
            this.brandName.AutoSize = true;
            this.brandName.Font = new System.Drawing.Font("Century Gothic", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.brandName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.brandName.Location = new System.Drawing.Point(120, 48);
            this.brandName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.brandName.Name = "brandName";
            this.brandName.Size = new System.Drawing.Size(190, 22);
            this.brandName.TabIndex = 1;
            this.brandName.Text = "Northbridge College";
            this.brandName.Click += new System.EventHandler(this.brandName_Click);
            // 
            // brandSystem
            // 
            this.brandSystem.AutoSize = true;
            this.brandSystem.Font = new System.Drawing.Font("Century Gothic", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.brandSystem.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(128)))), ((int)(((byte)(150)))));
            this.brandSystem.Location = new System.Drawing.Point(120, 75);
            this.brandSystem.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.brandSystem.Name = "brandSystem";
            this.brandSystem.Size = new System.Drawing.Size(196, 19);
            this.brandSystem.TabIndex = 2;
            this.brandSystem.Text = "Student Information System";
            // 
            // headingLabel
            // 
            this.headingLabel.AutoSize = true;
            this.headingLabel.Font = new System.Drawing.Font("Century Gothic", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headingLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.headingLabel.Location = new System.Drawing.Point(48, 135);
            this.headingLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.headingLabel.Name = "headingLabel";
            this.headingLabel.Size = new System.Drawing.Size(272, 40);
            this.headingLabel.TabIndex = 3;
            this.headingLabel.Text = "Welcome back";
            this.headingLabel.Click += new System.EventHandler(this.headingLabel_Click);
            // 
            // leadLabel
            // 
            this.leadLabel.Font = new System.Drawing.Font("Century Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.leadLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(128)))), ((int)(((byte)(150)))));
            this.leadLabel.Location = new System.Drawing.Point(50, 190);
            this.leadLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.leadLabel.Name = "leadLabel";
            this.leadLabel.Size = new System.Drawing.Size(475, 50);
            this.leadLabel.TabIndex = 4;
            this.leadLabel.Text = "Sign in with the account issued by the Office of the Registrar.";
            // 
            // alertPanel
            // 
            this.alertPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(237)))), ((int)(((byte)(236)))));
            this.alertPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(201)))), ((int)(((byte)(199)))));
            this.alertPanel.Controls.Add(this.alertLabel);
            this.alertPanel.Location = new System.Drawing.Point(50, 255);
            this.alertPanel.Margin = new System.Windows.Forms.Padding(4);
            this.alertPanel.Name = "alertPanel";
            this.alertPanel.Padding = new System.Windows.Forms.Padding(20);
            this.alertPanel.Radius = 8;
            this.alertPanel.Size = new System.Drawing.Size(475, 65);
            this.alertPanel.SurfaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(237)))), ((int)(((byte)(236)))));
            this.alertPanel.TabIndex = 5;
            this.alertPanel.Visible = false;
            // 
            // alertLabel
            // 
            this.alertLabel.Font = new System.Drawing.Font("Century Gothic", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.alertLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(63)))), ((int)(((byte)(59)))));
            this.alertLabel.Location = new System.Drawing.Point(15, 5);
            this.alertLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.alertLabel.Name = "alertLabel";
            this.alertLabel.Size = new System.Drawing.Size(445, 55);
            this.alertLabel.TabIndex = 0;
            this.alertLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // emailLabel
            // 
            this.emailLabel.AutoSize = true;
            this.emailLabel.Font = new System.Drawing.Font("Century Gothic", 8.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emailLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(52)))), ((int)(((byte)(71)))));
            this.emailLabel.Location = new System.Drawing.Point(50, 335);
            this.emailLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Size = new System.Drawing.Size(144, 18);
            this.emailLabel.TabIndex = 6;
            this.emailLabel.Text = "Email or username";
            // 
            // emailField
            // 
            this.emailField.BackColor = System.Drawing.Color.White;
            this.emailField.IsInvalid = false;
            this.emailField.Location = new System.Drawing.Point(50, 362);
            this.emailField.Margin = new System.Windows.Forms.Padding(4);
            this.emailField.MaxLength = 255;
            this.emailField.Name = "emailField";
            this.emailField.Padding = new System.Windows.Forms.Padding(15, 0, 15, 0);
            this.emailField.PlaceholderText = "Enter your email or username";
            this.emailField.ReadOnly = false;
            this.emailField.Size = new System.Drawing.Size(475, 52);
            this.emailField.TabIndex = 7;
            this.emailField.UseSystemPasswordChar = false;
            this.emailField.InputTextChanged += new System.EventHandler(this.Field_InputTextChanged);
            // 
            // passwordLabel
            // 
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new System.Drawing.Font("Century Gothic", 8.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwordLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(52)))), ((int)(((byte)(71)))));
            this.passwordLabel.Location = new System.Drawing.Point(50, 432);
            this.passwordLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(75, 18);
            this.passwordLabel.TabIndex = 8;
            this.passwordLabel.Text = "Password";
            // 
            // passwordField
            // 
            this.passwordField.BackColor = System.Drawing.Color.White;
            this.passwordField.IsInvalid = false;
            this.passwordField.Location = new System.Drawing.Point(50, 460);
            this.passwordField.Margin = new System.Windows.Forms.Padding(4);
            this.passwordField.MaxLength = 255;
            this.passwordField.Name = "passwordField";
            this.passwordField.Padding = new System.Windows.Forms.Padding(15, 0, 15, 0);
            this.passwordField.PlaceholderText = "Enter your password";
            this.passwordField.ReadOnly = false;
            this.passwordField.Size = new System.Drawing.Size(475, 52);
            this.passwordField.TabIndex = 9;
            this.passwordField.UseSystemPasswordChar = true;
            this.passwordField.InputTextChanged += new System.EventHandler(this.Field_InputTextChanged);
            // 
            // showPasswordCheckBox
            // 
            this.showPasswordCheckBox.AutoSize = true;
            this.showPasswordCheckBox.Font = new System.Drawing.Font("Century Gothic", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.showPasswordCheckBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(128)))), ((int)(((byte)(150)))));
            this.showPasswordCheckBox.Location = new System.Drawing.Point(50, 528);
            this.showPasswordCheckBox.Margin = new System.Windows.Forms.Padding(4);
            this.showPasswordCheckBox.Name = "showPasswordCheckBox";
            this.showPasswordCheckBox.Size = new System.Drawing.Size(146, 24);
            this.showPasswordCheckBox.TabIndex = 10;
            this.showPasswordCheckBox.Text = "Show password";
            this.showPasswordCheckBox.UseVisualStyleBackColor = true;
            this.showPasswordCheckBox.CheckedChanged += new System.EventHandler(this.showPasswordCheckBox_CheckedChanged);
            // 
            // loginButton
            // 
            this.loginButton.BackColor = System.Drawing.Color.Transparent;
            this.loginButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.loginButton.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.loginButton.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loginButton.Location = new System.Drawing.Point(50, 572);
            this.loginButton.Margin = new System.Windows.Forms.Padding(4);
            this.loginButton.Name = "loginButton";
            this.loginButton.Radius = 8;
            this.loginButton.Size = new System.Drawing.Size(475, 55);
            this.loginButton.TabIndex = 11;
            this.loginButton.Text = "Sign in";
            this.loginButton.UseVisualStyleBackColor = false;
            this.loginButton.Variant = StudentInformation.UI.Theme.ButtonVariant.Primary;
            this.loginButton.Click += new System.EventHandler(this.loginButton_Click);
            // 
            // noticeLabel
            // 
            this.noticeLabel.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.noticeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(128)))), ((int)(((byte)(150)))));
            this.noticeLabel.Location = new System.Drawing.Point(50, 648);
            this.noticeLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.noticeLabel.Name = "noticeLabel";
            this.noticeLabel.Size = new System.Drawing.Size(475, 50);
            this.noticeLabel.TabIndex = 12;
            this.noticeLabel.Text = "Authorized users only. Accounts are managed by the Office of the Registrar.";
            // 
            // footerLabel
            // 
            this.footerLabel.AutoSize = true;
            this.footerLabel.Font = new System.Drawing.Font("Century Gothic", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.footerLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(128)))), ((int)(((byte)(150)))));
            this.footerLabel.Location = new System.Drawing.Point(408, 845);
            this.footerLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.footerLabel.Name = "footerLabel";
            this.footerLabel.Size = new System.Drawing.Size(348, 19);
            this.footerLabel.TabIndex = 1;
            this.footerLabel.Text = "Northbridge College · Student Information System";
            // 
            // LoginForm
            // 
            this.AcceptButton = this.loginButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(1300, 900);
            this.Controls.Add(this.card);
            this.Controls.Add(this.footerLabel);
            this.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MinimumSize = new System.Drawing.Size(1120, 863);
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Student Information System — Sign in";
            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.alertPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private StudentInformation.UI.Theme.CardPanel card;
        private StudentInformation.UI.Theme.BrandMark brandMark;
        private System.Windows.Forms.Label brandName;
        private System.Windows.Forms.Label brandSystem;
        private System.Windows.Forms.Label headingLabel;
        private System.Windows.Forms.Label leadLabel;
        private StudentInformation.UI.Theme.CardPanel alertPanel;
        private System.Windows.Forms.Label alertLabel;
        private System.Windows.Forms.Label emailLabel;
        private StudentInformation.UI.Theme.FlatTextBox emailField;
        private System.Windows.Forms.Label passwordLabel;
        private StudentInformation.UI.Theme.FlatTextBox passwordField;
        private System.Windows.Forms.CheckBox showPasswordCheckBox;
        private StudentInformation.UI.Theme.RoundedButton loginButton;
        private System.Windows.Forms.Label noticeLabel;
        private System.Windows.Forms.Label footerLabel;
    }
}
