using log4net;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.IO;
using System.Reflection;
using System.Windows.Forms;
using System.Xml;

namespace Tiering.Common
{
	internal class XMLFile1
	{
		public static volatile XMLFile1 SingleInstance = null;

		private static readonly object lockObj = new object();

		private static string FileName;

		private static ILog Logger
		{
			get;
			set;
		} = LogManager.GetLogger(MethodBase.GetCurrentMethod().DeclaringType.Name);


		public static XMLFile1 GetInstance()
		{
			if (SingleInstance == null)
			{
				lock (lockObj)
				{
					if (SingleInstance == null)
					{
						SingleInstance = new XMLFile1();
					}
				}
			}
			return SingleInstance;
		}

		private XMLFile1()
		{
		}

		public void Init(string pathName, string fileName)
		{
			lock (lockObj)
			{
				string PathFist = Application.StartupPath + "\\" + pathName;
				if (!Directory.Exists(PathFist))
				{
					Directory.CreateDirectory(PathFist);
				}
				FileName = PathFist + "\\" + fileName + ".xml";
				CreatXML();
			}
		}

		private void CreatXML()
		{
			lock (lockObj)
			{
				string xmlFilePath = FileName;
				if (!File.Exists(xmlFilePath))
				{
					try
					{
						XmlDocument xmlDocument = new XmlDocument();
						XmlElement rootElement = xmlDocument.CreateElement("Computers");
						xmlDocument.AppendChild(rootElement);
						XmlElement firstLevelElement1 = xmlDocument.CreateElement("Computer");
						rootElement.AppendChild(firstLevelElement1);
						XmlElement secondLevelElement = xmlDocument.CreateElement("add");
						secondLevelElement.SetAttribute("Value", "初始化XML库的值");
						secondLevelElement.SetAttribute("Key", "初始化XML库的键");
						firstLevelElement1.AppendChild(secondLevelElement);
						xmlDocument.Save(xmlFilePath);
						Logger.Info((object)"创建XML完成");
					}
					catch (Exception ex)
					{
						Logger.Error((object)$"创建XML异常：{ex}");
					}
				}
			}
		}

		public ConcurrentDictionary<string, string> GetXML()
		{
			lock (lockObj)
			{
				CreatXML();
				string xmlFilePath = FileName;
				ConcurrentDictionary<string, string> Dic = new ConcurrentDictionary<string, string>();
				try
				{
					XmlDocument xmlDocument = new XmlDocument();
					xmlDocument.Load(xmlFilePath);
					foreach (XmlNode childNode in xmlDocument.SelectSingleNode(xmlDocument.DocumentElement.LocalName).ChildNodes)
					{
						foreach (XmlNode xxx in childNode.ChildNodes)
						{
							XmlAttributeCollection msgbuf = xxx.Attributes;
							Dic.AddOrUpdate(msgbuf[1].Value, msgbuf[0].Value, (string key, string value) => msgbuf[1].Value);
						}
					}
					return Dic;
				}
				catch (Exception ex)
				{
					Logger.Error((object)$"遍历XML异常：{ex}");
					return Dic = new ConcurrentDictionary<string, string>();
				}
			}
		}

		public void UpdateXML(string key, string value, string exempt = null)
		{
			lock (lockObj)
			{
				CreatXML();
				if (exempt == null)
				{
					exempt = "豁免";
				}
				string xmlFilePath = FileName;
				try
				{
					XmlDocument myXmlDoc = new XmlDocument();
					myXmlDoc.Load(xmlFilePath);
					foreach (XmlNode item in myXmlDoc.SelectSingleNode(myXmlDoc.DocumentElement.LocalName).ChildNodes)
					{
						foreach (XmlNode childNode in item.ChildNodes)
						{
							XmlAttributeCollection msgbuf = childNode.Attributes;
							if (msgbuf[1].Value == key)
							{
								if (!(msgbuf[0].Value == value) && !msgbuf[0].Value.Contains(exempt))
								{
									msgbuf[0].Value = value;
									myXmlDoc.Save(xmlFilePath);
									Logger.Info((object)("更新XML完成：Key为" + key + "，Value为" + value));
								}
								return;
							}
						}
						XmlElement secondLevelElement = myXmlDoc.CreateElement("add");
						secondLevelElement.SetAttribute("Value", value);
						secondLevelElement.SetAttribute("Key", key);
						item.AppendChild(secondLevelElement);
						myXmlDoc.Save(xmlFilePath);
						Logger.Info((object)("更新添加XML完成：Key为" + key + "，Value为" + value));
					}
				}
				catch (Exception ex)
				{
					Logger.Error((object)$"更新XML异常：{ex}");
				}
			}
		}

		public void DeleteXML(string key)
		{
			lock (lockObj)
			{
				CreatXML();
				string xmlFilePath = FileName;
				try
				{
					XmlDocument myXmlDoc = new XmlDocument();
					myXmlDoc.Load(xmlFilePath);
					XmlNodeList childNodes = myXmlDoc.SelectSingleNode(myXmlDoc.DocumentElement.LocalName).ChildNodes;
					string messageValue = string.Empty;
					IEnumerator enumerator = childNodes.GetEnumerator();
					try
					{
						if (!enumerator.MoveNext())
						{
							return;
						}
						XmlNode item = (XmlNode)enumerator.Current;
						foreach (XmlNode xxx in item.ChildNodes)
						{
							XmlAttributeCollection msgbuf = xxx.Attributes;
							if (msgbuf[1].Value == key)
							{
								messageValue = msgbuf[0].Value;
								XmlNode lastNode = xxx;
								lastNode.RemoveAll();
								item.RemoveChild(lastNode);
								myXmlDoc.Save(xmlFilePath);
								Logger.Info((object)("删除XML完成：Key为" + key + "，Value为" + messageValue));
								return;
							}
						}
						Logger.Info((object)("删除XML失败：未能找到Key" + key));
					}
					finally
					{
						IDisposable disposable = enumerator as IDisposable;
						if (disposable != null)
						{
							disposable.Dispose();
						}
					}
				}
				catch (Exception ex)
				{
					Logger.Error((object)$"删除XML异常：{ex}");
				}
			}
		}
	}
}
