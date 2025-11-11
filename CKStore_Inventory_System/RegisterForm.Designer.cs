namespace CKStore_Inventory_System
{
    partial class RegisterForm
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
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label6 = new Label();
            label5 = new Label();
            register_signIn = new Button();
            register_signup_btn = new Button();
            register_showPass = new CheckBox();
            register_password = new TextBox();
            label4 = new Label();
            register_username = new TextBox();
            label2 = new Label();
            close = new Label();
            label1 = new Label();
            register_cPassword = new TextBox();
            label7 = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(128, 128, 255);
            panel1.Controls.Add(pictureBox1);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(register_signIn);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(329, 454);
            panel1.TabIndex = 10;
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.icons8_inventory_100;
            pictureBox1.Location = new Point(119, 51);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(100, 100);
            pictureBox1.TabIndex = 12;
            pictureBox1.TabStop = false;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label6.ForeColor = Color.White;
            label6.Location = new Point(42, 159);
            label6.Name = "label6";
            label6.Size = new Size(251, 22);
            label6.TabIndex = 11;
            label6.Text = "CK Inventory Management";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.ForeColor = Color.White;
            label5.Location = new Point(45, 369);
            label5.Name = "label5";
            label5.Size = new Size(248, 22);
            label5.TabIndex = 10;
            label5.Text = "Already have an Account?";
            // 
            // register_signIn
            // 
            register_signIn.BackColor = Color.FromArgb(128, 128, 255);
            register_signIn.FlatStyle = FlatStyle.Flat;
            register_signIn.Font = new Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_signIn.ForeColor = SystemColors.ControlLightLight;
            register_signIn.Location = new Point(12, 394);
            register_signIn.Name = "register_signIn";
            register_signIn.Size = new Size(304, 35);
            register_signIn.TabIndex = 10;
            register_signIn.Text = "SIGN IN";
            register_signIn.UseVisualStyleBackColor = false;
            register_signIn.Click += register_signIn_Click;
            // 
            // register_signup_btn
            // 
            register_signup_btn.BackColor = Color.FromArgb(128, 128, 255);
            register_signup_btn.FlatStyle = FlatStyle.Flat;
            register_signup_btn.Font = new Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_signup_btn.ForeColor = SystemColors.ControlLightLight;
            register_signup_btn.Location = new Point(350, 364);
            register_signup_btn.Name = "register_signup_btn";
            register_signup_btn.Size = new Size(118, 35);
            register_signup_btn.TabIndex = 18;
            register_signup_btn.Text = "SIGN UP";
            register_signup_btn.UseVisualStyleBackColor = false;
            register_signup_btn.Click += register_signup_btn_Click;
            // 
            // register_showPass
            // 
            register_showPass.AutoSize = true;
            register_showPass.Font = new Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_showPass.Location = new Point(350, 316);
            register_showPass.Name = "register_showPass";
            register_showPass.Size = new Size(143, 21);
            register_showPass.TabIndex = 17;
            register_showPass.Text = "Show Password";
            register_showPass.UseVisualStyleBackColor = true;
            // 
            // register_password
            // 
            register_password.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_password.Location = new Point(350, 224);
            register_password.Name = "register_password";
            register_password.Size = new Size(297, 26);
            register_password.TabIndex = 16;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Rounded MT Bold", 11.25F);
            label4.Location = new Point(350, 203);
            label4.Name = "label4";
            label4.Size = new Size(85, 17);
            label4.TabIndex = 15;
            label4.Text = "Password:";
            // 
            // register_username
            // 
            register_username.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_username.Location = new Point(350, 155);
            register_username.Name = "register_username";
            register_username.Size = new Size(297, 26);
            register_username.TabIndex = 14;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 11.25F);
            label2.Location = new Point(350, 134);
            label2.Name = "label2";
            label2.Size = new Size(88, 17);
            label2.TabIndex = 13;
            label2.Text = "Username:";
            // 
            // close
            // 
            close.AutoSize = true;
            close.Font = new Font("Arial Rounded MT Bold", 12F);
            close.Location = new Point(662, 9);
            close.Name = "close";
            close.Size = new Size(18, 18);
            close.TabIndex = 12;
            close.Text = "X";
            close.Click += close_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(350, 77);
            label1.Name = "label1";
            label1.Size = new Size(110, 22);
            label1.TabIndex = 11;
            label1.Text = "REGISTER";
            // 
            // register_cPassword
            // 
            register_cPassword.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            register_cPassword.Location = new Point(350, 284);
            register_cPassword.Name = "register_cPassword";
            register_cPassword.Size = new Size(297, 26);
            register_cPassword.TabIndex = 20;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Arial Rounded MT Bold", 11.25F);
            label7.Location = new Point(350, 263);
            label7.Name = "label7";
            label7.Size = new Size(147, 17);
            label7.TabIndex = 19;
            label7.Text = "Confirm Password:";
            // 
            // RegisterForm
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(685, 454);
            Controls.Add(register_cPassword);
            Controls.Add(label7);
            Controls.Add(panel1);
            Controls.Add(register_signup_btn);
            Controls.Add(register_showPass);
            Controls.Add(register_password);
            Controls.Add(label4);
            Controls.Add(register_username);
            Controls.Add(label2);
            Controls.Add(close);
            Controls.Add(label1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "RegisterForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RegisterForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private PictureBox pictureBox1;
        private Label label6;
        private Label label5;
        private Button register_signIn;
        private Button register_signup_btn;
        private CheckBox register_showPass;
        private TextBox register_password;
        private Label label4;
        private TextBox register_username;
        private Label label2;
        private Label close;
        private Label label1;
        private TextBox register_cPassword;
        private Label label7;
    }
}