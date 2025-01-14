
using System;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;

namespace Communication
{
    // TcpSocket,建议使用Client部分，通讯由实例化此类建立：
    ////建立静态字段保存
    //SocketTcpClient SocketCom { get; set; }
    ////实例化传参
    //SocketCom = new SocketTcpClient("10.60.209.53", Convert.ToInt32(8888));
    ////订阅Socket通讯链接状态事件
    //SocketCom.ConnectedEvent += SocketCom_ConnectedEvent;
    ////订阅Socket通讯接收状态事件：
    //SocketCom.ReceiveEvent += SocketCom_ReceiveEvent;

    /// <summary>
    /// SocketTcpClient类
    /// </summary>
    public class SocketTcpClient : IDisposable
    {
        #region 私有属性
        /// <summary>
        /// Socket对象
        /// </summary>
        Socket MySocket { get; set; }
        /// <summary>
        /// IPEndPoint对象
        /// </summary>
        IPEndPoint MyIpEndPoint { get; set; }
        /// <summary>
        /// 连接线程
        /// </summary>
        Thread ConnectThread { get; set; }
        /// <summary>
        /// 接收线程
        /// </summary>
        Thread ReceiveThread { get; set; }
        /// <summary>
        /// 线程循环标签
        /// </summary>
        bool ThreadStopFlg { get; set; }
        /// <summary>
        /// 连接结果
        /// </summary>
        public bool ConnectedResult { get; set; }
        #endregion

        #region 公开属性
        /// <summary>
        /// 连接状态
        /// </summary>
        public bool ConnectStatus { get { return ConnectedResult; } }
        #endregion

        #region 事件
        /// <summary>
        /// 连接事件
        /// </summary>
        public event Action<SocketTcpClient, ConnectedEventArgs> ConnectedEvent;
        /// <summary>
        /// 接收事件
        /// </summary>
        public event Action<SocketTcpClient, ReceiveEventArgs> ReceiveEvent;
        /// <summary>
        /// Log事件
        /// </summary>
        public event Action<SocketTcpClient, string> LoggerEvent;
        /// <summary>
        /// 警告事件
        /// </summary>
        public event Action<SocketTcpClient, Exception> ErrorEvent;
        #endregion

        #region 嵌套类：用于事件参数储存
        public class ConnectedEventArgs : EventArgs
        {
            public bool Connected { get; private set; }
            public IPEndPoint IpEndPoint { get; private set; }
            public ConnectedEventArgs(bool contResult, IPEndPoint iPEndPoint)
            {
                Connected = contResult;
                IpEndPoint = iPEndPoint;

            }

        }
        public class ReceiveEventArgs : EventArgs
        {
            public string Message { get; private set; }
            public IPEndPoint IpEndPoint { get; private set; }
            public ReceiveEventArgs(string msg, IPEndPoint iPEndPoint)
            {
                Message = msg;
                IpEndPoint = iPEndPoint;
            }
        }
        #endregion

        #region 构造函数
        /// <summary>
        /// 构造函数
        /// </summary>
        /// <param name="ip"></param>
        /// <param name="port"></param>
        public SocketTcpClient(string ip, int port)
        {
            MyIpEndPoint = new IPEndPoint(IPAddress.Parse(ip), Convert.ToInt32(port));
            InitConnect();
            InitReceive();
         
        }
        #endregion

