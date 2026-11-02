using JGVision.硬件类.运动板卡;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;
using System.IO;
using Sunny.UI;
using JGVision.文件输出类;

namespace JGVision.逻辑模块类.保存硬件参数
{
    /// <summary>
    /// 保存运动控制卡参数
    /// </summary>
    public class SaveMotorCardPara:Fold,IDisposable
    {
        //板卡文件后缀名
        protected readonly string suffixName = ".motor";

        private readonly string ioFileName = "IO.ini";
        public void Dispose()
        {
            GC.Collect();
        }
        public bool SavePara(SaveMode mode,List<MotorParaBase> para)
        {
            byte retu = 0;
            switch (mode)
            {
                case SaveMode.Binary_Serializa:
                    string path = GetFolds(DeviceStorageClass.HardWare_Card);
                    if (!path.EndsWith("\\")) { path = path + @"\"; }

            
                    string file_name = string.Empty;

                    string brand_name=string.Empty, model_name=string.Empty, card_index = string.Empty;
                    List<string>axis_list=new List<string>();
                    foreach (var item in para)
                    {
                        bool b = item.GetType().GetMembers().Any(m => m.MemberType == MemberTypes.Property && m.Name == "CardBrandName");
                        if(b)//表示是多轴插补类
                        {
                            brand_name= item.GetType().GetProperty("CardBrandName").GetValue(item).ToString();
                            model_name = item.GetType().GetProperty("CardModelName").GetValue(item).ToString();
                            card_index = item.GetType().GetProperty("CardIndex").GetValue(item).ToString();
                            string name = item.GetType().GetProperty("Name").GetValue(item).ToString();
                            if (File.Exists(path + brand_name + "_" + model_name + "_" + card_index + "_" + name + suffixName)) File.Delete(path + brand_name + "_" + model_name + "_" + card_index + "_" + name + suffixName);
                            bool ret= SerialFile.Serialize_FileOrObject(item, path + brand_name +"_"+ model_name +"_"+ card_index +"_"+ name + suffixName);
                            if (!ret) retu++;
                        }
                        else//表示是单轴类
                        {
                            string axis_name = item.GetType().GetProperty("AxisName").GetValue(item).ToString();
                            if (File.Exists(path + brand_name + "_" + model_name + "_" + card_index + "_" + axis_name + suffixName)) File.Delete(path + brand_name + "_" + model_name + "_" + card_index + "_" + axis_name + suffixName);
                            bool ret= SerialFile.Serialize_FileOrObject(item, path + brand_name +"_"+ model_name +"_"+ card_index +"_"+ axis_name + suffixName);
                            axis_list.Add(axis_name);
                            if (!ret) retu++;
                        }
                    }
                    if (!File.Exists(path + brand_name + "_" + model_name + "_" + card_index + "_" + ioFileName))
                    SaveIOFile(path+brand_name+"_"+model_name+"_"+card_index+"_"+ioFileName, axis_list);
                    break;
                case SaveMode.Xml_Serializa:
                    break;
                case SaveMode.Xml:
                    break;
            }
       
            if (retu == 0)
                return true;
            else return false;
        }
        /// <summary>
        /// 保存IO通用与专用输入输出配置文件
        /// </summary>
        /// <param name="io_path_file_name"></param>
        /// <param name="axis_num">轴的数量</param>
        private void SaveIOFile(string io_path_file_name,List<string> axis_num)
        {
            if(!File.Exists(io_path_file_name))
            {
                string[] node_name = { "IO专用输入", "IO通用输入", "IO通用输出" };
                string[] io_general_input = { "in0","in1","in2","in2","in3","in4","in5","in6","in7","in8","in9","in10","in11" , "in12" , "in13", "in14", "in15" };
                //string[] io_special_input = { "轴1正限位","轴1原点","轴1负限位", "轴2正限位", "轴2原点", "轴2负限位", "轴3正限位", "轴3原点", "轴3负限位", "轴4正限位", "轴4原点", "轴4负限位" };
                string[] io_output = { "out0", "out1", "out2", "out3", "out4", "out5", "out6", "out7", "out8", "out9", "out10","out11", "out12", "out13", "out14", "out15" };

                for (int i = 0; i < axis_num.Count; i++)
                {
                    new IniConfig().WriteConfig(node_name[0], $"{axis_num[i]}正限位", "", io_path_file_name);
                    new IniConfig().WriteConfig(node_name[0], $"{axis_num[i]}原点", "", io_path_file_name);
                    new IniConfig().WriteConfig(node_name[0], $"{axis_num[i]}负限位", "", io_path_file_name);
                }
                for (int i = 0; i < io_general_input.Length; i++)
                {
                    new IniConfig().WriteConfig(node_name[1], io_general_input[i], "", io_path_file_name);
                }
                for (int i = 0; i < io_output.Length; i++)
                {
                    new IniConfig().WriteConfig(node_name[2], io_output[i], "", io_path_file_name);
                }
            }
        }
        public bool SaveTestPoint(SaveMode mode,object obj,Type type)
        {
            try
            {
                string filename = "Test";
                string path = GetFolds(DeviceStorageClass.HardWare_Card);
                if (!path.EndsWith("\\")) { path = path + @"\"; }           
                return new XMLSerial().XmlSerial(obj, path + filename);            
            }
            catch
            {
                return false;
            }
         
        }
        public object ReadTestPoint(SaveMode mode,Type type)
        {
            try
            {
                string filename = "Test";
                string path = GetFolds(DeviceStorageClass.HardWare_Card);
                if (!path.EndsWith("\\")) { path = path + @"\"; }
                return new XMLSerial().XmlDeserial(type,path+filename);
            }
            catch { return null; }
        }
    }
}
