using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tiering
{
    public partial class CustomControl : UserControl
    {
        private ToolTip toolTip;

        public string CustomProperty { get; set; }

        public CustomControl()
        {
            // 初始化 ToolTip
            toolTip = new ToolTip();

            // 设置自定义属性的初始值
            CustomProperty = "Default Property Value";

            // 事件订阅
            this.MouseEnter += CustomControl_MouseEnter;
            this.MouseLeave += CustomControl_MouseLeave;
        }

        private void CustomControl_MouseEnter(object sender, EventArgs e)
        {
            // 鼠标进入时显示 ToolTip
            toolTip.Show(CustomProperty, this, this.Width / 2, this.Height / 2);
        }

        private void CustomControl_MouseLeave(object sender, EventArgs e)
        {
            // 鼠标离开时隐藏 ToolTip
            toolTip.Hide(this);
        }
    }
}
