using log4net;

namespace Tiering
{
    public class XmlHelper
    {
        private static object locker = new object();
        private string m_XmlFileFullName = string.Empty;

        private System.Xml.XmlDocument m_Document = null;
        private System.Xml.XmlElement m_RootNode = null;
        private System.Xml.XmlNamespaceManager m_NameSpaceManager = null;
        public static ILog _logger = LogManager.GetLogger("FormMain");
        #region Singleton Mode
        public static readonly XmlHelper Instance = new XmlHelper();

        public void Init(string XmlFileFullName)
        {
            if (!System.IO.File.Exists(XmlFileFullName))
            {
                _logger.Error(string.Format("The file of {0} is not exited."));
            }
            else
            {
                this.m_XmlFileFullName = XmlFileFullName;
            }

            try
            {
                this.m_Document = new System.Xml.XmlDocument();
                this.m_Document.Load(XmlFileFullName);
                this.m_RootNode = this.m_Document.DocumentElement;
                this.m_NameSpaceManager = new System.Xml.XmlNamespaceManager(this.m_Document.NameTable);
            }
            catch (System.Exception ex)
            {
                _logger.Warn(string.Format("Load file of {0} is error."), ex);
            }
        }
        #endregion

        /// <summary>
        /// 判断制定路径的节点是否存在
        /// </summary>
        /// <param name="NodePath">节点路径</param>
        /// <returns>存在，返回true；反之，返回false</returns>
        private bool IsNodeExisted(string NodePath)
        {
            lock (locker)
            {
                string strMsg = string.Empty;
                if (this.m_RootNode.SelectSingleNode(NodePath,this.m_NameSpaceManager) == null)
                {
                    _logger.Error(string.Format("The node of {0} is not existed in the file of {1}"));
                    return false;
                }
                else
                {
                    return true;
                }
            }
        }

        /// <summary>
        /// 根据指定的节点路径获取该节点下的所有一级子节点的节点值
        /// </summary>
        /// <param name="NodePath">节点路径</param>
        /// <returns>返回所有一级子节点的节点名</returns>
        public System.Collections.Generic.List<string> GetAllChildNodesData(string NodePath)
        {
            if (this.IsNodeExisted(NodePath) == false) return null;

            System.Xml.XmlNodeList NodeList = null;
            System.Collections.Generic.List<string> ChildNodeNameList = new System.Collections.Generic.List<string>();
            try
            {
                lock(locker)
                {
                    System.Xml.XmlNode Node = this.m_RootNode.SelectSingleNode(NodePath, this.m_NameSpaceManager);
                    if (Node != null)
                    {
                        NodeList = Node.ChildNodes;
                        foreach (System.Xml.XmlNode node in NodeList)
                        {
                            ChildNodeNameList.Add(node.InnerText);
                        }
                    }
                    else
                    {
                        _logger.Error(string.Format("The node of {0} is not existed in the file of {1}"));
                    }
                }
            }
            catch (System.Exception ex)
            {
                _logger.Error(string.Format("Get all child node name of {0} is error."), ex);
            }

            return ChildNodeNameList;
        }
        /// <summary>
        /// 根据指定的节点路径获取该节点下的所有一级子节点的节点名
        /// </summary>
        /// <param name="NodePath">节点路径</param>
        /// <returns>返回所有一级子节点的节点名</returns>
        public System.Collections.Generic.List<string> GetAllChildNodesName(string NodePath)
        {
            if (this.IsNodeExisted(NodePath) == false) return null;

            System.Xml.XmlNodeList NodeList = null;
            System.Collections.Generic.List<string> ChildNodeNameList = new System.Collections.Generic.List<string>();
            try
            {
                lock (locker)
                {
                    System.Xml.XmlNode Node = this.m_RootNode.SelectSingleNode(NodePath, this.m_NameSpaceManager);
                    if (Node != null)
                    {
                        NodeList = Node.ChildNodes;
                        foreach (System.Xml.XmlNode node in NodeList)
                        {
                            ChildNodeNameList.Add(node.Name);
                        }
                    }
                    else
                    {
                        _logger.Error(string.Format("The node of {0} is not existed in the file of {1}"));
                    }
                }
            }
            catch (System.Exception ex)
            {
                _logger.Error(string.Format("Get all child node name of {0} is error."), ex);
            }

            return ChildNodeNameList;
        }
        /// <summary>
        /// 根据指定的节点路径获取所有一级子节点的所有指定属性名的属性值
        /// </summary>
        /// <param name="NodePath">节点路径</param>
        /// <param name="AttributeName">属性名</param>
        /// <returns></returns>
        public System.Collections.Generic.List<string> GetAllChildNameByAtribute(string NodePath, string AttributeName)
        {
            if (this.IsNodeExisted(NodePath) == false) return null;
            System.Xml.XmlNodeList NodeList = null;
            System.Collections.Generic.List<string> ChildNodeNameList = new System.Collections.Generic.List<string>();
            try
            {
                lock (locker)
                {
                    NodeList = this.m_RootNode.SelectSingleNode(NodePath, this.m_NameSpaceManager).ChildNodes;
                    foreach (System.Xml.XmlNode node in NodeList)
                    {
                        ChildNodeNameList.Add(node.Attributes[AttributeName].Value);
                    }
                }
            }
            catch (System.Exception ex)
            {
                _logger.Error(string.Format("Get all child node name of {0} is error."), ex);
            }
            return ChildNodeNameList;
        }

