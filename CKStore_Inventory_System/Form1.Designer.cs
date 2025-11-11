namespace CKStore_Inventory_System
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            pictureBox1 = new PictureBox();
            label6 = new Label();
            label5 = new Label();
            login_register = new Button();
            label1 = new Label();
            close = new Label();
            label2 = new Label();
            login_username = new TextBox();
            login_password = new TextBox();
            label4 = new Label();
            login_showPass = new CheckBox();
            login_btn = new Button();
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
            panel1.Controls.Add(login_register);
            panel1.Dock = DockStyle.Left;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(330, 454);
            panel1.TabIndex = 0;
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
            label5.Location = new Point(70, 369);
            label5.Name = "label5";
            label5.Size = new Size(188, 22);
            label5.TabIndex = 10;
            label5.Text = "Create an account?";
            // 
            // login_register
            // 
            login_register.BackColor = Color.FromArgb(128, 128, 255);
            login_register.FlatStyle = FlatStyle.Flat;
            login_register.Font = new Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_register.ForeColor = SystemColors.ControlLightLight;
            login_register.Location = new Point(12, 394);
            login_register.Name = "login_register";
            login_register.Size = new Size(304, 35);
            login_register.TabIndex = 10;
            login_register.Text = "REGISTER";
            login_register.UseVisualStyleBackColor = false;
            login_register.Click += login_register_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Arial Rounded MT Bold", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(352, 77);
            label1.Name = "label1";
            label1.Size = new Size(83, 22);
            label1.TabIndex = 1;
            label1.Text = "SIGN IN";
            // 
            // close
            // 
            close.AutoSize = true;
            close.Font = new Font("Arial Rounded MT Bold", 12F);
            close.Location = new Point(658, 9);
            close.Name = "close";
            close.Size = new Size(18, 18);
            close.TabIndex = 3;
            close.Text = "X";
            close.Click += close_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Arial Rounded MT Bold", 11.25F);
            label2.Location = new Point(352, 134);
            label2.Name = "label2";
            label2.Size = new Size(88, 17);
            label2.TabIndex = 4;
            label2.Text = "Username:";
            // 
            // login_username
            // 
            login_username.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_username.Location = new Point(352, 155);
            login_username.Name = "login_username";
            login_username.Size = new Size(297, 26);
            login_username.TabIndex = 5;
            // 
            // login_password
            // 
            login_password.Font = new Font("Arial Rounded MT Bold", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_password.Location = new Point(352, 224);
            login_password.Name = "login_password";
            login_password.PasswordChar = '*';
            login_password.Size = new Size(297, 26);
            login_password.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Arial Rounded MT Bold", 11.25F);
            label4.Location = new Point(352, 203);
            label4.Name = "label4";
            label4.Size = new Size(85, 17);
            label4.TabIndex = 6;
            label4.Text = "Password:";
            // 
            // login_showPass
            // 
            login_showPass.AutoSize = true;
            login_showPass.Font = new Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_showPass.Location = new Point(352, 256);
            login_showPass.Name = "login_showPass";
            login_showPass.Size = new Size(143, 21);
            login_showPass.TabIndex = 8;
            login_showPass.Text = "Show Password";
            login_showPass.UseVisualStyleBackColor = true;
            // 
            // login_btn
            // 
            login_btn.BackColor = Color.FromArgb(128, 128, 255);
            login_btn.FlatStyle = FlatStyle.Flat;
            login_btn.Font = new Font("Arial Rounded MT Bold", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            login_btn.ForeColor = SystemColors.ControlLightLight;
            login_btn.Location = new Point(352, 304);
            login_btn.Name = "login_btn";
            login_btn.Size = new Size(118, 35);
            login_btn.TabIndex = 9;
            login_btn.Text = "LOGIN";
            login_btn.UseVisualStyleBackColor = false;
            // 
            // Form1
            // 
            AutoScaleMode = AutoScaleMode.None;
            AutoSizeMode = AutoSizeMode.GrowAndShrink;
            BackColor = Color.White;
            ClientSize = new Size(685, 454);
            Controls.Add(login_btn);
            Controls.Add(login_showPass);
            Controls.Add(login_password);
            Controls.Add(label4);
            Controls.Add(login_username);
            Controls.Add(label2);
            Controls.Add(close);
            Controls.Add(label1);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.None;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Form1";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label label1;
        private Label close;
        private Label label2;
        private TextBox login_username;
        private TextBox login_password;
        private Label label4;
        private CheckBox login_showPass;
        private Button login_btn;
        private Label label6;
        private Label label5;
        private Button login_register;
        private PictureBox pictureBox1;
    }
}
