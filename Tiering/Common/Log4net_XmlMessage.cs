using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Tiering.Common
{
	[XmlRoot("log4net")]
	public class Log4net_XmlMessage
	{
		[XmlElement("logger")]
		public List<Logger_XmlMessage> logger = new List<Logger_XmlMessage>();

		[XmlElement("appender")]
		public List<Appender_XmlMessage> appender = new List<Appender_XmlMessage>();

		[XmlElement("root")]
		public Root_XmlMessage root;
	}
}
