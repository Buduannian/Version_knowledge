using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;
using System.Xml.Serialization;

namespace JGVision.文件输出类
{
    /// <summary>
    /// XML序列化
    /// </summary>
    public class XMLSerial
    {
        private string suffix_name = ".xml";
        /// <summary>
        /// XML序列化
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="obj"></param>
        /// <param name="filepath"></param>
        /// <returns></returns>
        public bool XmlSerial(object obj, string filepath) 
        {
            try
            {
                // 创建序列化器
                var serializer = new XmlSerializer(obj.GetType());

                // 序列化到文件（带格式化）
                using (var writer = new StreamWriter(filepath + suffix_name))
                {
                    // 使用 XmlWriterSettings 设置格式化（缩进）
                    var settings = new XmlWriterSettings { Indent = true };
                    using (var xmlWriter = XmlWriter.Create(writer, settings))
                    {
                        //xml序列化
                        serializer.Serialize(xmlWriter, obj);

                    }
                }
                return true;
            }
            catch { return false; }
        }
        /// <summary>
        /// XML反序列化
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="type"></param>
        /// <param name="filepath"></param>
        /// <returns></returns>
        public object XmlDeserial(Type type,string filepath) 
        {
            try
            {
                var serializer = new XmlSerializer(type);
                // 反序列化
                using (var reader = new StreamReader(filepath+suffix_name))
                {
                    object xml = serializer.Deserialize(reader);
                    return xml;

                }
            }
            catch { return null; }
        }
 
    }
}
