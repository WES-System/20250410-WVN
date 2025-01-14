namespace Tiering.View
{
    partial class Login_Form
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
            this.label1 = new System.Windows.Forms.Label();
            this.btn_LoginOK = new System.Windows.Forms.Button();
            this.btn_LoginCancel = new System.Windows.Forms.Button();
            this.text_password = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.Dock = System.Windows.Forms.DockStyle.Top;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 18F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(0, 0);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(527, 90);
            this.label1.TabIndex = 0;
            this.label1.Text = "码垛分架位和请求AGV任务系统";
            this.label1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btn_LoginOK
            // 
            this.btn_LoginOK.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_LoginOK.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_LoginOK.Location = new System.Drawing.Point(118, 200);
            this.btn_LoginOK.Margin = new System.Windows.Forms.Padding(4);
            this.btn_LoginOK.Name = "btn_LoginOK";
            this.btn_LoginOK.Size = new System.Drawing.Size(128, 45);
            this.btn_LoginOK.TabIndex = 2;
            this.btn_LoginOK.Text = "确定";
            this.btn_LoginOK.UseVisualStyleBackColor = true;
            this.btn_LoginOK.Click += new System.EventHandler(this.btn_LoginOK_Click);
            // 
            // btn_LoginCancel
            // 
            this.btn_LoginCancel.FlatStyle = System.Windows.Forms.FlatStyle.System;
            this.btn_LoginCancel.Font = new System.Drawing.Font("微軟正黑體", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(136)));
            this.btn_LoginCancel.Location = new System.Drawing.Point(335, 200);
            this.btn_LoginCancel.Margin = new System.Windows.Forms.Padding(4);
            this.btn_LoginCancel.Name = "btn_LoginCancel";
            this.btn_LoginCancel.Size = new System.Drawing.Size(128, 45);
            this.btn_LoginCancel.TabIndex = 3;
            this.btn_LoginCancel.Text = "取消";
            this.btn_LoginCancel.UseVisualStyleBackColor = true;
            this.btn_LoginCancel.Click += new System.EventHandler(this.btn_LoginCancel_Click);
            // 
            // text_password
            // 
            this.text_password.Font = new System.Drawing.Font("宋体", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.text_password.Location = new System.Drawing.Point(118, 115);
            this.text_password.Margin = new System.Windows.Forms.Padding(4);
            this.text_password.Name = "text_password";
            this.text_password.PasswordChar = '*';
            this.text_password.Size = new System.Drawing.Size(345, 34);
            this.text_password.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("微軟正黑體", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(44, 120);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 25);
            this.label2.TabIndex = 3;
            this.label2.Text = "密   码";
            // 
            // Login_Form
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(192)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.ClientSize = new System.Drawing.Size(527, 312);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.text_password);
            this.Controls.Add(this.btn_LoginCancel);
            this.Controls.Add(this.btn_LoginOK);
            this.Controls.Add(this.label1);
            this.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Login_Form";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "登录";
            this.Load += new System.EventHandler(this.TestForm_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btn_LoginOK;
        private System.Windows.Forms.Button btn_LoginCancel;
        private System.Windows.Forms.TextBox text_password;
        private System.Windows.Forms.Label label2;
    }
}