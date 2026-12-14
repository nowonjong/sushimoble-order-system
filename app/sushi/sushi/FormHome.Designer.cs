namespace sushi
{
    partial class FormHome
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormHome));
            btnHome = new Button();
            btnOrder = new Button();
            btnPoint = new Button();
            pnlContent = new Panel();
            pnlHome = new Panel();
            btnLogout = new Button();
            label1 = new Label();
            btnPickup = new Button();
            btnDelivery = new Button();
            label2 = new Label();
            lbMember = new Label();
            pnlContent.SuspendLayout();
            pnlHome.SuspendLayout();
            SuspendLayout();
            // 
            // btnHome
            // 
            btnHome.BackColor = Color.FromArgb(238, 220, 200);
            btnHome.FlatAppearance.BorderColor = Color.FromArgb(169, 39, 43);
            btnHome.FlatStyle = FlatStyle.Flat;
            btnHome.Font = new Font("굴림", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            btnHome.Location = new Point(-1, 393);
            btnHome.Name = "btnHome";
            btnHome.Size = new Size(115, 46);
            btnHome.TabIndex = 4;
            btnHome.Text = "홈";
            btnHome.UseVisualStyleBackColor = false;
            btnHome.Click += btnHome_Click;
            // 
            // btnOrder
            // 
            btnOrder.BackColor = Color.FromArgb(238, 220, 200);
            btnOrder.FlatAppearance.BorderColor = Color.FromArgb(169, 39, 43);
            btnOrder.FlatStyle = FlatStyle.Flat;
            btnOrder.Font = new Font("굴림", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            btnOrder.Location = new Point(112, 393);
            btnOrder.Name = "btnOrder";
            btnOrder.Size = new Size(115, 46);
            btnOrder.TabIndex = 4;
            btnOrder.Text = "주문내역";
            btnOrder.UseVisualStyleBackColor = false;
            btnOrder.Click += btnOrder_Click;
            // 
            // btnPoint
            // 
            btnPoint.BackColor = Color.FromArgb(238, 220, 200);
            btnPoint.FlatAppearance.BorderColor = Color.FromArgb(169, 39, 43);
            btnPoint.FlatStyle = FlatStyle.Flat;
            btnPoint.Font = new Font("굴림", 9.75F, FontStyle.Bold, GraphicsUnit.Point);
            btnPoint.Location = new Point(225, 393);
            btnPoint.Name = "btnPoint";
            btnPoint.Size = new Size(115, 46);
            btnPoint.TabIndex = 5;
            btnPoint.Text = "포인트내역";
            btnPoint.UseVisualStyleBackColor = false;
            btnPoint.Click += btnPoint_Click;
            // 
            // pnlContent
            // 
            pnlContent.Controls.Add(pnlHome);
            pnlContent.Location = new Point(-1, 0);
            pnlContent.Name = "pnlContent";
            pnlContent.Size = new Size(341, 394);
            pnlContent.TabIndex = 6;
            // 
            // pnlHome
            // 
            pnlHome.BackColor = Color.Transparent;
            pnlHome.BackgroundImage = (Image)resources.GetObject("pnlHome.BackgroundImage");
            pnlHome.BackgroundImageLayout = ImageLayout.Stretch;
            pnlHome.Controls.Add(btnLogout);
            pnlHome.Controls.Add(label1);
            pnlHome.Controls.Add(btnPickup);
            pnlHome.Controls.Add(btnDelivery);
            pnlHome.Controls.Add(label2);
            pnlHome.Controls.Add(lbMember);
            pnlHome.Location = new Point(2, 3);
            pnlHome.Name = "pnlHome";
            pnlHome.Size = new Size(338, 391);
            pnlHome.TabIndex = 0;
            // 
            // btnLogout
            // 
            btnLogout.BackColor = Color.FromArgb(238, 220, 200);
            btnLogout.Location = new Point(270, 3);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(65, 41);
            btnLogout.TabIndex = 7;
            btnLogout.Text = "로그아웃";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = Color.Transparent;
            label1.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(60, 162);
            label1.Name = "label1";
            label1.Size = new Size(218, 25);
            label1.TabIndex = 6;
            label1.Text = "어떻게 주문하시겠어요?";
            // 
            // btnPickup
            // 
            btnPickup.BackColor = Color.FromArgb(238, 220, 200);
            btnPickup.Font = new Font("굴림", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnPickup.Location = new Point(191, 248);
            btnPickup.Name = "btnPickup";
            btnPickup.Size = new Size(118, 66);
            btnPickup.TabIndex = 4;
            btnPickup.Text = "🛍포장 주문";
            btnPickup.UseVisualStyleBackColor = false;
            btnPickup.Click += btnPickup_Click;
            // 
            // btnDelivery
            // 
            btnDelivery.BackColor = Color.FromArgb(238, 220, 200);
            btnDelivery.Font = new Font("굴림", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnDelivery.Location = new Point(29, 248);
            btnDelivery.Name = "btnDelivery";
            btnDelivery.Size = new Size(118, 66);
            btnDelivery.TabIndex = 5;
            btnDelivery.Text = "\U0001f6f5 배달 주문";
            btnDelivery.UseVisualStyleBackColor = false;
            btnDelivery.Click += btnDelivery_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = Color.Transparent;
            label2.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(49, 84);
            label2.Name = "label2";
            label2.Size = new Size(88, 25);
            label2.TabIndex = 2;
            label2.Text = "스시모블";
            // 
            // lbMember
            // 
            lbMember.AutoSize = true;
            lbMember.BackColor = Color.Transparent;
            lbMember.Font = new Font("맑은 고딕", 14.25F, FontStyle.Bold, GraphicsUnit.Point);
            lbMember.Location = new Point(219, 84);
            lbMember.Name = "lbMember";
            lbMember.Size = new Size(69, 25);
            lbMember.TabIndex = 3;
            lbMember.Text = "회원명";
            // 
            // FormHome
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(339, 438);
            Controls.Add(pnlContent);
            Controls.Add(btnPoint);
            Controls.Add(btnOrder);
            Controls.Add(btnHome);
            Name = "FormHome";
            StartPosition = FormStartPosition.CenterParent;
            Text = "홈화면";
            pnlContent.ResumeLayout(false);
            pnlHome.ResumeLayout(false);
            pnlHome.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Button btnHome;
        private Button btnOrder;
        private Button btnPoint;
        private Panel pnlContent;
        private Panel pnlHome;
        private Button btnPickup;
        private Button btnDelivery;
        private Label label2;
        private Label lbMember;
        private Label label1;
        private Button btnLogout;
    }
}