        /// <summary>
        /// 在指定的节点路径下插入新的节点
        /// </summary>
        /// <param name="NodePath">节点路径</param>
        /// <param name="NewChildNodeName">新节点的节点名</param>
        /// <param name="NewChildNodeInnerText">新节点的节点内容</param>
        public void InsertNode(string NodePath, string NewChildNodeName, string NewChildNodeInnerText)
        {
            if (this.IsNodeExisted(NodePath) == false) return;
            try
            {
                lock (locker)
                {
                    System.Xml.XmlNode node = this.m_RootNode.SelectSingleNode(NodePath, this.m_NameSpaceManager);
                    System.Xml.XmlElement element = this.m_Document.CreateElement(NewChildNodeName);
                    element.InnerText = NewChildNodeInnerText;
                    node.AppendChild(element);
                }
            }
            catch (System.Exception ex)
            {
                _logger.Error(string.Format("Insert child node of {0} in {1] is error."), ex);
            }
            finally
            {
                this.m_Document.Save(this.m_XmlFileFullName);
            }
        }

        /// <summary>
        /// 在指定的节点路径下插入新的节点，同时指定节点属性
        /// </summary>
        /// <param name="NodePath">节点路径</param>
        /// <param name="NewChildNodeName">新节点的节点名</param>
        /// <param name="NewChildNodeInnerText">新节点的节点内容</param>
        /// <param name="AttributeName">属性名</param>
        /// <param name="AttributeValue">属性值</param>
        public void InsertNodeWithAttribute(string NodePath, string NewChildNodeName, string NewChildNodeInnerText, string AttributeName, string AttributeValue)
        {
            if (this.IsNodeExisted(NodePath) == false) return;
            try
            {
                lock (locker)
                {
                    System.Xml.XmlNode node = this.m_RootNode.SelectSingleNode(NodePath, this.m_NameSpaceManager);
                    System.Xml.XmlElement element = this.m_Document.CreateElement(NewChildNodeName);
                    element.InnerText = NewChildNodeInnerText;
                    node.AppendChild(element);
                    foreach (System.Xml.XmlNode Node in node.ChildNodes)
                    {
                        if (Node.Attributes.Count == 0)
                        {
                            System.Xml.XmlElement ele = Node as System.Xml.XmlElement;
                            ele.SetAttribute(AttributeName, AttributeValue);
                        }
                    }
                }
            }
            catch (System.Exception ex)
            {
                _logger.Error(string.Format("Insert child node of {0} in {1] is error."), ex);
            }
            finally
            {
                this.m_Document.Save(this.m_XmlFileFullName);
            }
        }

        /// <summary>
        /// 删除节点路径的节点，包括其所有子节点
        /// </summary>
        /// <param name="OldChildNodePath">将要删除的节点的节点路径</param>
        public void DeleteNode(string OldChildNodePath)
        {
            try
            {
                if (this.IsNodeExisted(OldChildNodePath) == false) return;

                lock(locker)
                {
                    string XmlFatherNodePath = OldChildNodePath.Substring(0, OldChildNodePath.LastIndexOf('/'));
                    System.Xml.XmlNode FatherNodeName = this.m_RootNode.SelectSingleNode(XmlFatherNodePath, this.m_NameSpaceManager);
                    System.Xml.XmlNode OldChildNode = this.m_RootNode.SelectSingleNode(OldChildNodePath, this.m_NameSpaceManager);
                    FatherNodeName.RemoveChild(OldChildNode);
                }
            }
            catch (System.Exception ex)
            {
                _logger.Error(string.Format("Delete node of {0} is error."), ex);
            }
            finally
            {
                this.m_Document.Save(this.m_XmlFileFullName);
            }
        }

