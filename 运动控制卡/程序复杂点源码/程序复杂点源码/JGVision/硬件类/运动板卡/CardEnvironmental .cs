using JGVision.硬件类.运动板卡.博派;
using JGVision.逻辑模块类.初始化硬件参数;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JGVision.硬件类.运动板卡
{
    /// <summary>
    /// 板卡环境类
    /// </summary>
    public class CardEnvironmental: InitializationMotorCardPara
    {
        //板卡类型索引的字符分割标志
        char split_sign = '_';
        //存放所有板卡类实例
        static Dictionary<string, MotorBase> motorBaseList=new Dictionary<string, MotorBase>();
        //存放每张板卡实例对应的IO文档
        static Dictionary<string,string>motorIOList=new Dictionary<string,string>();
        /// <summary>
        /// 环境类构造函数
        /// </summary>
        /// <param name="brand_model_index">必须传的是品牌、型号、索引号</param>
        public CardEnvironmental(params string[] brand_model_index) 
        {
            motorBaseList.Clear();
            motorIOList.Clear();
            List<string>list=new List<string>();
            foreach (var item in brand_model_index)
            {
                if(item.Contains("IO"))
                {
                    string s=item.Substring(0, item.Length - 3).Trim();
                    s=s.Substring(s.LastIndexOf('_') + 1);
                    motorIOList.Add(s, item);
                    continue;
                }
                list.Add(item);
            
            }

            foreach (var item in list)
            {
                if (item.ToLower().Equals("test")) continue;
                string brand = RegularExpression.RegexChinese(item);
                string model = RegularExpression.RegexNoChinese(item).Remove(0,1) ;
                model=model.Substring(0,model.LastIndexOf(split_sign));
                string t = model;
                string index = t.Substring(model.LastIndexOf(split_sign)+1);
                model = model.Substring(0,model.LastIndexOf(split_sign));
                if (brand == CardBrand.博派.ToString())
                {
                    //var motor= PublicMethod.StringConvertType<MotorBase>("JGVision.硬件类.运动板卡.博派." + model);
                    var motor= new ETH_NEC_NLM(int.Parse(index));
                    if(!motorBaseList.ContainsKey(index))
                    motorBaseList.Add(index, motor);
               
                    
                }

                else if (brand == CardBrand.雷赛.ToString())
                {
                    var motor=PublicMethod.StringConvertType<MotorBase>("JGVision.硬件类.运动板卡.雷赛." + model);
                    if (!motorBaseList.ContainsKey(index))
                        motorBaseList.Add(index, motor);
                }
                
                //继续加板卡。。。。。
            }
        }
        /// <summary>
        /// 通过卡型号索引拿到卡实例
        /// </summary>
        /// <param name="card_index"></param>
        /// <returns></returns>
        public MotorBase GetMotorInstance(int card_index)
        {
            if (motorBaseList.Count == 0) return null;
            
            return motorBaseList[card_index.ToString()];
        }
        /// <summary>
        /// 通过文件索引号来返回指定的IO文件指定节点下面的内容
        /// </summary>
        /// <param name="ioindex">io索引号</param>
        /// <param name="iotype">io节点类型</param>
        /// <returns></returns>
        public Dictionary<string,string> GetIO(int ioindex,IOType iotype)
        {
            if(motorIOList.Count == 0) return null;
            string filename= motorIOList[ioindex.ToString()];
            string path = GetFolds(DeviceStorageClass.HardWare_Card)+@"\";
            string filepath = path + filename +".ini";//配置文件的扩展名
            if (File.Exists(filepath))
            {
                return new IniConfig().GetChildNodes(iotype.ToString(), filepath);
            }
            return null ;
        }
    }
}
