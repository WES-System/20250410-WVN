using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using XW.Framework.LoginSystem.Service;

namespace XW.Framework.LoginSystem.Views
{
    public partial class PasswordForm : Form
    {
        private UserService userService = new UserService();
        private bool isClosedResetPsdForm = true;
        public string Username { get; private set; }
        public string Password { get; private set; }

        public PasswordForm()
        {
            InitializeComponent();
            this.text_errorMsg.Visible = false;
        }

        private void Btn_CencelResetPsd_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            isClosedResetPsdForm = false;
            this.Close();
        }

        private void Btn_ResetPassword_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(text_OriginalPsd.Text.Trim()) || string.IsNullOrEmpty(text_Username.Text.Trim())
                || string.IsNullOrEmpty(text_ResetNewPsd.Text.Trim()))
            {
                this.text_errorMsg.Visible = true;
                this.text_errorMsg.Text = "用户名密码不能为空，请输入的密码！";
                this.DialogResult = DialogResult.No;
            }
            else
            {
                try
                {
                    if (userService.UserLogin(text_Username.Text.Trim(), text_OriginalPsd.Text.Trim()))
                    {
                        isClosedResetPsdForm = false;
                        userService.UserRestPsd(text_ResetNewPsd.Text.Trim());
                        this.DialogResult = DialogResult.OK;
                    }
                    else
                    {
                        this.text_errorMsg.Visible = true;
                        this.text_errorMsg.Text = "用户名或者密码错误，请确认！";
                        this.DialogResult = DialogResult.No;
                    }

                }
                catch (Exception ex)
                {
                    this.text_errorMsg.Visible = true;
                    this.text_errorMsg.Text = ex.Message;
                    this.DialogResult = DialogResult.No;
                }
            }
        }

        private void PasswordForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = isClosedResetPsdForm;
        }
    }
}
