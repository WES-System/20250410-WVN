using Communication;
using HslCommunication.ModBus;
using log4net;
using log4net.Appender;
using log4net.Config;
using log4net.Layout;
using log4net.Repository;
using Models;
using Newtonsoft.Json;
using Sunny.UI;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using System.Xml;
using TcpServer;
using Tiering.Common;
using Tiering.ServiceReference;
using Tiering.View;
using XW.Framework.LoginSystem.Views;

namespace Tiering
{
    public partial class MainForm : UIForm
	{
        public MainForm()
        {
            InitializeComponent();
        }

		System.Timers.Timer DelayTimer1 { get; set; } //设置计时器，防止短时间内重复触发
		System.Timers.Timer DelayTimer2 { get; set; }
		System.Timers.Timer DelayTimer3 { get; set; }
		System.Timers.Timer DelayTimer4 { get; set; }
		System.Timers.Timer DelayTimer5 { get; set; }

		public const string pwd = "gONOhWjwLGCON3rrgxPhhA==";       //权限密码为“wistronweihu”


		//modbus系列变量
		public static string txtdz1 = "0";          //modbus地址
		public static string txtdz2 = "0";          //modbus地址
		public static string txtdata1 = "0";        //往modbus地址里要发送的数据
		public static string txtdata2 = "0";        //往modbus地址里要发送的数据
		public static string txtIP = "0";           //连接的modbus的IP
		public static string txtPort = "0";         //连接modbus的端口

		public static string txtvalue = "null";         //发送手臂寄存器值，1表示入库机台靠前的3个位置，5表示oob机台用靠前的3个位置

		public static string TVLocation1 = "null";         //写入架位信息
		public static string TVLocation2 = "null;";         //写入架位信息
		public static string TVLocation3 = "null";         //写入架位信息
		public static string TVLocation4 = "null";         //写入架位信息
		public static string TVLocation5 = "null";         //写入架位信息


		//private Tiering.zycWeb.WebService wb = new Tiering.zycWeb.WebService();
		private ServiceReference.WebServiceSoapClient soapClient = new ServiceReference.WebServiceSoapClient();
		//bool变量控制“控制AGV”“虚拟变量”“使用外箱检测结果”的是与否
		/// <summary>
		/// bool变量控制是否接收外箱值的影响
		/// </summary>
		public static bool isUserOutBoxInspectResult = false;                      //
		/// <summary>
		/// bool变量控制是否使用模拟数据
		/// </summary>
		public static bool isRobotTest = false;
		/// <summary>
		/// bool变量控制是否使用AGV发车
		/// </summary>
		public static bool isUseAGV = true;
		//AGV系列变量
		public static string statecode = "null";              //记录上一趟满车停止的位置所对应的空车起始位置，

		public static string model = "null";                      //任务模板1    自动发车
		public static string model2 = "null";                      //任务模板2   自动补货架

		public static string AA6 = "E01CPRK";         //手动发车前缀        手动发车
		public static string AA7 = "E01CPRK1";         //手动补空货架前缀    手动补货架
		public static string C01 = "C01";         //OOB发车前缀


		public static string start1 = "null";                      //1号台车地码
		public static string end1 = "null";                        //567架位满车任务终点
		public static string start2 = "null";                      //2号台车地码
		public static string end2 = "null";                        //8架位满车任务终点

		public static string start3 = "null";                      //3号台车地码
		public static string end3 = "null";                        //9架位满车任务终点

		public static string start4 = "null";                      //4号台车地码
		public static string endOOB = "null";                        //OOB架位满车任务终点
																	 //5号台车地码
		public static string start5 = "null";
		///<summary>
		/// 567架位空车任务起点
		///</summary>
		public static string kstart1 = "DW1";
		public static string kstart2 = "DW1";                       //8架位空车任务起点
		public static string kstart3 = "null";                        //9架位空车任务起点
		public static string kstart4 = "DW1";                      //OOB架位空车任务起点
		public static string kstart5 = "DW1";                      //stoin架位空车任务起点



		//public static int OKCount = 0;                    //计数器，记录ok的数量
		//public static int NGCount = 0;                    //计数器，记录NG的数量
		//public static int Count5679 = 0;                    //计数器，记录567架位的数量
		//public static int Count08K = 0;                    //计数器，记录08架位的数量
		//public static int Count08J = 0;                    //计数器，记录09架位的数量
		//public static int CountOOB = 0;                    //计数器，记录OOB架位的数量

