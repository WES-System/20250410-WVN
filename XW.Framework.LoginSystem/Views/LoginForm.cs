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
    public partial class LoginForm : Form
    {
        private UserService userService = new UserService();
        private bool isClosedLoginForm = true;
        public string Username { get; private set; }
        public string Password { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            this.text_errorMsg.Visible = false;
        }

        private void LoginForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = isClosedLoginForm;
        }

        private void Btn_LoginSystem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(text_Username.Text.Trim()) || string.IsNullOrEmpty(text_Password.Text.Trim()))
            {
                this.text_errorMsg.Visible = true;
                this.text_errorMsg.Text = "用户名或者密码不能为空，请输入正确的密码！";
                this.DialogResult = DialogResult.No;
            }
            else
            {
                try
                {
                    if (userService.UserLogin(text_Username.Text.Trim(), text_Password.Text.Trim()))
                    {
                        isClosedLoginForm = false;
                        Username = text_Username.Text.Trim();
                        Password = text_Password.Text.Trim();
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

        private void Btn_CencelLogin_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            isClosedLoginForm = false;
            this.Close();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
