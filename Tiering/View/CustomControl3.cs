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
    public class CustomButtonPanel : UserControl
    {
        private Button[] buttons = new Button[6];
        private int selectedButtonIndex = -1; // 记录当前放大的按钮索引

        public CustomButtonPanel()
        {
            InitializeButtons();
            ArrangeButtons();
        }

        private void InitializeButtons()
        {
            for (int i = 0; i < buttons.Length; i++)
            {
                buttons[i] = new Button { Text = $"Button {i + 1}" };
                buttons[i].DoubleClick += OnButtonClick;
                Controls.Add(buttons[i]);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            ArrangeButtons();
        }

        private void ArrangeButtons()
        {
            if (selectedButtonIndex != -1 && !buttons[selectedButtonIndex].Bounds.Contains(this.ClientRectangle))
            {
                RestoreAllButtons();
            }

            float buttonWidth = ClientSize.Width / 3f;
            float buttonHeight = ClientSize.Height / 2f;

            for (int row = 0; row < 2; ++row)
            {
                for (int col = 0; col < 3; ++col)
                {
                    var index = row * 3 + col;
                    if (index >= buttons.Length || index == selectedButtonIndex) continue;

                    buttons[index].Location = new Point((int)(buttonWidth * col), (int)(buttonHeight * row));
                    buttons[index].Size = new Size((int)buttonWidth, (int)buttonHeight);
                }
            }
        }

        private void OnButtonClick(object sender, EventArgs e)
        {
            Button clickedButton = sender as Button;
            int currentIndex = Array.IndexOf(buttons, clickedButton);

            if (currentIndex == selectedButtonIndex)
            {
                RestoreAllButtons();
            }
            else
            {
                ExpandButton(currentIndex);
            }
        }

        private void ExpandButton(int index)
        {
            foreach (var btn in buttons)
            {
                btn.Visible = true;
            }

            buttons[index].Dock = DockStyle.Fill;
            selectedButtonIndex = index;
        }

        private void RestoreAllButtons()
        {
            foreach (var btn in buttons)
            {
                btn.Dock = DockStyle.None;
            }

            selectedButtonIndex = -1;
            ArrangeButtons();
        }
    }
}