		public static string ContinueTaskCode;                        //临时存储任务编号

		public static ILoggerRepository MackRepository = LogManager.CreateRepository(Guid.NewGuid().ToString());

        private static volatile ILog _LocalLogger;

        public static object LockLocalLogger = new object();

        private Common.TcpIpServer socketServeBarcode;

		private Common.TcpIpServer socketServeBarcode2;

		private static object Lock_SocketServeBarcode_ReceiveEventHandler = new object();
		private static object Lock_SocketServeBarcode_ReceiveEventHandler2 = new object();

		internal static ILog Logger
		{
			get
			{
				if (_LocalLogger == null)
				{
					lock (LockLocalLogger)
					{
						if (_LocalLogger == null)
						{
							ILoggerRepository mackRepository = MackRepository;
							FreeSqlDatabaseToLog4netXmlString freeSqlDatabaseToLog4netXmlString = new FreeSqlDatabaseToLog4netXmlString();
							Log4net_XmlMessage log4net_XmlMessage = freeSqlDatabaseToLog4netXmlString.CreatXMLString();
							string tempType = typeof(MainForm).Name;
							string currentAssemblyName = Assembly.GetEntryAssembly().GetName().Name;
							string result = freeSqlDatabaseToLog4netXmlString.InsertXMLString(ref log4net_XmlMessage, tempType, currentAssemblyName + "Log");
							XmlDocument log4netConfig = new XmlDocument();
							log4netConfig.LoadXml(result);
							XmlConfigurator.Configure(mackRepository, log4netConfig["log4net"]);
							_LocalLogger = LogManager.GetLogger(tempType);
						}
					}
				}
				return _LocalLogger;
			}
		}

		private static ModbusTcpNet busTcpClient = null;
		private List<string> SerialNumbers = new List<string>();

		private static int MovePointX
		{
			get;
			set;
		}

		private static int MovePointY
		{
			get;
			set;
		}

		protected override CreateParams CreateParams
		{
			get
			{
				CreateParams createParams = base.CreateParams;
				createParams.Style |= 131072;
				return createParams;
			}
		}

		private static Action<string, string> SetConfig
		{
			get;
			set;
		}

		private static Func<ConcurrentDictionary<string, string>> GetConfig
		{
			get;
			set;
		}

		private ConcurrentDictionary<string, string> DicConfigMessage
		{
			get;
			set;
		}

		private static XMLFile1 MyXMLFile1
		{
			get;
			set;
		}

		SocketTcpClient SocketCom { get; set; }

		private void Form1_Load(object sender, EventArgs e)
		{
			Logger.Info((object)"");
			InitLog();
			InitConfigFiles();
			InitTextBox();
			InitSocket();

			//InitMovePoint();
		}

		private void InitTextBox()
		{
			if (DicConfigMessage.TryGetValue("TextBox_Label", out string value0))
			{
				TextBox_Label.Text = value0;
			}
			if (DicConfigMessage.TryGetValue("TextBox_Line", out string value1))
			{
				TextBox_Line.Text = value1;
			}
			if (DicConfigMessage.TryGetValue("TextBox_StageCode", out string value2))
			{
				TextBox_StageCode.Text = value2;
			}
			if (DicConfigMessage.TryGetValue("TextBox_StationName", out string value3))
			{
				TextBox_StationName.Text = value3;
			}
			if (DicConfigMessage.TryGetValue("TextBox_EmployeeID", out string value4))
			{
				TextBox_EmployeeID.Text = value4;
			}
			if (DicConfigMessage.TryGetValue("TextBox_Timer", out string value5))
			{
				TextBox_Timer.Text = value5;
			}
			if (DicConfigMessage.TryGetValue("TextBox_Label2", out string value6))
			{
				TextBox_Label2.Text = value6;
			}
			if (DicConfigMessage.TryGetValue("TextBox_Line2", out string value7))
			{
				TextBox_Line2.Text = value7;
			}
			if (DicConfigMessage.TryGetValue("TextBox_StageCode2", out string value8))
			{
				TextBox_StageCode2.Text = value8;
			}
			if (DicConfigMessage.TryGetValue("TextBox_StationName2", out string value9))
			{
				TextBox_StationName2.Text = value9;
			}
			if (DicConfigMessage.TryGetValue("TextBox_EmployeeID2", out string value10))
			{
				TextBox_EmployeeID2.Text = value10;
			}
			if (DicConfigMessage.TryGetValue("TextBox_Timer2", out string value11))
			{
				TextBox_Timer2.Text = value11;
			}
			if (Label_Label.Enabled)
			{
				TextBox_Label.Enabled = false;
				TextBox_Line.Enabled = false;
				TextBox_StageCode.Enabled = false;
				TextBox_StationName.Enabled = false;
				TextBox_EmployeeID.Enabled = false;
				TextBox_Timer.Enabled = false;
			}
			if (Label_Label2.Enabled)
			{
				TextBox_Label2.Enabled = false;
				TextBox_Line2.Enabled = false;
				TextBox_StageCode2.Enabled = false;
				TextBox_StationName2.Enabled = false;
				TextBox_EmployeeID2.Enabled = false;
				TextBox_Timer2.Enabled = false;
			}
		}

