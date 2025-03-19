using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Tiering.Common
{
	[XmlRoot("Layout")]
	public class Layout_XmlMessage
	{
		[XmlAttribute]
		public string type;

		[XmlElement("param")]
		public List<Param_XmlMessage> param;
	}
}
