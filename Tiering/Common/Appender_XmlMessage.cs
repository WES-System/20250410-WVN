using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Tiering.Common
{
	[XmlRoot("Appender")]
	public class Appender_XmlMessage
	{
		[XmlAttribute]
		public string name;

		[XmlAttribute]
		public string type;

		[XmlElement("lockingModel")]
		public LockingModel_XmlMessage lockingModel;

		[XmlElement("param")]
		public List<Param_XmlMessage> param;

		[XmlElement("layout")]
		public Layout_XmlMessage layout;

		[XmlElement("filter")]
		public Filter_XmlMessage filter;
	}
}
