using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace Tiering.Common
{
	public class TcpIpServer : IDisposable
	{
		private volatile bool Listening_Signal = true;

		private static object Lock_Accept
		{
			get;
			set;
		} = new object();


		private static object Lock_Receive
		{
			get;
			set;
		} = new object();


		private static object Lock_Send
		{
			get;
			set;
		} = new object();


		private int LocalServerPort
		{
			get;
			set;
		}

		private Socket LocalServer
		{
			get;
			set;
		}

		private CancellationTokenSource LocalCancel
		{
			get;
			set;
		}

		public ConcurrentDictionary<string, RemoteClients> DicRemoteClients
		{
			get;
			private set;
		}

		private bool DisposedValue
		{
			get;
			set;
		}

		public event Action<TcpIpServer, RemoteClients> ReceiveEventHandler;

		public event Action<RemoteClients> ConnectEventHandler;

		public event Action<RemoteClients> DisconnectEventHandler;

		public TcpIpServer(int initPort)
		{
			LocalServerPort = initPort;
			LocalCancel = new CancellationTokenSource();
			DicRemoteClients = new ConcurrentDictionary<string, RemoteClients>();
		}

		public void Start()
		{
			Task.Run(delegate
			{
				ServeListening();
			});
		}

		public int SendString(string msgBuf, Socket remoteSocket)
		{
			lock (Lock_Send)
			{
				try
				{
					byte[] buffer = Encoding.ASCII.GetBytes(msgBuf);
					remoteSocket.Send(buffer);
					return 0;
				}
				catch (Exception ex)
				{
					throw new Exception("SocketServe发送异常", ex);
				}
			}
		}

		private void ServeListening()
		{
			try
			{
				LocalServer = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.IP);
				IPEndPoint endPoint = new IPEndPoint(IPAddress.Any, LocalServerPort);
				LocalServer.Bind(endPoint);
				LocalServer.Listen(999999999);
				while (Listening_Signal)
				{
					Socket connectClient = LocalServer.Accept();
					if (connectClient != null)
					{
						string[] IPAndPort = connectClient.RemoteEndPoint.ToString().Split(':');
						RemoteClients currentRemote = new RemoteClients
						{
							RemoteIP = IPAndPort[0],
							RemotePort = int.Parse(IPAndPort[1]),
							RemoteIsConnect = true,
							RemoteSocket = connectClient
						};
						currentRemote.RemoteThread = new Thread((ThreadStart)delegate
						{
							ReceiveData(currentRemote);
						});
						currentRemote.RemoteThread.IsBackground = true;
						currentRemote.RemoteThread.Start();
						DicRemoteClients.AddOrUpdate(currentRemote.RemoteIP, currentRemote, (string x, RemoteClients xx) => currentRemote);
						this.ConnectEventHandler?.Invoke(currentRemote);
					}
					Thread.Sleep(10);
				}
			}
			catch (Exception ex)
			{
				throw new Exception("SocketServe监听与处理连接异常", ex);
			}
		}

		protected void ReceiveData(RemoteClients remoteClients)
		{
			while (remoteClients.RemoteFlag)
			{
				RemoteClients value;
				try
				{
					int maxBuf = 10485760;
					byte[] messageBuf = new byte[maxBuf];
					int receLen = 0;
					SocketError socketError;
					IAsyncResult mIAsyncResult = remoteClients.RemoteSocket.BeginReceive(messageBuf, 0, maxBuf, SocketFlags.None, out socketError, null, remoteClients.RemoteSocket);
					receLen = remoteClients.RemoteSocket.EndReceive(mIAsyncResult, out socketError);
					if (receLen > 0)
					{
						remoteClients.RemoteMsg = Encoding.ASCII.GetString(messageBuf, 0, receLen).Trim('\0', '\r', '\n', '\0');
						this.ReceiveEventHandler?.Invoke(this, remoteClients);
						remoteClients.RemoteMsg = null;
						continue;
					}
					this.DisconnectEventHandler?.Invoke(remoteClients);
					remoteClients?.RemoteSocket?.Close();
					remoteClients.RemoteSocket = null;
					DicRemoteClients?.TryRemove(remoteClients.RemoteIP, out value);
					remoteClients.RemoteFlag = false;
					return;
				}
				catch (Exception)
				{
					this.DisconnectEventHandler?.Invoke(remoteClients);
					remoteClients.RemoteSocket?.Close();
					remoteClients.RemoteSocket = null;
					DicRemoteClients?.TryRemove(remoteClients.RemoteIP, out value);
					remoteClients.RemoteFlag = false;
					return;
				}
			}
		}

		public void Close()
		{
			Listening_Signal = false;
			Dispose();
			Thread.Sleep(100);
			GC.Collect();
		}

		public string CutOutStr(string source, string startStr = "#", string endStr = "#")
		{
			try
			{
				Regex rg = endStr.Equals("") ? new Regex("(?<=(" + startStr + "))[.\\s\\S]*") : ((!startStr.Equals("")) ? new Regex("(?<=(" + startStr + "))[.\\s\\S]*?(?=(" + endStr + "))") : new Regex(".*?(?=(" + endStr + "))"));
				return rg.Match(source).Value;
			}
			catch (Exception ex)
			{
				throw new Exception("SocketServe起止符切割异常", ex);
			}
		}

		public void Dispose()
		{
			try
			{
				if (LocalServer == null || DisposedValue)
				{
					return;
				}
				DisposedValue = true;
				if (LocalServer.Connected)
				{
					LocalServer?.Shutdown(SocketShutdown.Both);
					Thread.Sleep(10);
				}
				foreach (KeyValuePair<string, RemoteClients> item in DicRemoteClients)
				{
					item.Value?.RemoteSocket?.Shutdown(SocketShutdown.Both);
					item.Value?.RemoteThread.Join();
					item.Value?.RemoteSocket?.Close();
				}
				LocalCancel?.Cancel();
				LocalServer.Close();
				DicRemoteClients.Clear();
				GC.Collect();
			}
			catch (Exception ex)
			{
				throw new Exception("SocketServe释放异常", ex);
			}
		}
	}

}
