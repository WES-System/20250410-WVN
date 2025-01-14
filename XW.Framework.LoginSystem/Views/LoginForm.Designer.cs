namespace XW.Framework.LoginSystem.Views
{
    partial class LoginForm
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.panel1 = new System.Windows.Forms.Panel();
            this.label1 = new System.Windows.Forms.Label();
            this.panel2 = new System.Windows.Forms.Panel();
            this.text_errorMsg = new System.Windows.Forms.RichTextBox();
            this.btn_CencelLogin = new System.Windows.Forms.Button();
            this.btn_LoginSystem = new System.Windows.Forms.Button();
            this.text_Password = new System.Windows.Forms.TextBox();
            this.text_Username = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.panel1.SuspendLayout();
            this.panel2.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(42)))), ((int)(((byte)(116)))), ((int)(((byte)(145)))));
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(3, -3);
            this.panel1.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1251, 195);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(1251, 195);
            this.label1.TabIndex = 0;
            this.label1.Text = "-----用户登录-----";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // panel2
            // 
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel2.Controls.Add(this.text_errorMsg);
            this.panel2.Controls.Add(this.btn_CencelLogin);
            this.panel2.Controls.Add(this.btn_LoginSystem);
            this.panel2.Controls.Add(this.text_Password);
            this.panel2.Controls.Add(this.text_Username);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(3, 198);
            this.panel2.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panel2.Name = "panel2";
            this.panel2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.panel2.Size = new System.Drawing.Size(1229, 762);
            this.panel2.TabIndex = 7;
            // 
            // text_errorMsg
            // 
            this.text_errorMsg.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.text_errorMsg.ForeColor = System.Drawing.Color.Red;
            this.text_errorMsg.Location = new System.Drawing.Point(228, 549);
            this.text_errorMsg.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.text_errorMsg.Name = "text_errorMsg";
            this.text_errorMsg.Size = new System.Drawing.Size(757, 150);
            this.text_errorMsg.TabIndex = 16;
            this.text_errorMsg.Text = "";
            this.text_errorMsg.Visible = false;
            // 
            // btn_CencelLogin
            // 
            this.btn_CencelLogin.BackColor = System.Drawing.Color.Teal;
            this.btn_CencelLogin.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CencelLogin.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_CencelLogin.ForeColor = System.Drawing.Color.White;
            this.btn_CencelLogin.Location = new System.Drawing.Point(678, 432);
            this.btn_CencelLogin.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btn_CencelLogin.Name = "btn_CencelLogin";
            this.btn_CencelLogin.Size = new System.Drawing.Size(307, 90);
            this.btn_CencelLogin.TabIndex = 15;
            this.btn_CencelLogin.Text = "取消";
            this.btn_CencelLogin.UseVisualStyleBackColor = false;
            this.btn_CencelLogin.Click += new System.EventHandler(this.Btn_CencelLogin_Click);
            // 
            // btn_LoginSystem
            // 
            this.btn_LoginSystem.BackColor = System.Drawing.Color.Teal;
            this.btn_LoginSystem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_LoginSystem.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_LoginSystem.ForeColor = System.Drawing.Color.White;
            this.btn_LoginSystem.Location = new System.Drawing.Point(225, 432);
            this.btn_LoginSystem.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.btn_LoginSystem.Name = "btn_LoginSystem";
            this.btn_LoginSystem.Size = new System.Drawing.Size(307, 90);
            this.btn_LoginSystem.TabIndex = 15;
            this.btn_LoginSystem.Text = "登录";
            this.btn_LoginSystem.UseVisualStyleBackColor = false;
            this.btn_LoginSystem.Click += new System.EventHandler(this.Btn_LoginSystem_Click);
            // 
            // text_Password
            // 
            this.text_Password.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.text_Password.Location = new System.Drawing.Point(535, 258);
            this.text_Password.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.text_Password.Name = "text_Password";
            this.text_Password.PasswordChar = '*';
            this.text_Password.Size = new System.Drawing.Size(447, 63);
            this.text_Password.TabIndex = 14;
            // 
            // text_Username
            // 
            this.text_Username.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.text_Username.Location = new System.Drawing.Point(535, 126);
            this.text_Username.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.text_Username.Name = "text_Username";
            this.text_Username.ReadOnly = true;
            this.text_Username.Size = new System.Drawing.Size(447, 63);
            this.text_Username.TabIndex = 13;
            this.text_Username.Text = "PAE";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(215, 264);
            this.label3.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(219, 61);
            this.label3.TabIndex = 11;
            this.label3.Text = "用户密码";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(215, 135);
            this.label2.Margin = new System.Windows.Forms.Padding(6, 0, 6, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(219, 61);
            this.label2.TabIndex = 12;
            this.label2.Text = "用户名称";
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(19F, 36F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1238, 960);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.LoginForm_FormClosing);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_CencelLogin;
        private System.Windows.Forms.Button btn_LoginSystem;
        private System.Windows.Forms.TextBox text_Password;
        private System.Windows.Forms.TextBox text_Username;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox text_errorMsg;
    }
}

