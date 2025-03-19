using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Tiering.Common
{

	public class Param_XmlMessage
	{
		[XmlAttribute]
		public string name;

		[XmlAttribute]
		public string value;
	}
}
