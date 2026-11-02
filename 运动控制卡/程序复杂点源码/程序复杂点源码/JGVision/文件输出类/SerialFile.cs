using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Serialization;

namespace JGVision
{
    class SerialFile
    {
        public static bool CreateFileDirectory(string directror)
        {
            if(!Directory.Exists(directror))
            {
                Directory.CreateDirectory(directror);
            }
            
            return true;
        }
        public static bool FileExists(string filePath, bool autoCreateNew = true)
        {
            if(! File.Exists(filePath))
            {
                FileInfo fi = new FileInfo(filePath);
                if(!fi.Directory.Exists)
                {
                    if(autoCreateNew)
                    {
                        fi.Directory.Create();
                    }
                }
                File.Create(filePath);
            }
            return true;
        }
        /// <summary>
        /// 序列化
        /// </summary>
        /// <param name="obj"></param>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static bool Serialize_FileOrObject(object obj, string filePathName, bool auto_create_new = false)
        {
           
            try
            {
                IFormatter formatter = new BinaryFormatter();
                Stream stream = new FileStream(filePathName, FileMode.OpenOrCreate, FileAccess.Write);
                formatter.Serialize(stream, obj);
                stream.Close();
                stream.Dispose();
                return true;
            }
            catch (Exception error)
            {
             
                return false;
            }
        }
        /// <summary>
        /// 反序列化
        /// </summary>
        /// <param name="filePathName"></param>
        /// <returns></returns>
        public static object Deserialize_FileOrObject(string filePathName)
        {
            try
            {
                //判断指定路径下文件存在
                if (filePathName.Substring(filePathName.LastIndexOf('.')) == ".txt") return null ;
                if (File.Exists(filePathName))
                {
                    IFormatter formatter = new BinaryFormatter();
                    Stream stream = new FileStream(filePathName, FileMode.Open, FileAccess.Read);
                    object obj = formatter.Deserialize(stream);
                    stream.Close();
                    return obj;
                }
                return null;
            }
            catch (Exception error) { return null; }
        }

        public static T Deserialize_FileOrObject<T>(string filePathName)
        {
            T ret = default(T);

            try
            {
                //判断指定路径下文件存在
                if (File.Exists(filePathName))
                {
                    IFormatter formatter = new BinaryFormatter();
                    Stream stream = new FileStream(filePathName, FileMode.Open, FileAccess.Read);
                    ret = (T)formatter.Deserialize(stream);
                    stream.Close();
                    return ret;
                }

            }
            catch (Exception ex)
            {
                return ret;
            }

            return ret;
        }
        /// <summary>
        /// 获取某个文件夹下面的所有指定后缀的文件
        /// </summary>
        /// <param name="filepath"></param>
        /// <param name="uffixname"></param>
        /// <returns></returns>
        public static string[] GetAllFileNames(string filepath,string uffixname)
        {
          return Directory.GetFiles(filepath+@"\", "*."+uffixname);
          
        }
        /// <summary>
        /// 获取某个文件夹下的文件名，不包含路径
        /// </summary>
        /// <param name="filepath"></param>
        /// <param name="uffixname"></param>
        /// <returns></returns>
        public static string GetFileName(string filepath)
        {
            return Path.GetFileName(filepath );

        }
        /// <summary>
        /// 获得指定文件的扩展名称
        /// </summary>
        /// <param name="filePath"></param>
        /// <returns></returns>
        public static string GetExtensionName(string filePath)
        {
            return Path.GetExtension(filePath);
        }

        public static bool SerialXmlFile<T>(string filePath,object obj)
        {
            try
            {
                using (FileStream fileStream = new FileStream(filePath + ".xml", FileMode.Create,FileAccess.Write))
                {
                    XmlSerializer xmlFormatter = new XmlSerializer(typeof(T));
                    xmlFormatter.Serialize(fileStream, obj);
                }
                return true;
            }
            catch { return false; }

        }
        public static object DeserialXmlFile<T>(string  filepath)
        {
            try
            {
                if (!File.Exists(filepath + ".xml")) return null;
                using (FileStream fileStream = new FileStream(filepath + ".xml", FileMode.Open, FileAccess.Read))
                {
                    XmlSerializer xmlFormatter = new XmlSerializer(typeof(T));
                    return (T)xmlFormatter.Deserialize(fileStream);
                }
            }
            catch { return null; }

        }
    }
    /// <summary>
    /// 深克隆一个对象
    /// </summary>
    /// <typeparam name="T">对象类型</typeparam>
    public class DeepClone
    {
        public static T Clone<T>(T obj)
        {
            T ret = default(T);
            if (obj != null)
            {
                BinaryFormatter formatter = new BinaryFormatter();
                using (MemoryStream stream = new MemoryStream())
                {
                    formatter.Serialize(stream, obj);

                    stream.Position = 0;
                    ret= (T)formatter.Deserialize(stream);
                }
            }
            return ret;
        }
    }
}
