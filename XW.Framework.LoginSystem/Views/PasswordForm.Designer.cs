namespace XW.Framework.LoginSystem.Views
{
    partial class PasswordForm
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
            this.btn_CencelResetPassword = new System.Windows.Forms.Button();
            this.btn_ResetPassword = new System.Windows.Forms.Button();
            this.text_ResetNewPsd = new System.Windows.Forms.TextBox();
            this.text_Username = new System.Windows.Forms.TextBox();
            this.text_OriginalPsd = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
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
            this.panel1.Location = new System.Drawing.Point(1, -1);
            this.panel1.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(395, 65);
            this.panel1.TabIndex = 0;
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.ForeColor = System.Drawing.Color.White;
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(395, 65);
            this.label1.TabIndex = 0;
            this.label1.Text = "-----用户更新密码-----";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panel2
            // 
            this.panel2.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.panel2.Controls.Add(this.text_errorMsg);
            this.panel2.Controls.Add(this.btn_CencelResetPassword);
            this.panel2.Controls.Add(this.btn_ResetPassword);
            this.panel2.Controls.Add(this.text_ResetNewPsd);
            this.panel2.Controls.Add(this.text_Username);
            this.panel2.Controls.Add(this.text_OriginalPsd);
            this.panel2.Controls.Add(this.label4);
            this.panel2.Controls.Add(this.label3);
            this.panel2.Controls.Add(this.label2);
            this.panel2.Location = new System.Drawing.Point(1, 66);
            this.panel2.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.panel2.Name = "panel2";
            this.panel2.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.panel2.Size = new System.Drawing.Size(388, 254);
            this.panel2.TabIndex = 7;
            // 
            // text_errorMsg
            // 
            this.text_errorMsg.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.text_errorMsg.ForeColor = System.Drawing.Color.Red;
            this.text_errorMsg.Location = new System.Drawing.Point(72, 187);
            this.text_errorMsg.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.text_errorMsg.Name = "text_errorMsg";
            this.text_errorMsg.Size = new System.Drawing.Size(239, 50);
            this.text_errorMsg.TabIndex = 16;
            this.text_errorMsg.Text = "";
            this.text_errorMsg.Visible = false;
            // 
            // btn_CencelResetPassword
            // 
            this.btn_CencelResetPassword.BackColor = System.Drawing.Color.Teal;
            this.btn_CencelResetPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_CencelResetPassword.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_CencelResetPassword.ForeColor = System.Drawing.Color.White;
            this.btn_CencelResetPassword.Location = new System.Drawing.Point(214, 144);
            this.btn_CencelResetPassword.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_CencelResetPassword.Name = "btn_CencelResetPassword";
            this.btn_CencelResetPassword.Size = new System.Drawing.Size(97, 30);
            this.btn_CencelResetPassword.TabIndex = 15;
            this.btn_CencelResetPassword.Text = "取消";
            this.btn_CencelResetPassword.UseVisualStyleBackColor = false;
            this.btn_CencelResetPassword.Click += new System.EventHandler(this.Btn_CencelResetPsd_Click);
            // 
            // btn_ResetPassword
            // 
            this.btn_ResetPassword.BackColor = System.Drawing.Color.Teal;
            this.btn_ResetPassword.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btn_ResetPassword.Font = new System.Drawing.Font("微软雅黑", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btn_ResetPassword.ForeColor = System.Drawing.Color.White;
            this.btn_ResetPassword.Location = new System.Drawing.Point(71, 144);
            this.btn_ResetPassword.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_ResetPassword.Name = "btn_ResetPassword";
            this.btn_ResetPassword.Size = new System.Drawing.Size(97, 30);
            this.btn_ResetPassword.TabIndex = 15;
            this.btn_ResetPassword.Text = "确定";
            this.btn_ResetPassword.UseVisualStyleBackColor = false;
            this.btn_ResetPassword.Click += new System.EventHandler(this.Btn_ResetPassword_Click);
            // 
            // text_ResetNewPsd
            // 
            this.text_ResetNewPsd.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.text_ResetNewPsd.Location = new System.Drawing.Point(169, 104);
            this.text_ResetNewPsd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.text_ResetNewPsd.Name = "text_ResetNewPsd";
            this.text_ResetNewPsd.Size = new System.Drawing.Size(144, 26);
            this.text_ResetNewPsd.TabIndex = 14;
            // 
            // text_Username
            // 
            this.text_Username.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.text_Username.Location = new System.Drawing.Point(169, 19);
            this.text_Username.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.text_Username.Name = "text_Username";
            this.text_Username.ReadOnly = true;
            this.text_Username.Size = new System.Drawing.Size(144, 26);
            this.text_Username.TabIndex = 13;
            this.text_Username.Text = "PAE";
            // 
            // text_OriginalPsd
            // 
            this.text_OriginalPsd.Font = new System.Drawing.Font("Arial", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.text_OriginalPsd.Location = new System.Drawing.Point(169, 62);
            this.text_OriginalPsd.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.text_OriginalPsd.Name = "text_OriginalPsd";
            this.text_OriginalPsd.Size = new System.Drawing.Size(144, 26);
            this.text_OriginalPsd.TabIndex = 13;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label4.Location = new System.Drawing.Point(68, 22);
            this.label4.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(61, 20);
            this.label4.TabIndex = 12;
            this.label4.Text = "用户名:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label3.Location = new System.Drawing.Point(68, 106);
            this.label3.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(77, 20);
            this.label3.TabIndex = 11;
            this.label3.Text = "重置密码:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft JhengHei UI", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.label2.Location = new System.Drawing.Point(68, 64);
            this.label2.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(77, 20);
            this.label2.TabIndex = 12;
            this.label2.Text = "原始密码:";
            // 
            // PasswordForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(391, 320);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "PasswordForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Login";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.PasswordForm_FormClosing);
            this.panel1.ResumeLayout(false);
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.Button btn_CencelResetPassword;
        private System.Windows.Forms.Button btn_ResetPassword;
        private System.Windows.Forms.TextBox text_ResetNewPsd;
        private System.Windows.Forms.TextBox text_OriginalPsd;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.RichTextBox text_errorMsg;
        private System.Windows.Forms.TextBox text_Username;
        private System.Windows.Forms.Label label4;
    }
}

