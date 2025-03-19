using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Tiering.Common
{
	public class LevelMin_XmlMessage
	{
		[XmlAttribute]
		public string value;
	}
}
