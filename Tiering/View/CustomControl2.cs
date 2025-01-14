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
    public partial class CustomControl2 : UserControl
    {
        private Panel containerPanel = new Panel();
        private Button[] buttons = new Button[6];
        private int expandedButtonIndex = -1;

        public CustomControl2()
        {
            InitializeComponents();
        }

        private void InitializeComponents()
        {
            this.Controls.Add(containerPanel);
            containerPanel.Dock = DockStyle.Fill;
            InitializeButtons();
        }

        private void InitializeButtons()
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i] = new Button
                {
                    Text = $"Button {i + 1}",
                    Tag = i // 用这个来区分按钮
                };
                buttons[i].MouseDoubleClick += Button_MouseDoubleClick;
                containerPanel.Controls.Add(buttons[i]);
            }
            ResizeButtons();
        }

        private void Button_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            Button clickedButton = sender as Button;
            if (clickedButton != null)
            {
                int clickedButtonIndex = (int)clickedButton.Tag;
                if (expandedButtonIndex == clickedButtonIndex)
                {
                    // 恢复原状
                    expandedButtonIndex = -1;
                }
                else
                {
                    // 放大被点击的按钮
                    expandedButtonIndex = clickedButtonIndex;
                }
                ResizeButtons();
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ResizeButtons();
        }

        private void ResizeButtons()
        {
            if (expandedButtonIndex >= 0)
            {
                // 一个按钮放大，其他按钮隐藏
                buttons[expandedButtonIndex].Bounds = containerPanel.ClientRectangle;
                for (int i = 0; i < buttons.Length; i++)
                {
                    buttons[i].Visible = (i == expandedButtonIndex);
                }
            }
            else
            {
                // 所有按钮可见并恢复原始布局
                int rows = 2;
                int cols = 3;
                int buttonWidth = containerPanel.ClientSize.Width / cols;
                int buttonHeight = containerPanel.ClientSize.Height / rows;

                for (int i = 0; i < buttons.Length; i++)
                {
                    buttons[i].Visible = true;
                    int row = i / cols;
                    int col = i % cols;
                    buttons[i].Bounds = new Rectangle(col *buttonWidth, row *buttonHeight, buttonWidth, buttonHeight);
                }
            }
        }
    }
}
