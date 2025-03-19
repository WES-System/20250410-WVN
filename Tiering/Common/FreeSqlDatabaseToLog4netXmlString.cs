using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace Tiering.Common
{

	internal class FreeSqlDatabaseToLog4netXmlString
	{
		private const string Debug = "DEBUG";

		private const string Info = "INFO";

		private const string Warn = "WARN";

		private const string Error = "ERROR";

		private const string Fatal = "FATAL";

		private const string All = "ALL";

		public Log4net_XmlMessage CreatXMLString()
		{
			return new Log4net_XmlMessage
			{
				root = new Root_XmlMessage(),
				logger = new List<Logger_XmlMessage>(),
				appender = new List<Appender_XmlMessage>()
			};
		}

		public string InsertXMLString(ref Log4net_XmlMessage log4Net, string tempName, string firstPath)
		{
			string pathRootAll = "Appender_" + tempName + "_ALL";
			log4Net.root = CreatXmlRoot("ALL", pathRootAll);
			log4Net.appender.Add(CreatXmlAppender(pathRootAll, firstPath + "\\" + tempName + "\\ALL\\", null));
			string pathDebug = "Appender_" + tempName + "_DEBUG";
			string pathInfo = "Appender_" + tempName + "_INFO";
			string pathWarn = "Appender_" + tempName + "_WARN";
			string pathError = "Appender_" + tempName + "_ERROR";
			log4Net.logger.Add(CreatXmlLoger(tempName, "ALL", pathDebug, pathInfo, pathWarn, pathError));
			log4Net.appender.Add(CreatXmlAppender(pathDebug, firstPath + "\\" + tempName + "\\DEBUG\\", "DEBUG"));
			log4Net.appender.Add(CreatXmlAppender(pathInfo, firstPath + "\\" + tempName + "\\INFO\\", "INFO"));
			log4Net.appender.Add(CreatXmlAppender(pathWarn, firstPath + "\\" + tempName + "\\WARN\\", "WARN"));
			log4Net.appender.Add(CreatXmlAppender(pathError, firstPath + "\\" + tempName + "\\ERROR\\", "ERROR"));
			return Seriaize(log4Net);
		}

		public Logger_XmlMessage CreatXmlLoger(string name, string value, string ref__debug, string ref_info, string ref_warn, string ref_error)
		{
			return new Logger_XmlMessage
			{
				name = name,
				level = new Level_XmlMessage
				{
					value = value
				},
				appenderref = new List<Appenderref_XmlMessage>
			{
				new Appenderref_XmlMessage
				{
					@ref = ref__debug
				},
				new Appenderref_XmlMessage
				{
					@ref = ref_info
				},
				new Appenderref_XmlMessage
				{
					@ref = ref_warn
				},
				new Appenderref_XmlMessage
				{
					@ref = ref_error
				}
			}
			};
		}

		public Appender_XmlMessage CreatXmlAppender(string name, string Filevalue, string level, string MaxSizeRollBackupsvalue = "1000", string MaximumFileSizevalue = "60MB")
		{
			Appender_XmlMessage Temp_Appender_XmlMessage = new Appender_XmlMessage
			{
				name = name,
				type = "log4net.Appender.RollingFileAppender",
				lockingModel = new LockingModel_XmlMessage
				{
					type = "log4net.Appender.FileAppender+MinimalLock"
				},
				param = new List<Param_XmlMessage>
			{
				new Param_XmlMessage
				{
					name = "Encoding",
					value = "utf-8"
				},
				new Param_XmlMessage
				{
					name = "OutDateDays",
					value = "30"
				},
				new Param_XmlMessage
				{
					name = "DeleteStyle",
					value = "CreationTime"
				},
				new Param_XmlMessage
				{
					name = "File",
					value = Filevalue
				},
				new Param_XmlMessage
				{
					name = "DatePattern",
					value = "yyyy-MM-dd'.txt'"
				},
				new Param_XmlMessage
				{
					name = "AppendToFile",
					value = "true"
				},
				new Param_XmlMessage
				{
					name = "StaticLogFileName",
					value = "false"
				},
				new Param_XmlMessage
				{
					name = "RollingStyle",
					value = "Date"
				},
				new Param_XmlMessage
				{
					name = "MaxSizeRollBackups",
					value = MaxSizeRollBackupsvalue
				},
				new Param_XmlMessage
				{
					name = "MaximumFileSize",
					value = MaximumFileSizevalue
				}
			},
				layout = new Layout_XmlMessage
				{
					type = "log4net.Layout.PatternLayout",
					param = new List<Param_XmlMessage>
				{
					new Param_XmlMessage
					{
						name = "ConversionPattern",
						value = "时间：%date%n线程：%thread%n级别：%-5level%n位置：%location%n异常：%exception%n消息：%message%newline%n------------------------------------------%n"
					}
				}
				}
			};
			if (level != null)
			{
				Temp_Appender_XmlMessage.filter = new Filter_XmlMessage
				{
					type = "log4net.Filter.LevelRangeFilter",
					levelMin = new LevelMin_XmlMessage
					{
						value = level
					},
					levelMax = new LevelMax_XmlMessage
					{
						value = level
					}
				};
			}
			return Temp_Appender_XmlMessage;
		}

		public Root_XmlMessage CreatXmlRoot(string levelvalue, string appenderrefref)
		{
			return new Root_XmlMessage
			{
				level = new Level_XmlMessage
				{
					value = levelvalue
				},
				appenderref = new Appenderref_XmlMessage
				{
					@ref = appenderrefref
				}
			};
		}

		public static string Seriaize<T>(T value)
		{
			string result = string.Empty;
			using (StringWriter stringWriter = new StringWriter())
			{
				XmlSerializer xmlSerializer = new XmlSerializer(typeof(T));
				XmlSerializerNamespaces namespaces = new XmlSerializerNamespaces();
				namespaces.Add("", "");
				xmlSerializer.Serialize(stringWriter, value, namespaces);
				return stringWriter.ToString();
			}
		}

		public static T ReadFromXML<T>(string xml)
		{
			using (MemoryStream stream = new MemoryStream(Encoding.Unicode.GetBytes(xml)))
			{
				return (T)new XmlSerializer(typeof(T)).Deserialize(stream);
			}
		}
	}
}