		private void InitConfigFiles()
		{
			DicConfigMessage = new ConcurrentDictionary<string, string>();
			MyXMLFile1 = XMLFile1.GetInstance();
			string currentAssemblyName = Assembly.GetEntryAssembly().GetName().Name;
			MyXMLFile1.Init(currentAssemblyName, "Configure");
			SetConfig = (Action<string, string>)Delegate.Combine(SetConfig, (Action<string, string>)delegate (string xKey, string xValue)
			{
				MyXMLFile1.UpdateXML(xKey, xValue);
				DicConfigMessage = MyXMLFile1.GetXML();
			});
			GetConfig = (Func<ConcurrentDictionary<string, string>>)Delegate.Combine(GetConfig, (Func<ConcurrentDictionary<string, string>>)delegate
			{
				DicConfigMessage = MyXMLFile1.GetXML();
				return DicConfigMessage;
			});
			GetConfig();
		}

		private void SocketClientInit()
		{
			//实例化传参
			SocketCom = new SocketTcpClient("10.60.209.53", Convert.ToInt32(8188));//服务器ip10.60.209.53 
																				   //SocketCom = new SocketTcpClient("10.60.140.120", Convert.ToInt32(8188));//本机ip 10.60.140.120
																				   //订阅Socket通讯链接状态事件
			SocketCom.ConnectedEvent += SocketCom_ConnectedEvent;
			//订阅Socket通讯接收状态事件：
			SocketCom.ReceiveEvent += SocketCom_ReceiveEvent;
			SocketCom.LoggerEvent += (arg1, arg2) => { Logger.Info(arg2); };
			SocketCom.ErrorEvent += (arg1, arg2) => { Logger.Info(arg2); };
		}
		private void SocketCom_ConnectedEvent(SocketTcpClient arg1, SocketTcpClient.ConnectedEventArgs arg2)
		{
			Logger.Info($"中转服务器连接成功");
		}

		private void SocketCom_ReceiveEvent(SocketTcpClient arg1, SocketTcpClient.ReceiveEventArgs arg2)
		{

			kstart1 = arg1.CutOutStr(arg2.Message, "#", "#");//  接收信息 减去首尾字符   
			Logger.Info($"接收到地码起点" + kstart1);
			if (string.IsNullOrEmpty(kstart1))//字符串为空，或者不为地码信息无效字符
			{
				Logger?.Error($"传入格式为空，{kstart1 }非地码信息！");
				kstart1 = "DW1";
				return;
			}

			kstart2 = kstart1;
			kstart3 = kstart1;

		}

		private void InitLog()
		{
			//配置日志在界面进行输出
			var logPattern = "%d{yyyy-MM-dd HH:mm:ss} --%-5p: %m%n";
			var textBox_logAppender = new TextBoxBaseAppender("MainForm")
			{
				TextBox = TB_Log,//注释后 就只有文件log  
				Layout = new PatternLayout(logPattern)
			};
			//相当于root标签下的   <appender-ref ref="LogFile" />  

			log4net.Config.BasicConfigurator.Configure(textBox_logAppender);

		}