        #region 私有方法
        /// <summary>
        /// 初始化连接线程
        /// </summary>
        void InitConnect()
        {
            ThreadStopFlg = true;
            MySocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            ConnectThread = new Thread(Connect);
            while (ConnectThread.ThreadState == ThreadState.Stopped)
            {
                Thread.Sleep(10);
            }
            ConnectThread.SetApartmentState(ApartmentState.MTA);
            ConnectThread.IsBackground = true;
            ConnectThread.Start();

        }
        /// <summary>
        /// 初始化接收线程
        /// </summary>
        void InitReceive()
        {
            ReceiveThread = null;
            ReceiveThread = new Thread(ReceiveData);
            while (ReceiveThread.ThreadState == ThreadState.Stopped)
            {
                Thread.Sleep(10);
            }
            ReceiveThread.SetApartmentState(ApartmentState.MTA);
            ReceiveThread.IsBackground = true;
            ReceiveThread.Start();

        }
        /// <summary>
        /// 连接线程
        /// </summary>
        void Connect()
        {
            while (ThreadStopFlg)
            {
                try
                {
                    Thread.Sleep(500);
                    MySocket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
                    MySocket.Connect(MyIpEndPoint);
                    ConnectedResult = true;
                    ConnectedEventArgs e = new ConnectedEventArgs(true, MyIpEndPoint);
                    ConnectedEvent?.Invoke(this, e);
                    break;
                }
                catch (Exception)
                {
                    LoggerEvent?.Invoke(this, "无法连接到" + MyIpEndPoint.ToString());
                    ConnectedResult = false;
                }
            }

        }
        /// <summary>
        /// 接收线程
        /// </summary>
        void ReceiveData()
        {
            while (ThreadStopFlg)
            {
                Thread.Sleep(500);
                if (MySocket != null && MySocket.Connected)
                {
                    try
                    {
                        byte[] TempByte = new byte[1024];
                        if (MySocket.Receive(TempByte, TempByte.Length, SocketFlags.None) == 0)
                        {
                            MySocket.Send(Encoding.ASCII.GetBytes(" "));
                        }
                        else
                        {
                            string RecMsg = Encoding.ASCII.GetString(TempByte, 0, TempByte.Length);
                            ReceiveEventArgs e = new ReceiveEventArgs(RecMsg, MyIpEndPoint);
                            ReceiveEvent?.Invoke(this, e);
                        }
                    }
                    catch (Exception ex)
                    {
                        LoggerEvent?.Invoke(this, "SocketClient通讯失败" + ex.ToString());
                        RestartSocket();
                    }
                }
            }
        }
        /// <summary>
        /// 重连方法
        /// </summary>
        void RestartSocket()
        {
            ConnectedEventArgs e = new ConnectedEventArgs(false, MyIpEndPoint);
            ConnectedEvent?.Invoke(this, e);
            MySocket?.Close();
            MySocket = null;
            ThreadStopFlg = false;
            GC.Collect();
            while (ConnectThread?.ThreadState != ThreadState.Stopped)
            {
                Thread.Sleep(10);
            }
            ConnectThread = null;
            InitConnect();
            InitReceive();
        }
        #endregion

        #region 公开方法
        /// <summary>
        /// Socket发送指令
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public void SendData(string data)
        {
            if (MySocket != null && MySocket.Connected)
            {
                try
                {
                    byte[] buffer = Encoding.ASCII.GetBytes(data);
                    MySocket.Send(buffer, buffer.Length, SocketFlags.None);
                    LoggerEvent?.Invoke(this, $"发送数据：{data};发送目的地{MySocket.RemoteEndPoint}");
                }
                catch (Exception ex)
                {
                    LoggerEvent?.Invoke(this, "发送数据失败:" + ex.ToString());
                }
            }
            else
            {
                LoggerEvent?.Invoke(this, "发送数据失败,Socket未连接到远端服务器");
            }
        }
        /// <summary>
        /// 关闭Socket
        /// </summary>
        public void Dispose()
        {
            ConnectThread.Abort();
            ReceiveThread.Abort();
            if (MySocket != null)
            {
                if (MySocket.Connected)
                {
                    MySocket.Shutdown(SocketShutdown.Both);
                }
                MySocket.Close();
                MySocket.Dispose();
                MySocket = null;
            }
            GC.Collect();
        }
        /// <summary>
        /// 正则  表达式，截取两个字符串中间的字符串
        /// </summary>
        /// <param name="source">目标字符串</param>
        /// <param name="startStr">起始字符串</param>
        /// <param name="endStr">结束字符串</param>
        /// <returns>截取的结果</returns>
        public string CutOutStr(string source, string startStr = "#", string endStr = "#")
        {
            try
            {
                Regex rg;
               // if (endStr.Equals("#")&& startStr.Equals("#"))  //提取特定字符串开头与结尾之间的内容
                                  
                //{
                   
                    rg = new Regex("(?<=(" + startStr + "))[.\\s\\S]*?(?=(" + endStr + "))");
              //  }
                return rg.Match(source).Value;

            }
            catch (Exception ex)
            {
                return "";
            }

        }
        #endregion

    }
}
