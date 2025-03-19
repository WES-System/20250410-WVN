
namespace Tiering
{
    partial class MainForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            this.Label_Label = new System.Windows.Forms.Label();
            this.TextBox_Label = new System.Windows.Forms.TextBox();
            this.Label_IT1 = new System.Windows.Forms.Label();
            this.Label_Result = new System.Windows.Forms.Label();
            this.Label_Message = new System.Windows.Forms.Label();
            this.button1 = new System.Windows.Forms.Button();
            this.TextBox_Line = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.TextBox_StageCode = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.TextBox_StationName = new System.Windows.Forms.TextBox();
            this.TextBox_EmployeeID = new System.Windows.Forms.TextBox();
            this.label13 = new System.Windows.Forms.Label();
            this.TextBox_Timer = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            this.TB_Log = new System.Windows.Forms.RichTextBox();
            this.Label_Label2 = new System.Windows.Forms.Label();
            this.TextBox_Label2 = new System.Windows.Forms.TextBox();
            this.label7 = new System.Windows.Forms.Label();
            this.button2 = new System.Windows.Forms.Button();
            this.TextBox_Line2 = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.TextBox_StageCode2 = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.label10 = new System.Windows.Forms.Label();
            this.TextBox_StationName2 = new System.Windows.Forms.TextBox();
            this.TextBox_EmployeeID2 = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.TextBox_Timer2 = new System.Windows.Forms.TextBox();
            this.SuspendLayout();
            // 
            // Label_Label
            // 
            this.Label_Label.AutoSize = true;
            this.Label_Label.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label_Label.Location = new System.Drawing.Point(104, 126);
            this.Label_Label.Name = "Label_Label";
            this.Label_Label.Size = new System.Drawing.Size(86, 31);
            this.Label_Label.TabIndex = 64;
            this.Label_Label.Text = "端口：";
            // 
            // TextBox_Label
            // 
            this.TextBox_Label.Font = new System.Drawing.Font("微软雅黑", 13.8F);
            this.TextBox_Label.Location = new System.Drawing.Point(202, 126);
            this.TextBox_Label.Name = "TextBox_Label";
            this.TextBox_Label.Size = new System.Drawing.Size(201, 38);
            this.TextBox_Label.TabIndex = 65;
            this.TextBox_Label.Text = "Temp";
            this.TextBox_Label.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBox_Label_KeyPress);
            // 
            // Label_IT1
            // 
            this.Label_IT1.AutoSize = true;
            this.Label_IT1.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label_IT1.Location = new System.Drawing.Point(104, 173);
            this.Label_IT1.Name = "Label_IT1";
            this.Label_IT1.Size = new System.Drawing.Size(86, 31);
            this.Label_IT1.TabIndex = 66;
            this.Label_IT1.Text = "线别：";
            // 
            // Label_Result
            // 
            this.Label_Result.AutoSize = true;
            this.Label_Result.Font = new System.Drawing.Font("微软雅黑", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label_Result.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(192)))), ((int)(((byte)(0)))));
            this.Label_Result.Location = new System.Drawing.Point(569, 46);
            this.Label_Result.Name = "Label_Result";
            this.Label_Result.Size = new System.Drawing.Size(174, 50);
            this.Label_Result.TabIndex = 68;
            this.Label_Result.Text = "准备过站";
            // 
            // Label_Message
            // 
            this.Label_Message.AutoSize = true;
            this.Label_Message.Enabled = false;
            this.Label_Message.Font = new System.Drawing.Font("微软雅黑", 22.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label_Message.ForeColor = System.Drawing.Color.Black;
            this.Label_Message.Location = new System.Drawing.Point(15, 46);
            this.Label_Message.Name = "Label_Message";
            this.Label_Message.Size = new System.Drawing.Size(420, 50);
            this.Label_Message.TabIndex = 71;
            this.Label_Message.Text = "———暂无消息———";
            this.Label_Message.Visible = false;
            // 
            // button1
            // 
            this.button1.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button1.Font = new System.Drawing.Font("微软雅黑", 13.8F);
            this.button1.Location = new System.Drawing.Point(33, 129);
            this.button1.Name = "button1";
            this.button1.Size = new System.Drawing.Size(57, 221);
            this.button1.TabIndex = 73;
            this.button1.Text = "配\r\n置 一";
            this.button1.UseVisualStyleBackColor = true;
            this.button1.Click += new System.EventHandler(this.button1_Click);
            // 
            // TextBox_Line
            // 
            this.TextBox_Line.Font = new System.Drawing.Font("微软雅黑", 13.8F);
            this.TextBox_Line.Location = new System.Drawing.Point(202, 171);
            this.TextBox_Line.Name = "TextBox_Line";
            this.TextBox_Line.Size = new System.Drawing.Size(201, 38);
            this.TextBox_Line.TabIndex = 74;
            this.TextBox_Line.Text = "Temp";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(104, 220);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(86, 31);
            this.label1.TabIndex = 75;
            this.label1.Text = "站别：";
            // 
            // TextBox_StageCode
            // 
            this.TextBox_StageCode.Font = new System.Drawing.Font("微软雅黑", 13.8F);
            this.TextBox_StageCode.Location = new System.Drawing.Point(202, 216);
            this.TextBox_StageCode.Name = "TextBox_StageCode";
            this.TextBox_StageCode.Size = new System.Drawing.Size(201, 38);
            this.TextBox_StageCode.TabIndex = 76;
            this.TextBox_StageCode.Text = "Temp";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(104, 267);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(86, 31);
            this.label3.TabIndex = 77;
            this.label3.Text = "站名：";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(104, 314);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(86, 31);
            this.label4.TabIndex = 78;
            this.label4.Text = "工号：";
            // 
            // TextBox_StationName
            // 
            this.TextBox_StationName.Font = new System.Drawing.Font("微软雅黑", 13.8F);
            this.TextBox_StationName.Location = new System.Drawing.Point(202, 261);
            this.TextBox_StationName.Name = "TextBox_StationName";
            this.TextBox_StationName.Size = new System.Drawing.Size(201, 38);
            this.TextBox_StationName.TabIndex = 79;
            this.TextBox_StationName.Text = "Temp";
            // 
            // TextBox_EmployeeID
            // 
            this.TextBox_EmployeeID.Font = new System.Drawing.Font("微软雅黑", 13.8F);
            this.TextBox_EmployeeID.Location = new System.Drawing.Point(202, 306);
            this.TextBox_EmployeeID.Name = "TextBox_EmployeeID";
            this.TextBox_EmployeeID.Size = new System.Drawing.Size(201, 38);
            this.TextBox_EmployeeID.TabIndex = 80;
            this.TextBox_EmployeeID.Text = "Temp";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Enabled = false;
            this.label13.Location = new System.Drawing.Point(50, 96);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(284, 23);
            this.label13.TabIndex = 98;
            this.label13.Text = "更新时间：2025年6月21日21:45:56";
            this.label13.Visible = false;
            // 
            // TextBox_Timer
            // 
            this.TextBox_Timer.Font = new System.Drawing.Font("微软雅黑", 13.8F);
            this.TextBox_Timer.Location = new System.Drawing.Point(202, 350);
            this.TextBox_Timer.Name = "TextBox_Timer";
            this.TextBox_Timer.Size = new System.Drawing.Size(201, 38);
            this.TextBox_Timer.TabIndex = 100;
            this.TextBox_Timer.Text = "Temp";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(104, 358);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(86, 31);
            this.label5.TabIndex = 99;
            this.label5.Text = "延迟：";
            // 
            // TB_Log
            // 
            this.TB_Log.BackColor = System.Drawing.SystemColors.Window;
            this.TB_Log.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.TB_Log.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.TB_Log.Location = new System.Drawing.Point(0, 392);
            this.TB_Log.Margin = new System.Windows.Forms.Padding(3, 1, 3, 1);
            this.TB_Log.Name = "TB_Log";
            this.TB_Log.ReadOnly = true;
            this.TB_Log.Size = new System.Drawing.Size(839, 268);
            this.TB_Log.TabIndex = 101;
            this.TB_Log.Text = "";
            // 
            // Label_Label2
            // 
            this.Label_Label2.AutoSize = true;
            this.Label_Label2.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Label_Label2.Location = new System.Drawing.Point(498, 126);
            this.Label_Label2.Name = "Label_Label2";
            this.Label_Label2.Size = new System.Drawing.Size(86, 31);
            this.Label_Label2.TabIndex = 64;
            this.Label_Label2.Text = "端口：";
            // 
            // TextBox_Label2
            // 
            this.TextBox_Label2.Font = new System.Drawing.Font("微软雅黑", 13.8F);
            this.TextBox_Label2.Location = new System.Drawing.Point(596, 126);
            this.TextBox_Label2.Name = "TextBox_Label2";
            this.TextBox_Label2.Size = new System.Drawing.Size(201, 38);
            this.TextBox_Label2.TabIndex = 65;
            this.TextBox_Label2.Text = "Temp";
            this.TextBox_Label2.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TextBox_Label_KeyPress);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label7.Location = new System.Drawing.Point(498, 173);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(86, 31);
            this.label7.TabIndex = 66;
            this.label7.Text = "线别：";
            // 
            // button2
            // 
            this.button2.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.button2.Font = new System.Drawing.Font("微软雅黑", 13.8F);
            this.button2.Location = new System.Drawing.Point(427, 129);
            this.button2.Name = "button2";
            this.button2.Size = new System.Drawing.Size(57, 221);
            this.button2.TabIndex = 73;
            this.button2.Text = "配\r\n置 二";
            this.button2.UseVisualStyleBackColor = true;
            this.button2.Click += new System.EventHandler(this.button2_Click);
            // 
            // TextBox_Line2
            // 
            this.TextBox_Line2.Font = new System.Drawing.Font("微软雅黑", 13.8F);
            this.TextBox_Line2.Location = new System.Drawing.Point(596, 171);
            this.TextBox_Line2.Name = "TextBox_Line2";
            this.TextBox_Line2.Size = new System.Drawing.Size(201, 38);
            this.TextBox_Line2.TabIndex = 74;
            this.TextBox_Line2.Text = "Temp";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label8.Location = new System.Drawing.Point(498, 220);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(86, 31);
            this.label8.TabIndex = 75;
            this.label8.Text = "站别：";
            // 
            // TextBox_StageCode2
            // 
            this.TextBox_StageCode2.Font = new System.Drawing.Font("微软雅黑", 13.8F);
            this.TextBox_StageCode2.Location = new System.Drawing.Point(596, 216);
            this.TextBox_StageCode2.Name = "TextBox_StageCode2";
            this.TextBox_StageCode2.Size = new System.Drawing.Size(201, 38);
            this.TextBox_StageCode2.TabIndex = 76;
            this.TextBox_StageCode2.Text = "Temp";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label9.Location = new System.Drawing.Point(498, 267);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(86, 31);
            this.label9.TabIndex = 77;
            this.label9.Text = "站名：";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label10.Location = new System.Drawing.Point(498, 314);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(86, 31);
            this.label10.TabIndex = 78;
            this.label10.Text = "工号：";
            // 
            // TextBox_StationName2
            // 
            this.TextBox_StationName2.Font = new System.Drawing.Font("微软雅黑", 13.8F);
            this.TextBox_StationName2.Location = new System.Drawing.Point(596, 261);
            this.TextBox_StationName2.Name = "TextBox_StationName2";
            this.TextBox_StationName2.Size = new System.Drawing.Size(201, 38);
            this.TextBox_StationName2.TabIndex = 79;
            this.TextBox_StationName2.Text = "Temp";
            // 
            // TextBox_EmployeeID2
            // 
            this.TextBox_EmployeeID2.Font = new System.Drawing.Font("微软雅黑", 13.8F);
            this.TextBox_EmployeeID2.Location = new System.Drawing.Point(596, 306);
            this.TextBox_EmployeeID2.Name = "TextBox_EmployeeID2";
            this.TextBox_EmployeeID2.Size = new System.Drawing.Size(201, 38);
            this.TextBox_EmployeeID2.TabIndex = 80;
            this.TextBox_EmployeeID2.Text = "Temp";
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("微软雅黑", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label11.Location = new System.Drawing.Point(498, 358);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(86, 31);
            this.label11.TabIndex = 99;
            this.label11.Text = "延迟：";
            // 
            // TextBox_Timer2
            // 
            this.TextBox_Timer2.Font = new System.Drawing.Font("微软雅黑", 13.8F);
            this.TextBox_Timer2.Location = new System.Drawing.Point(596, 350);
            this.TextBox_Timer2.Name = "TextBox_Timer2";
            this.TextBox_Timer2.Size = new System.Drawing.Size(201, 38);
            this.TextBox_Timer2.TabIndex = 100;
            this.TextBox_Timer2.Text = "Temp";
            // 
            // MainForm
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(839, 660);
            this.Controls.Add(this.TB_Log);
            this.Controls.Add(this.TextBox_Timer2);
            this.Controls.Add(this.TextBox_Timer);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.TextBox_EmployeeID2);
            this.Controls.Add(this.TextBox_EmployeeID);
            this.Controls.Add(this.TextBox_StationName2);
            this.Controls.Add(this.TextBox_StationName);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.TextBox_StageCode2);
            this.Controls.Add(this.TextBox_StageCode);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.TextBox_Line2);
            this.Controls.Add(this.TextBox_Line);
            this.Controls.Add(this.button2);
            this.Controls.Add(this.button1);
            this.Controls.Add(this.Label_Message);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.Label_Result);
            this.Controls.Add(this.TextBox_Label2);
            this.Controls.Add(this.Label_IT1);
            this.Controls.Add(this.Label_Label2);
            this.Controls.Add(this.TextBox_Label);
            this.Controls.Add(this.Label_Label);
            this.Font = new System.Drawing.Font("微软雅黑", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.Name = "MainForm";
            this.RectColor = System.Drawing.Color.DarkCyan;
            this.Text = "扫码过站";
            this.TitleColor = System.Drawing.Color.DarkCyan;
            this.ZoomScaleRect = new System.Drawing.Rectangle(19, 19, 1015, 469);
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.MainForm_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label Label_Label;

        private System.Windows.Forms.TextBox TextBox_Label;

        private System.Windows.Forms.Label Label_IT1;

        private System.Windows.Forms.Label Label_Result;

        private System.Windows.Forms.Label Label_Message;

        private System.Windows.Forms.Button button1;

        private System.Windows.Forms.TextBox TextBox_Line;

        private System.Windows.Forms.Label label1;

        private System.Windows.Forms.TextBox TextBox_StageCode;

        private System.Windows.Forms.Label label3;

        private System.Windows.Forms.Label label4;

        private System.Windows.Forms.TextBox TextBox_StationName;

        private System.Windows.Forms.TextBox TextBox_EmployeeID;

        private System.Windows.Forms.Label label13;

        private System.Windows.Forms.TextBox TextBox_Timer;

        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.RichTextBox TB_Log;
        private System.Windows.Forms.Label Label_Label2;
        private System.Windows.Forms.TextBox TextBox_Label2;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Button button2;
        private System.Windows.Forms.TextBox TextBox_Line2;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox TextBox_StageCode2;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox TextBox_StationName2;
        private System.Windows.Forms.TextBox TextBox_EmployeeID2;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox TextBox_Timer2;
    }
}