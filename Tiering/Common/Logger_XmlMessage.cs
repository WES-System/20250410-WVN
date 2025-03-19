using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Tiering.Common
{
	[XmlRoot("Logger")]
	public class Logger_XmlMessage
	{
		[XmlAttribute]
		public string name;

		[XmlElement("level")]
		public Level_XmlMessage level;

		[XmlElement("appender-ref")]
		public List<Appenderref_XmlMessage> appenderref = new List<Appenderref_XmlMessage>();
	}
}
