using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using TcpServer;

namespace TcpServer
{
    public class LocalEndclient
    {
        public string IP = null;
        public int Port = 0;
        public bool IsConnect;
        public Socket mSocket = null;
        public string ReceiveMsg = null;
        public bool ReceiveFlag = true;
    }
    public class TcpIpServer : CommucationBase, IDisposable
    {
        #region 事件
        // public delegate void Receive(TcpIpServer sever, LocalEndclient oo);
        public event Action<TcpIpServer, LocalEndclient> ReceiveEventHandler;//接收信息事件

        // public delegate void connect(LocalEndclient oo);
        public event Action<LocalEndclient> ConnectEventHandler;//客户端连接事件

        //public delegate void disconnect(LocalEndclient oo);
        public event Action<LocalEndclient> DisconnectEventHandler;//客户端断开事件


        #endregion

        List<LocalEndclient> _localEndclients;//远端客户端列表        
        volatile bool _listening = true;
        Socket server;
        private Encoding _encoding;
        public List<LocalEndclient> LocalEndclients
        {
            get { return _localEndclients; }
        }
        public TcpIpServer(int _port,Encoding encoding)
        {
            this._port = _port;
            this._encoding = encoding;
            _localEndclients = new List<LocalEndclient>();
            Task t1 = Task.Run(new Action(() => { MySocket(); }));
        }
        public override int SendString(string Msg, Socket oo)
        {
            try
            {
                byte[] buffer = Encoding.Unicode.GetBytes(Msg);
                SendData(buffer, oo);
                return 0;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        #region 私有方法
        /// 创建连接的方法
        private void MySocket()
        {
            //1.创建一个用于监听连接的Socket对象；
            server = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP);
            //2.用指定的端口号和服务器的Ip建立一个EndPoint对象；
            IPAddress iP = IPAddress.Parse("0.0.0.0");
            IPEndPoint endPoint = new IPEndPoint(iP, _port);
            //3.用Socket对象的Bind()方法绑定EndPoint；
            server.Bind(endPoint);
            //4.用Socket对象的Listen()方法开始监听；
            //同一时刻内允许同时加入链接的最大数量
            server.Listen(999999999);
            //5.接收到客户端的连接，用Socket对象的Accept()方法创建一个新的用于和客户端进行通信的Socket对象；
            while (_listening)
            {
                Socket connectClient;
                //接受接入的一个客户端
                try
                {
                    connectClient = server.Accept();
                    if (connectClient != null)
                    {
                        string[] IPAndPort = connectClient.RemoteEndPoint.ToString().Split(':');
                        LocalEndclient m = new LocalEndclient()
                        {
                            IP = IPAndPort[0],
                            Port = int.Parse(IPAndPort[1]),
                            IsConnect = true,
                            mSocket = connectClient
                        };
                        //创建的新的对应的Socket和客户端Socket进行通信
                        Task.Run(new Action(() => { ReceiveData(m); }));
                        _localEndclients.Add(m);
                        ConnectEventHandler?.Invoke(m);
                    }
                }
                catch (Exception)
                {
                }
                Thread.Sleep(50);
            }
        }
        /// <summary>
        /// 发送数据
        /// </summary>
        /// <param name="socket"></param>
        /// <param name="data"></param>
        private void SendData(byte[] data, Socket oo)
        {
            oo.Send(data);
            //SocketError socketError;
            //socket.BeginSend(data, 0, data.Length, SocketFlags.None, out socketError, SendCallBack, socket);//异步发送数据
        }
        #endregion

        /// <summary>
        /// 接受数据
        /// </summary>
        /// <param name="socket"></param>

        private AsyncCallback ReceiveCallback(LocalEndclient oo)
        {
            return null;
        }
        IAsyncResult mIAsyncResult = null;

        /// <summary>
        /// 接受数据//接收SN码
        /// </summary>
        /// <param name="client"></param>
        protected void ReceiveData(LocalEndclient oo)
        {
            while (oo.ReceiveFlag)
            {
                SocketError socketError;
                mIAsyncResult = oo.mSocket.BeginReceive(_buffer, 0, _buffersize, SocketFlags.None, out socketError, null, oo.mSocket);
                try
                {
                    receLen = oo.mSocket.EndReceive(mIAsyncResult, out socketError);
                    if (receLen > 0)
                    {
                        oo.ReceiveMsg = _encoding.GetString(_buffer, 0, receLen).Trim('\0');//接收SN码
                                                                                            //处理接收到的数据
                        ReceiveEventHandler?.Invoke(this, oo);
                        oo.ReceiveMsg = null;
                    }
                    else//当receLen<=0的时候表示客户端断开和服务器的连接
                    {
                        DisconnectEventHandler?.Invoke(oo);
                        _localEndclients.Remove(oo);
                        oo.ReceiveFlag = false;
                        return;
                    }
                } 
                catch (Exception e)
                {
                    //throw e;
                }
                GC.Collect();
                Thread.Sleep(10);
            }
            
        }

        ~TcpIpServer()
        {
        }
        public void Close()
        {
            _listening = false;
            Thread.Sleep(100);
            server.Close(100);
            server.Dispose();
            GC.Collect();
        }

        #region IDisposable Support
        private bool disposedValue = false; // 要检测冗余调用
        protected virtual void Dispose(bool disposing)
        {
            if (!disposedValue)
            {
                if (disposing)
                {
                    // TODO: 释放托管状态(托管对象)。
                }

                // TODO: 释放未托管的资源(未托管的对象)并在以下内容中替代终结器。
                // TODO: 将大型字段设置为 null。

                disposedValue = true;
            }
        }

        // TODO: 仅当以上 Dispose(bool disposing) 拥有用于释放未托管资源的代码时才替代终结器。
        // ~TcpIpServer() {
        //   // 请勿更改此代码。将清理代码放入以上 Dispose(bool disposing) 中。
        //   Dispose(false);
        // }

        // 添加此代码以正确实现可处置模式。
        public void Dispose()
        {
            // 请勿更改此代码。将清理代码放入以上 Dispose(bool disposing) 中。
            Dispose(true);
            // TODO: 如果在以上内容中替代了终结器，则取消注释以下行。
            // GC.SuppressFinalize(this);
        }
        #endregion
    }



}
