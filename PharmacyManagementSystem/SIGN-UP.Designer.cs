namespace PharmacyManagementSystem
{
    partial class SIGN_UP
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
            this.titleLabel = new System.Windows.Forms.Label();
            this.userTypeLabel = new System.Windows.Forms.Label();
            this.backButton = new System.Windows.Forms.Button();
            this.registerButton = new System.Windows.Forms.Button();
            this.confirmPasswordTextBox = new System.Windows.Forms.TextBox();
            this.securityLabel = new System.Windows.Forms.Label();
            this.confirmPasswordLabel = new System.Windows.Forms.Label();
            this.passwordTextBox = new System.Windows.Forms.TextBox();
            this.fullNameTextBox = new System.Windows.Forms.TextBox();
            this.fullNameLabel = new System.Windows.Forms.Label();
            this.userTypeComboBox = new System.Windows.Forms.ComboBox();
            this.passwordLabel = new System.Windows.Forms.Label();
            this.emailTextBox = new System.Windows.Forms.TextBox();
            this.accountPanel = new System.Windows.Forms.Panel();
            this.emailLabel = new System.Windows.Forms.Label();
            this.accountDetailsLabel = new System.Windows.Forms.Label();
            this.securityPanel = new System.Windows.Forms.Panel();
            this.mainPanel = new System.Windows.Forms.Panel();
            this.accountPanel.SuspendLayout();
            this.securityPanel.SuspendLayout();
            this.mainPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 15F);
            this.titleLabel.ForeColor = System.Drawing.Color.SeaGreen;
            this.titleLabel.Location = new System.Drawing.Point(111, 18);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(205, 28);
            this.titleLabel.TabIndex = 2;
            this.titleLabel.Text = "New User Registration";
            // 
            // userTypeLabel
            // 
            this.userTypeLabel.AutoSize = true;
            this.userTypeLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.userTypeLabel.Location = new System.Drawing.Point(10, 46);
            this.userTypeLabel.Name = "userTypeLabel";
            this.userTypeLabel.Size = new System.Drawing.Size(72, 19);
            this.userTypeLabel.TabIndex = 5;
            this.userTypeLabel.Text = "User Type:";
            // 
            // backButton
            // 
            this.backButton.BackColor = System.Drawing.Color.WhiteSmoke;
            this.backButton.Location = new System.Drawing.Point(181, 143);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(168, 37);
            this.backButton.TabIndex = 16;
            this.backButton.Text = "Back";
            this.backButton.UseVisualStyleBackColor = false;
            // 
            // registerButton
            // 
            this.registerButton.BackColor = System.Drawing.Color.SeaGreen;
            this.registerButton.ForeColor = System.Drawing.Color.White;
            this.registerButton.Location = new System.Drawing.Point(8, 143);
            this.registerButton.Name = "registerButton";
            this.registerButton.Size = new System.Drawing.Size(168, 37);
            this.registerButton.TabIndex = 15;
            this.registerButton.Text = "Register Account";
            this.registerButton.UseVisualStyleBackColor = false;
            // 
            // confirmPasswordTextBox
            // 
            this.confirmPasswordTextBox.Location = new System.Drawing.Point(10, 110);
            this.confirmPasswordTextBox.Multiline = true;
            this.confirmPasswordTextBox.Name = "confirmPasswordTextBox";
            this.confirmPasswordTextBox.Size = new System.Drawing.Size(235, 28);
            this.confirmPasswordTextBox.TabIndex = 14;
            // 
            // securityLabel
            // 
            this.securityLabel.AutoSize = true;
            this.securityLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.securityLabel.ForeColor = System.Drawing.Color.SeaGreen;
            this.securityLabel.Location = new System.Drawing.Point(10, 10);
            this.securityLabel.Name = "securityLabel";
            this.securityLabel.Size = new System.Drawing.Size(66, 21);
            this.securityLabel.TabIndex = 11;
            this.securityLabel.Text = "Security";
            // 
            // confirmPasswordLabel
            // 
            this.confirmPasswordLabel.AutoSize = true;
            this.confirmPasswordLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.confirmPasswordLabel.Location = new System.Drawing.Point(10, 91);
            this.confirmPasswordLabel.Name = "confirmPasswordLabel";
            this.confirmPasswordLabel.Size = new System.Drawing.Size(123, 19);
            this.confirmPasswordLabel.TabIndex = 13;
            this.confirmPasswordLabel.Text = "Confirm Password:";
            // 
            // passwordTextBox
            // 
            this.passwordTextBox.Location = new System.Drawing.Point(10, 49);
            this.passwordTextBox.Multiline = true;
            this.passwordTextBox.Name = "passwordTextBox";
            this.passwordTextBox.Size = new System.Drawing.Size(235, 28);
            this.passwordTextBox.TabIndex = 12;
            // 
            // fullNameTextBox
            // 
            this.fullNameTextBox.Location = new System.Drawing.Point(10, 118);
            this.fullNameTextBox.Multiline = true;
            this.fullNameTextBox.Name = "fullNameTextBox";
            this.fullNameTextBox.Size = new System.Drawing.Size(235, 28);
            this.fullNameTextBox.TabIndex = 8;
            // 
            // fullNameLabel
            // 
            this.fullNameLabel.AutoSize = true;
            this.fullNameLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.fullNameLabel.Location = new System.Drawing.Point(10, 99);
            this.fullNameLabel.Name = "fullNameLabel";
            this.fullNameLabel.Size = new System.Drawing.Size(73, 19);
            this.fullNameLabel.TabIndex = 7;
            this.fullNameLabel.Text = "Full Name:";
            // 
            // userTypeComboBox
            // 
            this.userTypeComboBox.FormattingEnabled = true;
            this.userTypeComboBox.Items.AddRange(new object[] {
            "ADMIN",
            "STAFF"});
            this.userTypeComboBox.Location = new System.Drawing.Point(10, 65);
            this.userTypeComboBox.Name = "userTypeComboBox";
            this.userTypeComboBox.Size = new System.Drawing.Size(155, 21);
            this.userTypeComboBox.TabIndex = 6;
            // 
            // passwordLabel
            // 
            this.passwordLabel.AutoSize = true;
            this.passwordLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.passwordLabel.Location = new System.Drawing.Point(10, 30);
            this.passwordLabel.Name = "passwordLabel";
            this.passwordLabel.Size = new System.Drawing.Size(70, 19);
            this.passwordLabel.TabIndex = 11;
            this.passwordLabel.Text = "Password:";
            // 
            // emailTextBox
            // 
            this.emailTextBox.Location = new System.Drawing.Point(10, 179);
            this.emailTextBox.Multiline = true;
            this.emailTextBox.Name = "emailTextBox";
            this.emailTextBox.Size = new System.Drawing.Size(235, 28);
            this.emailTextBox.TabIndex = 10;
            // 
            // accountPanel
            // 
            this.accountPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.accountPanel.Controls.Add(this.emailTextBox);
            this.accountPanel.Controls.Add(this.emailLabel);
            this.accountPanel.Controls.Add(this.fullNameTextBox);
            this.accountPanel.Controls.Add(this.fullNameLabel);
            this.accountPanel.Controls.Add(this.userTypeComboBox);
            this.accountPanel.Controls.Add(this.userTypeLabel);
            this.accountPanel.Controls.Add(this.accountDetailsLabel);
            this.accountPanel.Location = new System.Drawing.Point(20, 57);
            this.accountPanel.Name = "accountPanel";
            this.accountPanel.Size = new System.Drawing.Size(359, 223);
            this.accountPanel.TabIndex = 3;
            this.accountPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.accountPanel_Paint);
            // 
            // emailLabel
            // 
            this.emailLabel.AutoSize = true;
            this.emailLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.emailLabel.Location = new System.Drawing.Point(10, 159);
            this.emailLabel.Name = "emailLabel";
            this.emailLabel.Size = new System.Drawing.Size(44, 19);
            this.emailLabel.TabIndex = 9;
            this.emailLabel.Text = "Email:";
            // 
            // accountDetailsLabel
            // 
            this.accountDetailsLabel.AutoSize = true;
            this.accountDetailsLabel.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.accountDetailsLabel.ForeColor = System.Drawing.Color.SeaGreen;
            this.accountDetailsLabel.Location = new System.Drawing.Point(10, 15);
            this.accountDetailsLabel.Name = "accountDetailsLabel";
            this.accountDetailsLabel.Size = new System.Drawing.Size(117, 21);
            this.accountDetailsLabel.TabIndex = 4;
            this.accountDetailsLabel.Text = "Account Details";
            // 
            // securityPanel
            // 
            this.securityPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.securityPanel.Controls.Add(this.backButton);
            this.securityPanel.Controls.Add(this.registerButton);
            this.securityPanel.Controls.Add(this.confirmPasswordTextBox);
            this.securityPanel.Controls.Add(this.securityLabel);
            this.securityPanel.Controls.Add(this.confirmPasswordLabel);
            this.securityPanel.Controls.Add(this.passwordTextBox);
            this.securityPanel.Controls.Add(this.passwordLabel);
            this.securityPanel.Location = new System.Drawing.Point(20, 295);
            this.securityPanel.Name = "securityPanel";
            this.securityPanel.Size = new System.Drawing.Size(359, 194);
            this.securityPanel.TabIndex = 4;
            // 
            // mainPanel
            // 
            this.mainPanel.BackColor = System.Drawing.Color.White;
            this.mainPanel.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.mainPanel.Controls.Add(this.securityPanel);
            this.mainPanel.Controls.Add(this.accountPanel);
            this.mainPanel.Controls.Add(this.titleLabel);
            this.mainPanel.Location = new System.Drawing.Point(250, 11);
            this.mainPanel.Name = "mainPanel";
            this.mainPanel.Size = new System.Drawing.Size(400, 509);
            this.mainPanel.TabIndex = 1;
            // 
            // SIGN_UP
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(900, 530);
            this.Controls.Add(this.mainPanel);
            this.Name = "SIGN_UP";
            this.Text = "SIGN_UP";
            this.accountPanel.ResumeLayout(false);
            this.accountPanel.PerformLayout();
            this.securityPanel.ResumeLayout(false);
            this.securityPanel.PerformLayout();
            this.mainPanel.ResumeLayout(false);
            this.mainPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label userTypeLabel;
        private System.Windows.Forms.Button backButton;
        private System.Windows.Forms.Button registerButton;
        private System.Windows.Forms.TextBox confirmPasswordTextBox;
        private System.Windows.Forms.Label securityLabel;
        private System.Windows.Forms.Label confirmPasswordLabel;
        private System.Windows.Forms.TextBox passwordTextBox;
        private System.Windows.Forms.TextBox fullNameTextBox;
        private System.Windows.Forms.Label fullNameLabel;
        private System.Windows.Forms.ComboBox userTypeComboBox;
        private System.Windows.Forms.Label passwordLabel;
        private System.Windows.Forms.TextBox emailTextBox;
        private System.Windows.Forms.Panel accountPanel;
        private System.Windows.Forms.Label emailLabel;
        private System.Windows.Forms.Label accountDetailsLabel;
        private System.Windows.Forms.Panel securityPanel;
        private System.Windows.Forms.Panel mainPanel;
    }
}