using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using System.Runtime.InteropServices.ComTypes;

namespace MoveControlSoft
{
    /// <summary>
    /// 保存与加载配方
    /// </summary>
    public class SaveAndLoad
    {
        public SaveAndLoad()
        { 
        
        }
        public bool Save(string file,object obj)
        {
            try
            {
                BinaryFormatter binaryFormatter = new BinaryFormatter();
                Stream stream = new FileStream(file, FileMode.OpenOrCreate, FileAccess.Write);
                if(stream!=null)
                {
                    binaryFormatter.Serialize(stream, obj);//序列化方法
                    stream.Close();
                    return true;
                }
                else { return false; }
            }
            catch { return false; }
        }
        public object Load(string file)
        {
            Stream stream = null;
            try
            {
                BinaryFormatter binaryFormatter = new BinaryFormatter();
                stream = new FileStream(file, FileMode.Open, FileAccess.Read);
                if (stream != null && stream.Length > 0)
                {
                    return binaryFormatter.Deserialize(stream);//反序列方法
                }
                else
                    return null;
            }
            catch { return null; }
            finally 
            {
                stream.Close(); //不管怎样，最终都会被调用
            }
        }
    }
}
