using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Tiering.Common
{
	[XmlRoot("Filter")]
	public class Filter_XmlMessage
	{
		[XmlAttribute]
		public string type;

		[XmlElement("levelMin")]
		public LevelMin_XmlMessage levelMin;

		[XmlElement("levelMax")]
		public LevelMax_XmlMessage levelMax;
	}
}