		private void InitMovePoint()
		{
			base.MouseDown += FrmLogin_MouseDown;
			base.MouseMove += FrmLogin_MouseMove;
		}

		private void FrmLogin_MouseMove(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				base.Location = new Point(base.Location.X + (e.X - MovePointX), base.Location.Y + (e.Y - MovePointY));
			}
		}

		private void FrmLogin_MouseDown(object sender, MouseEventArgs e)
		{
			if (e.Button == MouseButtons.Left)
			{
				MovePointX = e.X;
				MovePointY = e.Y;
			}
		}

		private void InitSocket()
		{
			if (DicConfigMessage.TryGetValue("TextBox_Label", out string value0))
			{
				if (value0 != null)
				{
					int socketServeBarcodePort = Convert.ToInt32(value0);
					Logger.Info((object)$"打开服务器端口{socketServeBarcodePort}");
					socketServeBarcode = new Common.TcpIpServer(Convert.ToInt32(socketServeBarcodePort));
					socketServeBarcode.ConnectEventHandler += SocketServeBarcode_ConnectEventHandler;
					socketServeBarcode.DisconnectEventHandler += SocketServeBarcode_DisconnectEventHandler;
					socketServeBarcode.ReceiveEventHandler += SocketServeBarcode_ReceiveEventHandler;
					socketServeBarcode.Start();
				}
			}
			else
			{
				Logger.Info((object)"打开Socket服务为空");
			}

			if (DicConfigMessage.TryGetValue("TextBox_Label2", out string value1))
			{
				if (value1 != null)
				{
					int socketServeBarcodePort2 = Convert.ToInt32(value1);
					Logger.Info((object)$"打开服务器端口{socketServeBarcodePort2}");
					socketServeBarcode2 = new Common.TcpIpServer(Convert.ToInt32(socketServeBarcodePort2));
					socketServeBarcode2.ConnectEventHandler += SocketServeBarcode_ConnectEventHandler2;
					socketServeBarcode2.DisconnectEventHandler += SocketServeBarcode_DisconnectEventHandler2;
					socketServeBarcode2.ReceiveEventHandler += SocketServeBarcode_ReceiveEventHandler2;
					socketServeBarcode2.Start();
				}
			}
			else
			{
				Logger.Info((object)"打开Socket服务为空");
			}
		}

		private void SocketServeBarcode_ReceiveEventHandler(Common.TcpIpServer arg1, RemoteClients arg2)
		{
			lock (Lock_SocketServeBarcode_ReceiveEventHandler)
			{
				try
				{
					string[] array = arg2.RemoteMsg.Split(default(char));
					string temp = string.Empty;
					string[] array2 = array;
					foreach (string item in array2)
					{
						temp += item;
					}
					Logger.Info((object)("配置一.IP" + arg2.RemoteIP + "收到消息" + temp));
					Invoke((Action<string>)delegate (string x)
					{
						Label_Message.Text = x;
					}, temp);
					Invoke((Action<string>)delegate (string x)
					{
						Label_Result.Text = x;
						Label_Result.ForeColor = Color.Black;
					}, "准备过站");
					int tempInt = Convert.ToInt32(TextBox_Timer.Text);
					if (tempInt != 0)
					{
						Logger.Info((object)$"延时{tempInt}秒——开始");
						Thread.Sleep(tempInt * 1000);
						Logger.Info((object)$"延时{tempInt}秒——结束");
					}
					MessageInfo(temp);
				}
				catch (Exception ex)
				{
					Logger.Error((object)$"发送报警{ex}");
				}
			}
		}

		private void SocketServeBarcode_ReceiveEventHandler2(Common.TcpIpServer arg1, RemoteClients arg2)
		{
			lock (Lock_SocketServeBarcode_ReceiveEventHandler2)
			{
				try
				{
					string[] array = arg2.RemoteMsg.Split(default(char));
					string temp = string.Empty;
					string[] array2 = array;
					foreach (string item in array2)
					{
						temp += item;
					}
					Logger.Info((object)("配置二.IP" + arg2.RemoteIP + "收到消息" + temp));
					Invoke((Action<string>)delegate (string x)
					{
						Label_Message.Text = x;
					}, temp);
					Invoke((Action<string>)delegate (string x)
					{
						Label_Result.Text = x;
						Label_Result.ForeColor = Color.Black;
					}, "准备过站");
					int tempInt = Convert.ToInt32(TextBox_Timer.Text);
					if (tempInt != 0)
					{
						Logger.Info((object)$"延时{tempInt}秒——开始");
						Thread.Sleep(tempInt * 1000);
						Logger.Info((object)$"延时{tempInt}秒——结束");
					}
					MessageInfo(temp);
				}
				catch (Exception ex)
				{
					Logger.Error((object)$"发送报警{ex}");
				}
			}
		}