        /// <summary>
        /// 设置指定节点的节点内容
        /// </summary>
        /// <param name="NodePath">节点路径</param>
        /// <param name="InnerText">节点内容</param>
        public void SetInnerText(string NodePath, string InnerText)
        {
            if (this.IsNodeExisted(NodePath) == false) return;
            try
            {
                lock (locker)
                {
                    System.Xml.XmlNode node = this.m_RootNode.SelectSingleNode(NodePath, this.m_NameSpaceManager);
                    node.InnerText = InnerText;
                }
            }
            catch (System.Exception ex)
            {
                _logger.Error(string.Format("Set the text of node which name is {0} to {1} is error.", NodePath, InnerText), ex);
            }
            finally
            {
                this.m_Document.Save(this.m_XmlFileFullName);
            }
        }

        /// <summary>
        /// 获取路径指定的节点的节点内容
        /// </summary>
        /// <param name="NodePath">节点路径</param>
        /// <returns>节点内容</returns>
        public string GetInnerText(string NodePath)
        {
            if (this.IsNodeExisted(NodePath) == false) return null;
            try
            {
                lock (locker)
                {
                    System.Xml.XmlNode node = this.m_RootNode.SelectSingleNode(NodePath, this.m_NameSpaceManager);
                    return node.InnerText;
                }
            }
            catch (System.Exception ex)
            {
                _logger.Error(string.Format("Get the text of node which name is {0} to {1} is error.", NodePath), ex);
                return null;
            }
        }

        /// <summary>
        /// 设置指定节点指定属性的属性值
        /// </summary>
        /// <param name="NodePath">节点路径</param>
        /// <param name="AttributeName">属性名</param>
        /// <param name="AttributeValue">属性值</param>
        public void SetAttribute(string NodePath, string AttributeName, string AttributeValue)
        {
            if (this.IsNodeExisted(NodePath) == false) return;
            try
            {
                lock (locker)
                {
                    System.Xml.XmlElement element = this.m_RootNode.SelectSingleNode(NodePath, this.m_NameSpaceManager) as System.Xml.XmlElement;
                    element.SetAttribute(AttributeName, AttributeValue);
                }
            }
            catch (System.Exception ex)
            {
                _logger.Error(string.Format("Set attricute is error."), ex);
            }
            finally
            {
                this.m_Document.Save(this.m_XmlFileFullName);
            }
        }

        /// <summary>
        /// 获取指定节点指定属性的属性值
        /// </summary>
        /// <param name="NodePath">节点路径</param>
        /// <param name="AttributeName">属性名</param>
        /// <returns>属性值</returns>
        public string GetAttribute(string NodePath, string AttributeName)
        {
            if (this.IsNodeExisted(NodePath) == false) return null;
            try
            {
                lock (locker)
                {
                    System.Xml.XmlElement element = this.m_RootNode.SelectSingleNode(NodePath, this.m_NameSpaceManager) as System.Xml.XmlElement;
                    return element.GetAttribute(AttributeName);
                }
            }
            catch (System.Exception ex)
            {
                _logger.Error(string.Format("Get attricute is error."), ex);
                return null;
            }
        }

        /// <summary>
        /// 删除指定节点指定的属性
        /// </summary>
        /// <param name="NodePath">节点路径</param>
        /// <param name="AttributeName">属性名</param>
        public void RemoveAttribute(string NodePath, string AttributeName)
        {
            if (this.IsNodeExisted(NodePath) == false) return;
            try
            {
                lock (locker)
                {
                    System.Xml.XmlElement element = this.m_RootNode.SelectSingleNode(NodePath, this.m_NameSpaceManager) as System.Xml.XmlElement;
                    element.RemoveAttribute(AttributeName);
                }
            }
            catch (System.Exception ex)
            {
                _logger.Error(string.Format("Get attricute is error."), ex);
            }
        }

    }
}
