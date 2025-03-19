using log4net.Appender;
using log4net.Core;
using log4net.Layout;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tiering
{
    public class TextBoxBaseAppender : AppenderSkeleton
    {
        public RichTextBox _textBox;
        public RichTextBox TextBox { get { return _textBox; } set { _textBox = value; } }
        string MyName { get; set; }
        public TextBoxBaseAppender(string buf)
        {
            MyName = buf;
        }
        protected override void Append(LoggingEvent loggingEvent)
        {
            if (MyName != loggingEvent.LoggerName)
            {
                return;
            }
            if (this._textBox == null)
            {
                return;
            }
            if (!this._textBox.IsHandleCreated)
            {
                return;
            }
            if (this._textBox.IsDisposed)
            {
                return;
            }
            var patternLayout = this.Layout as PatternLayout;

            var str = string.Empty;
            if (patternLayout != null)
            {
                str = patternLayout.Format(loggingEvent);

                if (loggingEvent.ExceptionObject != null)
                {
                    str += loggingEvent.ExceptionObject.ToString() + "\r\n";
                }
            }
            else
            {
                str = loggingEvent.LoggerName + "-" + loggingEvent.RenderedMessage + "\r\n";
            }

            if (!this._textBox.InvokeRequired)
            {
                printf(str);
            }
            else
            {
                this._textBox.BeginInvoke((MethodInvoker)delegate
                {
                    if (!this._textBox.IsHandleCreated)
                    {
                        return;
                    }

                    if (this._textBox.IsDisposed)
                    {
                        return;
                    }
                    printf(str);
                });
            }
        }
        private void printf(string str)
        {
            this._textBox.Font = new Font("微软雅黑", 10, FontStyle.Regular);
            this._textBox.SelectionColor = Color.Green;
            //若是超过N行 则清除  
            if (_textBox.Lines.Length > 500)
            {
                _textBox.Clear();
                this._textBox.AppendText("更多日志，请到日志文件中查看。\r\n");
            }
            if (str.Contains("ERROR"))
            {
                this._textBox.SelectionColor = Color.Red;
            }
            if (str.Contains("WARN"))
            {
                this._textBox.SelectionColor = Color.Orange;
            }
            if (str.Contains("FATAL"))
            {
                //this._textBox.SelectionColor = Color.Red;
                this._textBox.SelectionColor = Color.Purple;
            }
            this._textBox.AppendText(str);
            this._textBox.ScrollToCaret();
        }
    }
}