		private void button17_Click(object sender, EventArgs e)
		{//手动补3号货架
			Login_Form login = new Login_Form();
			DialogResult result = login.ShowDialog();
			if (result == DialogResult.OK)
			{
				SocketCom.SendData("#duqu#");//查询可用的台车位置
				Logger.Info($"查询可用的空台车地码位置");
				Thread.Sleep(3000);
				//    string[] backCode = new string[]
				//{
				//       statecode,
				//        start3,
				//}; backCode[0] = kstart3;
				List<TaskLocation> backCode = new List<TaskLocation>
						{
							new TaskLocation { seq = 0, type = Global.TYPE, code = kstart3 },
							new TaskLocation { seq = 1, type = Global.TYPE, code = start3 }
						};
				//CreateTask(start1 + "SB2", AA7, backCode, 3, "x");
				Logger.Error($"手动补3号货架");
				//DelayTimer2.Start();
			}
			else if (result == DialogResult.No)
			{
				MessageBox.Show("密码错误！");
			}
		}
		private void button4_Click(object sender, EventArgs e)
		{//4号发车
			Login_Form login = new Login_Form();
			DialogResult result = login.ShowDialog();
			if (result == DialogResult.OK)
			{

			}
			else if (result == DialogResult.No)
			{
				MessageBox.Show("密码错误！");
			}
		}

		private void button5_Click(object sender, EventArgs e)
		{//5号发车
			Login_Form login = new Login_Form();
			DialogResult result = login.ShowDialog();
			if (result == DialogResult.OK)
			{


			}
			else if (result == DialogResult.No)
			{
				MessageBox.Show("密码错误！");
			}
		}

		private void Clear_Click(object sender, EventArgs e)
		{
			//清空所有计数
			//produceSN.Clear();
			//usableCodes.Clear();
			SerialNumbers.Clear();
			//outBoxInspectResults.Clear();
			TB_Log.Text = null;
			//AGVTextBox.Text = null;
			//listBox_Codes.BeginInvoke(new MethodInvoker(delegate { listBox_Codes.Items.Clear(); }));
			//listBox_OutBoxResult.BeginInvoke(new MethodInvoker(delegate { listBox_OutBoxResult.Items.Clear(); }));
			//  listBox_UsableCodes.Items.Clear();
			Logger.Warn("数据已清空");

		}

		private void Connect_Click(object sender, EventArgs e)
		{
			//手动连接modbus
			//connect_modbus();
		}

		private void disconnect_Click(object sender, EventArgs e)
		{
			//手动关闭modbus
			//disconnect_modbus();
		}
		private void Setting_Click(object sender, EventArgs e)
		{
			LoginForm dl = new LoginForm();
			// Login_Form login = new Login_Form();
			DialogResult result = dl.ShowDialog();
			if (result == DialogResult.OK)
			{
				setting set = new setting();
				set.ShowDialog();
			}
			else if (result == DialogResult.No)
			{
				MessageBox.Show("密码错误！");
			}
		}

