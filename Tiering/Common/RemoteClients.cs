using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace Tiering.Common
{
	public class RemoteClients
	{
		public string RemoteIP
		{
			get;
			set;
		}

		public int RemotePort
		{
			get;
			set;
		}

		public bool RemoteIsConnect
		{
			get;
			set;
		}

		public Socket RemoteSocket
		{
			get;
			set;
		}

		public string RemoteMsg
		{
			get;
			set;
		}

		public bool RemoteFlag
		{
			get;
			set;
		} = true;


		public Thread RemoteThread
		{
			get;
			set;
		}
	}
}
