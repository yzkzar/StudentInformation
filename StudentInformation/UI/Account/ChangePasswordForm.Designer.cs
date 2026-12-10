namespace StudentInformation.UI.Account
{
    partial class ChangePasswordForm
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
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.alertPanel = new StudentInformation.UI.Theme.CardPanel();
            this.alertLabel = new System.Windows.Forms.Label();
            this.currentLabel = new System.Windows.Forms.Label();
            this.currentField = new StudentInformation.UI.Theme.FlatTextBox();
            this.newLabel = new System.Windows.Forms.Label();
            this.newField = new StudentInformation.UI.Theme.FlatTextBox();
            this.confirmLabel = new System.Windows.Forms.Label();
            this.confirmField = new StudentInformation.UI.Theme.FlatTextBox();
            this.updateButton = new StudentInformation.UI.Theme.RoundedButton();
            this.cancelButton = new StudentInformation.UI.Theme.RoundedButton();
            this.noteLabel = new System.Windows.Forms.Label();
            this.card.SuspendLayout();
            this.alertPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // card
            // 
            this.card.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(229)))), ((int)(((byte)(239)))));
            this.card.Controls.Add(this.titleLabel);
            this.card.Controls.Add(this.subtitleLabel);
            this.card.Controls.Add(this.alertPanel);
            this.card.Controls.Add(this.currentLabel);
            this.card.Controls.Add(this.currentField);
            this.card.Controls.Add(this.newLabel);
            this.card.Controls.Add(this.newField);
            this.card.Controls.Add(this.confirmLabel);
            this.card.Controls.Add(this.confirmField);
            this.card.Controls.Add(this.updateButton);
            this.card.Controls.Add(this.cancelButton);
            this.card.Controls.Add(this.noteLabel);
            this.card.Location = new System.Drawing.Point(30, 28);
            this.card.Name = "card";
            this.card.Padding = new System.Windows.Forms.Padding(0);
            this.card.Radius = 14;
            this.card.Size = new System.Drawing.Size(460, 500);
            this.card.TabIndex = 0;
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Century Gothic", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(54)))), ((int)(((byte)(93)))));
            this.titleLabel.Location = new System.Drawing.Point(32, 26);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(182, 24);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Change password";
            // 
            // subtitleLabel
            // 
            this.subtitleLabel.Font = new System.Drawing.Font("Century Gothic", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(128)))), ((int)(((byte)(150)))));
            this.subtitleLabel.Location = new System.Drawing.Point(32, 58);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(396, 36);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Enter your current password, then choose a new one with at least 8 characters.";
            // 
            // alertPanel
            // 
            this.alertPanel.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(201)))), ((int)(((byte)(199)))));
            this.alertPanel.Controls.Add(this.alertLabel);
            this.alertPanel.Location = new System.Drawing.Point(32, 104);
            this.alertPanel.Name = "alertPanel";
            this.alertPanel.Padding = new System.Windows.Forms.Padding(0);
            this.alertPanel.Radius = 8;
            this.alertPanel.Size = new System.Drawing.Size(396, 52);
            this.alertPanel.SurfaceColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(237)))), ((int)(((byte)(236)))));
            this.alertPanel.TabIndex = 2;
            this.alertPanel.Visible = false;
            // 
            // alertLabel
            // 
            this.alertLabel.Font = new System.Drawing.Font("Century Gothic", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.alertLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(179)))), ((int)(((byte)(63)))), ((int)(((byte)(59)))));
            this.alertLabel.Location = new System.Drawing.Point(12, 4);
            this.alertLabel.Name = "alertLabel";
            this.alertLabel.Size = new System.Drawing.Size(372, 44);
            this.alertLabel.TabIndex = 0;
            this.alertLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // currentLabel
            // 
            this.currentLabel.AutoSize = true;
            this.currentLabel.Font = new System.Drawing.Font("Century Gothic", 8.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.currentLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(52)))), ((int)(((byte)(71)))));
            this.currentLabel.Location = new System.Drawing.Point(32, 170);
            this.currentLabel.Name = "currentLabel";
            this.currentLabel.Size = new System.Drawing.Size(114, 16);
            this.currentLabel.TabIndex = 3;
            this.currentLabel.Text = "Current password";
            // 
            // currentField
            // 
            this.currentField.BackColor = System.Drawing.Color.White;
            this.currentField.Location = new System.Drawing.Point(32, 192);
            this.currentField.MaxLength = 255;
            this.currentField.Name = "currentField";
            this.currentField.PlaceholderText = "Enter your current password";
            this.currentField.Size = new System.Drawing.Size(396, 42);
            this.currentField.TabIndex = 4;
            this.currentField.UseSystemPasswordChar = true;
            this.currentField.InputTextChanged += new System.EventHandler(this.Field_InputTextChanged);
            // 
            // newLabel
            // 
            this.newLabel.AutoSize = true;
            this.newLabel.Font = new System.Drawing.Font("Century Gothic", 8.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.newLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(52)))), ((int)(((byte)(71)))));
            this.newLabel.Location = new System.Drawing.Point(32, 246);
            this.newLabel.Name = "newLabel";
            this.newLabel.Size = new System.Drawing.Size(94, 16);
            this.newLabel.TabIndex = 5;
            this.newLabel.Text = "New password";
            // 
            // newField
            // 
            this.newField.BackColor = System.Drawing.Color.White;
            this.newField.Location = new System.Drawing.Point(32, 268);
            this.newField.MaxLength = 255;
            this.newField.Name = "newField";
            this.newField.PlaceholderText = "At least 8 characters";
            this.newField.Size = new System.Drawing.Size(396, 42);
            this.newField.TabIndex = 6;
            this.newField.UseSystemPasswordChar = true;
            this.newField.InputTextChanged += new System.EventHandler(this.Field_InputTextChanged);
            // 
            // confirmLabel
            // 
            this.confirmLabel.AutoSize = true;
            this.confirmLabel.Font = new System.Drawing.Font("Century Gothic", 8.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.confirmLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(36)))), ((int)(((byte)(52)))), ((int)(((byte)(71)))));
            this.confirmLabel.Location = new System.Drawing.Point(32, 322);
            this.confirmLabel.Name = "confirmLabel";
            this.confirmLabel.Size = new System.Drawing.Size(139, 16);
            this.confirmLabel.TabIndex = 7;
            this.confirmLabel.Text = "Confirm new password";
            // 
            // confirmField
            // 
            this.confirmField.BackColor = System.Drawing.Color.White;
            this.confirmField.Location = new System.Drawing.Point(32, 344);
            this.confirmField.MaxLength = 255;
            this.confirmField.Name = "confirmField";
            this.confirmField.PlaceholderText = "Repeat the new password";
            this.confirmField.Size = new System.Drawing.Size(396, 42);
            this.confirmField.TabIndex = 8;
            this.confirmField.UseSystemPasswordChar = true;
            this.confirmField.InputTextChanged += new System.EventHandler(this.Field_InputTextChanged);
            // 
            // updateButton
            // 
            this.updateButton.BackColor = System.Drawing.Color.Transparent;
            this.updateButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.updateButton.Font = new System.Drawing.Font("Century Gothic", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.updateButton.Location = new System.Drawing.Point(32, 404);
            this.updateButton.Name = "updateButton";
            this.updateButton.Radius = 8;
            this.updateButton.Size = new System.Drawing.Size(190, 42);
            this.updateButton.TabIndex = 9;
            this.updateButton.Text = "Update password";
            this.updateButton.Variant = StudentInformation.UI.Theme.ButtonVariant.Primary;
            this.updateButton.Click += new System.EventHandler(this.updateButton_Click);
            // 
            // cancelButton
            // 
            this.cancelButton.BackColor = System.Drawing.Color.Transparent;
            this.cancelButton.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cancelButton.DialogResult = System.Windows.Forms.DialogResult.Cancel;
            this.cancelButton.Font = new System.Drawing.Font("Century Gothic", 9.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancelButton.Location = new System.Drawing.Point(238, 404);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Radius = 8;
            this.cancelButton.Size = new System.Drawing.Size(190, 42);
            this.cancelButton.TabIndex = 10;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.Variant = StudentInformation.UI.Theme.ButtonVariant.Secondary;
            // 
            // noteLabel
            // 
            this.noteLabel.Font = new System.Drawing.Font("Century Gothic", 7.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.noteLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(113)))), ((int)(((byte)(128)))), ((int)(((byte)(150)))));
            this.noteLabel.Location = new System.Drawing.Point(32, 458);
            this.noteLabel.Name = "noteLabel";
            this.noteLabel.Size = new System.Drawing.Size(396, 24);
            this.noteLabel.TabIndex = 11;
            this.noteLabel.Text = "Use the new password the next time you sign in.";
            // 
            // ChangePasswordForm
            // 
            this.AcceptButton = this.updateButton;
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(248)))), ((int)(((byte)(252)))));
            this.CancelButton = this.cancelButton;
            this.ClientSize = new System.Drawing.Size(520, 556);
            this.Controls.Add(this.card);
            this.Font = new System.Drawing.Font("Century Gothic", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "ChangePasswordForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Change password";
            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.alertPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private StudentInformation.UI.Theme.CardPanel card;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private StudentInformation.UI.Theme.CardPanel alertPanel;
        private System.Windows.Forms.Label alertLabel;
        private System.Windows.Forms.Label currentLabel;
        private StudentInformation.UI.Theme.FlatTextBox currentField;
        private System.Windows.Forms.Label newLabel;
        private StudentInformation.UI.Theme.FlatTextBox newField;
        private System.Windows.Forms.Label confirmLabel;
        private StudentInformation.UI.Theme.FlatTextBox confirmField;
        private StudentInformation.UI.Theme.RoundedButton updateButton;
        private StudentInformation.UI.Theme.RoundedButton cancelButton;
        private System.Windows.Forms.Label noteLabel;
    }
}