		private void help_Click(object sender, EventArgs e)
		{
			Help helpc = new Help();
			helpc.ShowDialog();
		}
		bool agv_dispatch = true;
		private void AGV_dispatch_Click(object sender, EventArgs e)
		{
			Login_Form login = new Login_Form();
			DialogResult result = login.ShowDialog();
			if (result == DialogResult.OK)
			{
				if (agv_dispatch)
				{
					//this.AGV_dispatch_.BackColor = Color.Gray;
					//this.AGV_dispatch_.Text = "启用AGV";
					isUseAGV = false;
					Logger.Warn("屏蔽AGV，不对AGV RCS2000请求发车，不进行发车");
					agv_dispatch = false;
				}
				else
				{
					//this.AGV_dispatch_.BackColor = Color.Green;
					//this.AGV_dispatch_.Text = "关闭AGV";
					isUseAGV = true;
					Logger.Warn("调用真实AGV，请予配置文件中检查模板信息");

					agv_dispatch = true;
				}
			}
			else if (result == DialogResult.No)
			{
				MessageBox.Show("密码错误！");
			}
		}
		bool mock_data = false;
		private void Mock_data_Click(object sender, EventArgs e)
		{
			Login_Form login = new Login_Form();
			DialogResult result = login.ShowDialog();
			if (result == DialogResult.OK)
			{
				if (mock_data)
				{
					//this.Mock_data_.BackColor = Color.Gray;
					//this.Mock_data_.Text = "启用手臂模拟";
					isRobotTest = false;
					Logger.Warn("进行真实机台判断：");

					mock_data = false;
				}
				else
				{
					//this.Mock_data_.BackColor = Color.Green;
					//this.Mock_data_.Text = "关闭手臂模拟";
					isRobotTest = true;
					Logger.Warn("使用模拟数据中：");

					mock_data = true;
				}
			}
			else if (result == DialogResult.No)
			{
				MessageBox.Show("密码错误！");
			}
		}
		bool test_results = false;
		private void Test_results_Click(object sender, EventArgs e)
		{
			LoginForm loginForm = new LoginForm();
			//Login_Form login = new Login_Form();
			// DialogResult result = login.ShowDialog();
			DialogResult result = loginForm.ShowDialog();
			if (result == DialogResult.OK)
			{
				if (test_results)
				{
					//this.Test_results_.BackColor = Color.Gray;
					//this.Test_results_.Text = "启用外箱检测";
					isUserOutBoxInspectResult = false;
					Logger.Warn("外箱检测结果不计入判断：");
					test_results = false;
				}
				else
				{
					//this.Test_results_.BackColor = Color.Green;
					//this.Test_results_.Text = "关闭外箱检测";
					isUserOutBoxInspectResult = true;
					//produceSN.Clear();
					//listBox_Codes.Items.Clear();
					//usableCodes.Clear();
					// listBox_UsableCodes.Items.Clear();
					//outBoxInspectResults.Clear();
					Logger.Warn("接收外箱检测的结果并进行判断--");
					test_results = true;
				}
			}
			else if (result == DialogResult.No)
			{
				MessageBox.Show("密码错误！");
			}
		}


		private void MessageInfo(string message)
		{
			WebServiceSoapClient webServiceSoapClient = new WebServiceSoapClient();
			CompleteRequest completeRequest = new CompleteRequest
			{
				UnitSerialNumber = message,
				Line = TextBox_Line.Text,
				StageCode = TextBox_StageCode.Text,
				StationName = TextBox_StationName.Text,
				EmployeeID = TextBox_EmployeeID.Text,
				Pass = true
			};
			Logger.Info((object)("请求内容绘制：" + JsonConvert.SerializeObject((object)completeRequest)));
			CompleteResponse completeResponse = ((WebServiceSoap)webServiceSoapClient).Complete(completeRequest);
			if (completeResponse.CompleteResult == "OK")
			{
				Logger.Info((object)(message + " 过站成功！！！" + completeResponse.CompleteResult));
				Invoke((Action<string>)delegate (string x)
				{
					Label_Result.Text = x;
					Label_Result.ForeColor = Color.Green;
				}, "过站成功");
			}
			else
			{
				Logger.Info((object)(message + " 过站失败！！！" + completeResponse.CompleteResult));
				Invoke((Action<string>)delegate (string x)
				{
					Label_Result.Text = x;
					Label_Result.ForeColor = Color.Red;
				}, "过站失败");
			}
		}

		private void SocketServeBarcode_DisconnectEventHandler(RemoteClients obj)
		{
			Logger.Info((object)$"配置一远端断开IP：{obj.RemoteIP}，prot：{obj.RemotePort}");
		}

		private void SocketServeBarcode_ConnectEventHandler(RemoteClients obj)
		{
			Logger.Info((object)$"配置一远端连入IP：{obj.RemoteIP}，prot：{obj.RemotePort}");
		}

