using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace TcpServer
{
   public class CommucationBase : CommucationInterface
    {
        #region 私有字段
        protected const int _buffersize = 1024 * 1024 * 10;
        protected static string _receiveMsg;
        protected byte[] _buffer = new byte[_buffersize];
        protected Socket _msocket;
        protected int _port;
        protected int receLen = 0;
        #endregion
        
        public CommucationBase()
        {
            
        }
        /// <summary>
        /// 接收数据
        /// </summary>
        public static string ReceiveMsg
        {
            get { return _receiveMsg; }
        }
        
        public virtual int Sendbool(bool Msg, Socket oo)
        {
            throw new NotImplementedException();
        }

        public virtual int Sendint(int Msg, Socket oo)
        {
            throw new NotImplementedException();
        }

        public virtual int SendString(string Msg, Socket oo)
        {
            throw new NotImplementedException();
        }
    }
}
