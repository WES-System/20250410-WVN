using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tiering.View
{
    public partial class Login_Form : Form
    {
        private string psd = "wistronweihu";
        public Login_Form()
        {
            InitializeComponent();
        }

        private void TestForm_Load(object sender, EventArgs e)
        {
           
        }

        private void btn_LoginOK_Click(object sender, EventArgs e)
        {
            if (text_password.Text.Trim()== psd)
            {
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                this.DialogResult = DialogResult.No;
            }
        }

        private void btn_LoginCancel_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
        }
    }
}