		private void SocketServeBarcode_DisconnectEventHandler2(RemoteClients obj)
		{
			Logger.Info((object)$"配置二远端断开IP：{obj.RemoteIP}，prot：{obj.RemotePort}");
		}

		private void SocketServeBarcode_ConnectEventHandler2(RemoteClients obj)
		{
			Logger.Info((object)$"配置二远端连入IP：{obj.RemoteIP}，prot：{obj.RemotePort}");
		}

		private void Button_Minimize_Click(object sender, EventArgs e)
		{
			base.WindowState = FormWindowState.Minimized;
		}

		private void Button__Close_Click(object sender, EventArgs e)
		{
			if (MessageBox.Show("是否关闭当前程序：" + Assembly.GetExecutingAssembly().GetName().Name, "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) == DialogResult.OK)
			{
				Close();
			}
		}

		private void button1_Click(object sender, EventArgs e)
		{
			if (TextBox_Label.Enabled)
			{
				TextBox_Label.Enabled = false;
				TextBox_Line.Enabled = false;
				TextBox_StageCode.Enabled = false;
				TextBox_StationName.Enabled = false;
				TextBox_EmployeeID.Enabled = false;
				TextBox_Timer.Enabled = false;
				SetConfig("TextBox_Label", TextBox_Label.Text);
				SetConfig("TextBox_Line", TextBox_Line.Text);
				SetConfig("TextBox_StageCode", TextBox_StageCode.Text);
				SetConfig("TextBox_StationName", TextBox_StationName.Text);
				SetConfig("TextBox_EmployeeID", TextBox_EmployeeID.Text);
				SetConfig("TextBox_Timer", TextBox_Timer.Text);
			}
			else
			{
				LoginForm login = new LoginForm();
				DialogResult result = login.ShowDialog();
				if (result == DialogResult.OK)
				{
					TextBox_Label.Enabled = true;
					TextBox_Line.Enabled = true;
					TextBox_StageCode.Enabled = true;
					TextBox_StationName.Enabled = true;
					TextBox_EmployeeID.Enabled = true;
					TextBox_Timer.Enabled = true;
				}
				else if (result == DialogResult.No)
				{
					MessageBox.Show("密码错误！");
				}
			}

		}

		private void TextBox_Label_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				button1_Click(null, null);
			}
		}

		private void TextBox_IT1_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				button1_Click(null, null);
			}
		}

		private void TextBox_IT2_KeyPress(object sender, KeyPressEventArgs e)
		{
			if (e.KeyChar == '\r')
			{
				button1_Click(null, null);
			}
		}

        private void button2_Click(object sender, EventArgs e)
        {
			if (TextBox_Label2.Enabled)
			{
				TextBox_Label2.Enabled = false;
				TextBox_Line2.Enabled = false;
				TextBox_StageCode2.Enabled = false;
				TextBox_StationName2.Enabled = false;
				TextBox_EmployeeID2.Enabled = false;
				TextBox_Timer2.Enabled = false;
				SetConfig("TextBox_Label2", TextBox_Label2.Text);
				SetConfig("TextBox_Line2", TextBox_Line2.Text);
				SetConfig("TextBox_StageCode2", TextBox_StageCode2.Text);
				SetConfig("TextBox_StationName2", TextBox_StationName2.Text);
				SetConfig("TextBox_EmployeeID2", TextBox_EmployeeID2.Text);
				SetConfig("TextBox_Timer2", TextBox_Timer2.Text);
			}
			else
			{
				LoginForm login = new LoginForm();
				DialogResult result = login.ShowDialog();
				if (result == DialogResult.OK)
				{
					TextBox_Label2.Enabled = true;
					TextBox_Line2.Enabled = true;
					TextBox_StageCode2.Enabled = true;
					TextBox_StationName2.Enabled = true;
					TextBox_EmployeeID2.Enabled = true;
					TextBox_Timer2.Enabled = true;
				}
				else if (result == DialogResult.No)
				{
					MessageBox.Show("密码错误！");
				}

			}

		}

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
			if (MessageBox.Show("确认退出程序吗？", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
			{
				e.Cancel = false;
				Logger.Info("关闭软件！");
				Environment.Exit(0);//彻底关闭所有进程
			}
			else
			{
				e.Cancel = true;
			}
		}
    }
}
