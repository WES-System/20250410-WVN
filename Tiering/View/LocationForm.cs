using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;
using System.Collections.Concurrent;
using AppConfig;

namespace Tiering.View
{
    public partial class TV : Form
    {
        ConcurrentDictionary<string, string> Dic = new ConcurrentDictionary<string, string>();
        List<TextBox> ListTB;
        static TV instance = null;
        public static TV TVLocationGet()
        {
            if (instance == null)
            {
                instance = new TV();
            }
            return instance;


        }
        private TV()
        {
            InitializeComponent();
        }
        private void save_Click(object sender, EventArgs e)
        {
            //Configuration cfa = ConfigurationManager.OpenExeConfiguration(ConfigurationUserLevel.None);
            //cfa.AppSettings.Settings["DemoKey"].Value = "DemoValue";
            //  cfa.Save();

            Tiering_Frm.LOGGER();
            this.Close();
        }
        private void TVLocation_Load(object sender, EventArgs e)
        {
            ListTB = new List<TextBox>
            { TVLocation1, TVLocation2, TVLocation3, TVLocation4, TVLocation5 };
            // 将读取到的数据显示到界面文本框
            foreach (TextBox item in ListTB)
            {
                item.Text = AppConfigAccess.GetAppSetting(item.Name);
                Dic.TryAdd(item.Name, item.Text);
                item.KeyDown += new KeyEventHandler(this.TVLocation1_KeyDown);
            }
        }

        private void TVLocation1_KeyDown(object sender, KeyEventArgs e)
        {
            
            if (e.KeyCode == Keys.Enter )
            {
                TextBox buf = sender as TextBox;
                if (buf.Text != Dic[buf.Name])
                { 
                    AppConfigAccess.UpdateAppSettings(buf.Name, buf.Text);
                    MessageBox.Show($"{buf.Name}更改成功");
                }
                else
                {
                    MessageBox.Show($"{buf.Name}不用修改");
                }
                
            }
            
            
        }

        private void TVLocation_FormClosing(object sender, FormClosingEventArgs e)
        {
            instance = null;
        }
    }
}