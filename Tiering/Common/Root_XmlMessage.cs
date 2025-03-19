using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Tiering.Common
{
	[XmlRoot("Root")]
	public class Root_XmlMessage
	{
		[XmlElement("level")]
		public Level_XmlMessage level;

		[XmlElement("appender-ref")]
		public Appenderref_XmlMessage appenderref;
	}
}
