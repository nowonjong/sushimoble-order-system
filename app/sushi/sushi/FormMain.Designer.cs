namespace sushi
{
    partial class FormMain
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormMain));
            btnLogin = new Button();
            btnSignup = new Button();
            label1 = new Label();
            btnGuest = new Button();
            SuspendLayout();
            // 
            // btnLogin
            // 
            btnLogin.BackColor = Color.FromArgb(238, 220, 200);
            btnLogin.FlatAppearance.BorderColor = Color.FromArgb(169, 39, 43);
            btnLogin.FlatStyle = FlatStyle.Flat;
            btnLogin.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnLogin.ForeColor = Color.FromArgb(41, 41, 41);
            btnLogin.Location = new Point(215, 127);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(153, 78);
            btnLogin.TabIndex = 0;
            btnLogin.TabStop = false;
            btnLogin.Text = "로그인";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnSignup
            // 
            btnSignup.BackColor = Color.FromArgb(238, 220, 200);
            btnSignup.FlatAppearance.BorderColor = Color.FromArgb(169, 39, 43);
            btnSignup.FlatStyle = FlatStyle.Flat;
            btnSignup.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnSignup.ForeColor = Color.FromArgb(41, 41, 41);
            btnSignup.Location = new Point(215, 230);
            btnSignup.Name = "btnSignup";
            btnSignup.Size = new Size(153, 78);
            btnSignup.TabIndex = 0;
            btnSignup.TabStop = false;
            btnSignup.Text = "회원가입";
            btnSignup.UseVisualStyleBackColor = false;
            btnSignup.Click += btnSignup_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("맑은 고딕", 33.75F, FontStyle.Bold, GraphicsUnit.Point);
            label1.ForeColor = Color.FromArgb(41, 41, 41);
            label1.Location = new Point(188, 31);
            label1.Name = "label1";
            label1.Size = new Size(207, 61);
            label1.TabIndex = 1;
            label1.Text = "스시모블";
            // 
            // btnGuest
            // 
            btnGuest.BackColor = Color.FromArgb(238, 220, 200);
            btnGuest.FlatAppearance.BorderColor = Color.FromArgb(169, 39, 43);
            btnGuest.FlatStyle = FlatStyle.Flat;
            btnGuest.Font = new Font("맑은 고딕", 12F, FontStyle.Bold, GraphicsUnit.Point);
            btnGuest.ForeColor = Color.FromArgb(41, 41, 41);
            btnGuest.Location = new Point(215, 330);
            btnGuest.Name = "btnGuest";
            btnGuest.Size = new Size(153, 78);
            btnGuest.TabIndex = 2;
            btnGuest.TabStop = false;
            btnGuest.Text = "비회원 로그인";
            btnGuest.UseVisualStyleBackColor = false;
            btnGuest.Click += btnGuest_Click;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackgroundImage = (Image)resources.GetObject("$this.BackgroundImage");
            BackgroundImageLayout = ImageLayout.Stretch;
            ClientSize = new Size(582, 446);
            Controls.Add(btnGuest);
            Controls.Add(label1);
            Controls.Add(btnSignup);
            Controls.Add(btnLogin);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "스시모블";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLogin;
        private Button btnSignup;
        private Label label1;
        private Button btnGuest;
    }
}