using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace JGVision
{
    public class ReadWriteXML
    {
        public ReadWriteXML() { }
        XmlDocument xmlDoc = null;
        //XmlNode xmlnode;
        //XmlElement xmlelem;
        //XmlReader xmlreader;

        /// <summary>
        /// 生成XML文档
        /// </summary>
        /// <param name="dgv">数据库表</param>
        /// <param name="rootElementName">根元素名字</param>
        /// <param name="xmlPathName">XML文档路径</param>
        public void WriteXmlText(DataGridView dgv, string rootElementName, string xmlPathName,string nodename="序号")
        {
            try
            {
                ///创建XML文档记录 一定要添加根元素，否则保存XML文档会失败
                xmlDoc = new XmlDocument();//实例化一个文档对象
                XmlDeclaration xmlSM = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
                xmlDoc.AppendChild(xmlSM);
                XmlElement root = xmlDoc.CreateElement("", rootElementName, "");
                xmlDoc.AppendChild(root);
                ///创建XML文档记录 一定要添加根元素，否则保存XML文档会失败
                foreach (DataGridViewRow v in dgv.Rows)
                {
                    if (v.IsNewRow) continue;
                    if (v.Cells[0].Value is null) continue;
                    string pointName = v.Cells[0].Value.ToString();
                    XmlElement pointElement = xmlDoc.CreateElement(nodename+pointName);
                    XmlNode node = root.AppendChild(pointElement);

                    foreach (var v1 in v.Cells)
                    {
                        if (v1 is DataGridViewTextBoxCell)
                        {
                            string axisName = (v1 as DataGridViewTextBoxCell).OwningColumn.HeaderText;
                            node = pointElement.AppendChild(xmlDoc.CreateElement("", axisName, ""));
                            object s = (v1 as DataGridViewTextBoxCell).Value;
                            node.InnerText = s is null ? "" : s.ToString();
                        }
                        if (v1 is DataGridViewComboBoxCell)
                        {
                            string axisName = (v1 as DataGridViewComboBoxCell).OwningColumn.HeaderText;
                            node = pointElement.AppendChild(xmlDoc.CreateElement("", axisName, ""));
                            object s = (v1 as DataGridViewComboBoxCell).Value;
                            node.InnerText = s is null ? "" : s.ToString();
                        }

                    }
                }
                xmlDoc.Save(xmlPathName);
            }
            catch { return; }
        }
        public void WriteXmlText(Dictionary<string, Dictionary<string, string>> dic, string rootElementName, string xmlPathName)
        {
            ///创建XML文档记录 一定要添加根元素，否则保存XML文档会失败
            xmlDoc = new XmlDocument();//实例化一个文档对象
            XmlDeclaration xmlSM = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            xmlDoc.AppendChild(xmlSM);

            XmlElement root = xmlDoc.CreateElement("", rootElementName, "");
            xmlDoc.AppendChild(root);
            ///创建XML文档记录 一定要添加根元素，否则保存XML文档会失败
            foreach (var v in dic)
            {
                string pointName = v.Key;
                XmlElement pointElement = xmlDoc.CreateElement(pointName);
                XmlNode node = root.AppendChild(pointElement);

                foreach (var v1 in v.Value)
                {
                    string axisName = v1.Key;
                    node = pointElement.AppendChild(xmlDoc.CreateElement("", axisName, ""));
                    node.InnerText = v1.Value;
                }
            }
            Application.DoEvents();
            xmlDoc.Save(xmlPathName + ".xml");

        }
        internal void WriteXmlText(string rootElementName, string elementname, string data, string xmlPathName)
        {
            ///创建XML文档记录 一定要添加根元素，否则保存XML文档会失败
            xmlDoc = new XmlDocument();//实例化一个文档对象
            XmlDeclaration xmlSM = xmlDoc.CreateXmlDeclaration("1.0", "UTF-8", null);
            xmlDoc.AppendChild(xmlSM);

            XmlElement root = xmlDoc.CreateElement("", rootElementName, "");
            xmlDoc.AppendChild(root);
            ///创建XML文档记录 一定要添加根元素，否则保存XML文档会失败

            XmlElement node = xmlDoc.CreateElement("", elementname, "");
            node.InnerText = data;
            root.AppendChild(node);
            xmlDoc.Save(xmlPathName);
        }
        public Dictionary<string, Dictionary<string,string>> ReadXmlText(string rootElementName, string xmlPathName)
        {
            try
            {
                /////实例化一个对象
                //Sunny.UI.UIDataGridView dgv = new Sunny.UI.UIDataGridView();
                //dgv.BackgroundColor = System.Drawing.Color.Blue;
                //dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                //xmlDoc = new XmlDocument();
                //xmlDoc.Load(xmlPathName + ".xml");//从指定的路径加载XML文档
                /////获取根节点元素
                //XmlNode node = xmlDoc.SelectSingleNode(rootElementName);
                //XmlNode node1 = node.SelectSingleNode(elementname);
                //XmlElement xmlelement = (XmlElement)node1;
                //return xmlelement.InnerText;//子节点值

                Dictionary<string, Dictionary<string,string>> dic = new Dictionary<string, Dictionary<string,string>>();
                ///实例化XML文档
                xmlDoc = new XmlDocument();
                xmlDoc.Load(xmlPathName);//从指定的路径加载XML文档
                ///获取根节点元素
                XmlNode node = xmlDoc.SelectSingleNode(rootElementName);
                XmlNodeList nodeList = node.ChildNodes;//获取根节点下的所有子节点
                foreach (XmlNode xmlnode in nodeList)
                {
                    Dictionary<string,string>dic1= new Dictionary<string,string>();
                    foreach (XmlNode xmlnode1 in xmlnode)
                    {
                        XmlElement xmlelement = (XmlElement)xmlnode1;
                        string name=xmlelement.Name;
                        dic1.Add(name,xmlelement.InnerText);//子节点值

                    }
                    dic.Add(xmlnode.Name, dic1);
                }
                return dic;
            }
            catch { return null; }
        }
        public void ReadXmlText( DataGridView dgv, string rootElementName, string xmlPathName)
        {
            try
            {
                ///实例化XML文档
                xmlDoc = new XmlDocument();
                xmlDoc.Load(xmlPathName);//从指定的路径加载XML文档
                ///获取根节点元素
                XmlNode node = xmlDoc.SelectSingleNode(rootElementName);
                XmlNodeList nodeList = node.ChildNodes;//获取根节点下的所有子节点
                int loop = 0;
                foreach (XmlNode xmlnode in nodeList)
                {
                    int rowCount = dgv.Rows.Add();
                    foreach (XmlNode xmlnode1 in xmlnode)
                    {
                        XmlElement xmlelement = (XmlElement)xmlnode1;
                        if (dgv.Rows[rowCount].Cells[loop] is DataGridViewTextBoxCell)
                        {
                            (dgv.Rows[rowCount].Cells[loop] as DataGridViewTextBoxCell).Value = xmlelement.InnerText;//子节点值
                        }
                        if (dgv.Rows[rowCount].Cells[loop] is DataGridViewComboBoxCell)
                        {
                            (dgv.Rows[rowCount].Cells[loop] as DataGridViewComboBoxCell).Value = xmlelement.InnerText;//子节点值
                        }
                        loop++;
                    }
                    loop = 0;
                }
            }
            catch (Exception ex) { return; }
        }
        //internal DataGridView ReadXmlText(string rootElementName, string xmlPathName)
        //{
        //    try
        //    {
        //        ///实例化一个对象
        //        Sunny.UI.UIDataGridView dgv = new Sunny.UI.UIDataGridView();
        //        dgv.BackgroundColor =System.Drawing. Color.Blue;
        //        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        //        xmlDoc = new XmlDocument();
        //        xmlDoc.Load(xmlPathName);//从指定的路径加载XML文档
        //        ///获取根节点元素
        //        XmlNode node = xmlDoc.SelectSingleNode(rootElementName);
        //        XmlNodeList nodeList = node.ChildNodes;//获取根节点下的所有子节点
        //        int loop = 0;
        //        foreach (XmlNode xmlnode in nodeList)
        //        {
        //            if (dgv.Columns.Count == 0)
        //            {
        //                foreach (XmlNode xmlnode1 in xmlnode)
        //                {
        //                    XmlElement xmlelement = (XmlElement)xmlnode1;
        //                    DataGridViewColumn column = new DataGridViewColumn();
        //                    column.HeaderText = xmlelement.Name.ToString();
        //                    DataGridViewCell dgvcell = new DataGridViewTextBoxCell();
        //                    column.CellTemplate = dgvcell;
        //                    dgv.Columns.Add(column);
        //                }
        //            }
        //            int rowCount = dgv.Rows.Add();
        //            foreach (XmlNode xmlnode1 in xmlnode)
        //            {                       
        //                XmlElement xmlelement = (XmlElement)xmlnode1;
        //                dgv.Rows[rowCount].Cells[loop].Value = xmlelement.InnerText;//子节点值
        //                loop++;
        //            }
        //            loop = 0;
        //        }
        //        return dgv;
        //    }
        //    catch (Exception error)
        //    {
        //        return null;
        //    }
        //}
    }
}

