using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using csDmc2410;
using System.Reflection;
using System.Runtime.InteropServices.WindowsRuntime;
using JGVision.硬件类.运动板卡.博派;
using Sunny.UI;
using JGVision.硬件类.运动板卡.雷赛;
using JGVision.弹窗;
using JGVision.逻辑模块类.保存硬件参数;
using JGVision.逻辑模块类.初始化硬件参数;
using System.Xml.Serialization;
using System.Threading;
using JGVision.自定义控件类;
using CADImport;


namespace JGVision.硬件类.运动板卡
{
    public partial class ControlCard_Frm : Form
    {
        //板卡类环境变量类实例
        CardEnvironmental cardEnviromental= new CardEnvironmental();
        public ControlCard_Frm()
        {
            InitializeComponent();
            Control.CheckForIllegalCrossThreadCalls = false;
          
        }
        List<MotorParaBase> listPara = null;//存放轴参数类
        List<PropertyGrid> list = new List<PropertyGrid>();//存放生成参数表格数据的实例
        List<PropertyGrid> list2 = new List<PropertyGrid>();//存放加载之后存放的参数表格数据的实例

        Dictionary<string, string> Z_IO = new Dictionary<string, string>();
        Dictionary<string, string> T_IO = new Dictionary<string, string>();
        Dictionary<string, string> T_IO_out = new Dictionary<string, string>();
        private static ControlCard_Frm instance = null;
        string axisName = string.Empty;
        public static ControlCard_Frm Instance
        {
            get
            {
                if(instance == null||instance.IsDisposed)
                {
                    return instance = new ControlCard_Frm();
                }
                return instance;
            }
        }
        //设置控件双缓存冲 防止控件闪烁
        void SetDoubleBuffered(Control c)
        {
            // 设置双缓冲
            if (SystemInformation.TerminalServerSession)
                return;
            PropertyInfo aProp = typeof(Control).GetProperty(
                "DoubleBuffered",
                BindingFlags.NonPublic | BindingFlags.Instance);
            aProp.SetValue(c, true, null);
        }
        private void ControlCard_Frm_Load(object sender, EventArgs e)
        {

            cmb_card_brand.Items.AddRange(Enum.GetNames(typeof(CardBrand)));
            cmb_card_brand.SelectedIndex = 0;

            ChangeCardModel(cmb_card_brand.Text);

            AddAxisNameIndex();

            LoadCardAxisPara();

            GenDispPosition();

            GenDispZIO();

            GenDispTIO();

            GenDispTIO_Out();

            ReadTestPoints();

            GetAllCardIndex();

            dgv_position_list.DataError += Dgv_position_list_DataError;

       
            tab_axis_parameters.SelectedIndexChanged += Tab_axis_parameters_SelectedIndexChanged;

            var menu= new CustomContextMenuStrip(tab_axis_parameters, "映射所有轴");
            menu.ReturnOperationEvent += Menu_ReturnOperationEvent;

            var menu1 = new CustomContextMenuStrip(dgv_position_list, "移动到第一点位置", "移动到第二点位置", "移动到第三点位置", "移动到Z点位置");

            menu1.ReturnOperationEvent += Menu1_ReturnOperationEvent;
            SetDoubleBuffered(tlp_disp_coord);
        }

        private void Menu1_ReturnOperationEvent(string obj)
        {
            if (motor == null) return;
            List<Point5D> points = new List<Point5D>();
            if (obj == "移动到第一点位置") 
            {
               if( dgv_position_list.SelectedRows.Count>0)
                {
                    Point5D point = new Point5D();
                    var row = dgv_position_list.SelectedRows[0];
                    point.X= float.Parse(row.Cells[2].Value.ToString());
                    point.Y = float.Parse(row.Cells[3].Value.ToString());
                    points.Add(point);
                    motor.LineInterpolation(new string[] { "X1", "Y2" }, points, false) ;
                }
            }
            else if(obj=="移动到第二点位置")
            {
                if (dgv_position_list.SelectedRows.Count > 0)
                {
                    Point5D point = new Point5D();
                    var row = dgv_position_list.SelectedRows[0];
                    point.X = float.Parse(row.Cells[4].Value.ToString());
                    point.Y = float.Parse(row.Cells[5].Value.ToString());
                    points.Add(point);
                    motor.LineInterpolation(new string[] { "X1", "Y2" }, points, false);
                }
            }
            else if(obj=="移动到第三点位置")
            {
                if (dgv_position_list.SelectedRows.Count > 0)
                {
                    Point5D point = new Point5D();
                    var row = dgv_position_list.SelectedRows[0];
                    point.X = float.Parse(row.Cells[6].Value.ToString());
                    point.Y = float.Parse(row.Cells[7].Value.ToString());
                    points.Add(point);
                    motor.LineInterpolation(new string[] { "X1", "Y2" }, points, false);
                }
            }
            else if(obj=="移动到Z点位置")
            {
                var row = dgv_position_list.SelectedRows[0];
                float z = float.Parse(row.Cells[8].Value.ToString());
                motor.PtPMotion("Z3", z, PositionMode.Abs_Location);
            }
        }

        private void Menu_ReturnOperationEvent(string obj)
        {
            if(obj.Equals("映射所有轴"))
            {
               
            }
        }

        private void Tab_axis_parameters_SelectedIndexChanged(object sender, EventArgs e)
        {
            if ((sender as TabControl).TabCount < list2.Count) return;
            tabIndex = tab_axis_parameters.SelectedIndex;
        }

        private void Dgv_position_list_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }
        #region 轴的参数相关

        /// <summary>
        /// 拿到所有卡的索引
        /// </summary>
        private void GetAllCardIndex()
        {
            foreach (string item in lbx_model_list.Items)
            {
                string[] item1 = item.Split('_');
                cmb_card_index.Items.Add(item1[item1.Length-1]);
            }
            if (cmb_card_index.Items.Count > 0) cmb_card_index.SelectedIndex = 0;
        }
        //加载轴的参数
        string cardModel =default(string);
        int tabIndex = 0;
        void LoadCardAxisPara()
        {
       
            var axis_para = new InitializationMotorCardPara().InitialMotorPara();
            if (axis_para.Item1 is null || axis_para.Item2 is null) return;
            listPara = axis_para.Item1;
            if(lbx_model_list.SelectedItems.Count>0)
            {
                cardModel = lbx_model_list.SelectedItems[0].ToString();
            }
            lbx_model_list.Items.Clear();
            string temp = string.Empty;
            axis_para.Item2.ForEach(t =>
            {
                if (t.ToLower() != "test")
                {
                    string s = GetBrandModel(t);
                    if (temp == string.Empty || s != temp)
                    {
                        temp = s;
                        lbx_model_list.Items.Add(s);
                    }
                }

            });
            if (!string.IsNullOrEmpty(cardModel))
                lbx_model_list.SelectedItem=cardModel;
            else
            {
                if(lbx_model_list.Items.Count>0)
                {
                    lbx_model_list.SelectedIndex = 0;
                }
            }
            if(lbx_model_list.SelectedItem!=null)
            GenAxisPara(lbx_model_list.SelectedItem.ToString());
        }
        //生成轴参数
        void GenAxisPara(string card_brand_model)
        {
            tab_axis_parameters.TabPages.Clear();
            list2.Clear();
            string brand = GetBrand(card_brand_model);
            string model=GetModel(card_brand_model);
            lbx_axis_name_index.Items.Clear();
            cmb_axis_name1.Items.Clear();
            if(brand==CardBrand.博派.ToString())
            {
                if(model==CardModel.ETH_NEC_NLM.ToString())
                {
                    List<ETH_NEC_NLM_AxisParameter> axispara=Array.ConvertAll( listPara.FindAll(t => t is ETH_NEC_NLM_AxisParameter).ToArray(),t1=>( ETH_NEC_NLM_AxisParameter)t1).ToList();
                    ETH_NEC_NLM_CommonParameter axiscomm= listPara.Find(t => t is ETH_NEC_NLM_CommonParameter) as ETH_NEC_NLM_CommonParameter;
                    cmb_card_brand.Text = brand;
                    cmb_card_model.Text = model;
                    PropertyGrid grid = GenAxisParametersPropertyGrid(axiscomm.Name);
                    grid.SelectedObject = axiscomm;
                    list2.Add(grid);
                    axispara.ForEach(t =>
                    {
                        PropertyGrid grid1 = GenAxisParametersPropertyGrid(t.AxisName);
                        grid1.SelectedObject = t;
                        list2.Add(grid1);
                        lbx_axis_name_index.Items.Add(t.AxisName);
                        cmb_axis_name1.Items.Add(t.AxisName);
                    });
                    if (cmb_axis_name1.Items.Count > 0)
                    {
                        if (axisName == string.Empty)
                            cmb_axis_name1.SelectedIndex = 0;
                        else
                            cmb_axis_name1.Text = axisName;
                    }
                    AddPropertyGridToTabParameter(list2.ToArray());
                }
                
            }
            else if(brand==CardBrand.雷赛.ToString())
            {

            }
            else if(brand==CardBrand.固高.ToString())
            {

            }
            string index= GetIOIndex(card_brand_model);
            if (!string.IsNullOrEmpty(index))
            {
                Z_IO =cardEnviromental.GetIO(int.Parse(index), IOType.IO专用输入);
                T_IO =cardEnviromental.GetIO(int.Parse(index), IOType.IO通用输入);
                T_IO_out = cardEnviromental.GetIO(int.Parse(index), IOType.IO通用输出);
            }
           
        }
        string GetBrand(string  card_brand_model)
        {
            string brand = RegularExpression.RegexChinese(card_brand_model);
            return brand;
        }
        string GetModel(string card_brand_model)
        {
            string model = RegularExpression.RegexNoChinese(card_brand_model);
            model = RegularExpression.RegexNoChinese(model).Remove(0, 1);
            model = model.Substring(0, model.LastIndexOf("_"));
            return model;
        }
        //拿到板卡品牌与型号
        string GetBrandModel(string card_model)
        {
     
            string model = card_model.Substring(0, card_model.LastIndexOf('_'));
     
            return model;
        }
        //拿到IO文件的索引号
        string GetIOIndex(string card_model)
        {
             if (string.IsNullOrEmpty(card_model)) return string.Empty;
             string model = card_model.Substring(card_model.LastIndexOf('_') + 1);
             return model;
         
        }
        /// <summary>
        /// 卡品牌对应卡型号
        /// </summary>
        /// <param name="brand"></param>
        void ChangeCardModel(string brand)
        {
            cmb_card_model.Items.Clear();
            switch ((CardBrand)Enum.Parse(typeof(CardBrand), cmb_card_brand.Text))
            {
                case CardBrand.雷赛:
                    cmb_card_model.Items.Add(CardModel.DMC2410);
                    cmb_card_model.Items.Add(CardModel.DMC2410B);
                    cmb_card_model.Items.Add(CardModel.DMC2410C);
                    break;
                case CardBrand.博派:
                    cmb_card_model.Items.Add(CardModel.ETH_NEC_NLM);
                    break;
                case CardBrand.固高:
                    cmb_card_model.Items.Add(CardModel.GTS400);
                    break;
            }
            cmb_card_model.SelectedIndex = 0;
        }
        /// <summary>
        /// 轴名称对应轴索引
        /// </summary>
        void AddAxisNameIndex()
        {
            cmb_axis_index.Items.AddRange(new object[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, });
           
            FieldInfo[]fileds= typeof(AxisName).GetFields(System.Reflection.BindingFlags.Public|BindingFlags.Instance);

            foreach (var item in fileds)
            {
                cmb_axis_name.Items.Add(item.Name);
            }
            cmb_axis_name.SelectedIndex = 0;
            cmb_axis_index.SelectedIndex = 0;
        }
        private void cmb_card_brand_SelectedValueChanged(object sender, EventArgs e)
        {
            ChangeCardModel(cmb_card_brand.Text);
        }

        private void bt_del_model_Click(object sender, EventArgs e)
        {
            if(lbx_model_list.SelectedItems.Count>0)
            lbx_model_list.Items.Remove(lbx_model_list.SelectedItems[0]);
        }

        private void bt_add_model_Click(object sender, EventArgs e)
        {
            string brand = cmb_card_brand.Text;
            string model=cmb_card_model.Text;
            if (string.IsNullOrEmpty(brand) || string.IsNullOrEmpty(model)) return;
          
            lbx_model_list.Items.Add(brand + "_" + model+"_"+lbx_model_list.Items.Count.ToString());
            
           
           
        }
        /// <summary>
        /// 切换板卡型号参数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_change_card_model_para_Click(object sender, EventArgs e)
        {
            if (lbx_model_list.SelectedItems.Count <= 0) { DispDynMessage.Disp.ShowInfoTip("请先选择型号", 600);return; }
            GenAxisPara(lbx_model_list.SelectedItems[0].ToString());
        }
        /// <summary>
        /// 删除轴名称与索引
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_del_name_index_Click(object sender, EventArgs e)
        {
            if(lbx_axis_name_index.SelectedItems.Count>0)
                lbx_axis_name_index.Items.Remove(lbx_axis_name_index.SelectedItems[0]);
        }
        /// <summary>
        /// 添加轴名称与索引
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_add_name_index_Click(object sender, EventArgs e)
        {
            string axis_name=cmb_axis_name.Text;
            string index=cmb_axis_index.Text;
            if (lbx_axis_name_index.Items.Contains(axis_name + index)) return;
            object[] obj=new object[lbx_axis_name_index.Items.Count];
            lbx_axis_name_index.Items.CopyTo(obj, 0);
            List<object>list= obj.ToList();
            list.Add(axis_name + index);
            int num=list.Select(t=>RegularExpression.RegexDigit(t.ToString())).ToList().Distinct().Count();
            if (num.Equals(list.Count))
                lbx_axis_name_index.Items.Add(axis_name + index);
            else
                MessageBox.Show("索引号不能重复", "温馨提示");

  
        }
        /// <summary>
        /// 生成板卡参数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_gen_card_axis_para_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("确定要生成轴参数吗", "提示",MessageBoxButtons.OKCancel);
            if(result==DialogResult.OK||result==DialogResult.Yes)
            {
                if (lbx_model_list.SelectedItems.Count == 0)
                {
                    MessageBox.Show("未选中要生成的板卡品牌与型号", "温馨提示");
                    return;
                }

                GenCardAxisParaProperty(lbx_model_list.SelectedItems[0].ToString());
            }
      
        }
     
        void GenCardAxisParaProperty(string brand_model)
        {
            tab_axis_parameters.TabPages.Clear();//先清除一下控件

            list.Clear();
            string brand_model_index = brand_model;
            if (string.IsNullOrEmpty(brand_model_index)) { MessageBox.Show("请先选中板卡型号", "温馨提示"); }
            if (lbx_axis_name_index.Items.Count == 0) { MessageBox.Show("没有生成轴名称与轴索引", "温馨提示"); }
            string brand = RegularExpression.RegexChinese(brand_model_index);//匹配品牌
            string index = brand_model_index.Substring(brand_model_index.LastIndexOf('_') + 1);//匹配索引
            string temp = string.Empty;//声明型号

            string model = string.Empty;
            model = RegularExpression.RegexNoChinese(brand_model_index).Remove(0,1);
            model=model.Substring(0,model.LastIndexOf("_"));


            
            Task.Run(() => MessageBox.Show("正在生成轴参数,请等待......", "温馨提示"));
            //生成各个轴参数
            if (brand == CardBrand.博派.ToString())
            {
                //生成轴的公共参数
                if (model == CardModel.ETH_NEC_NLM.ToString())
                {

                    var axiscommpara = PublicMethod.StringConvertType<ETH_NEC_NLM_CommonParameter>("JGVision.硬件类.运动板卡.博派." + model + "_" + "CommonParameter");
                    axiscommpara.CardBrandName = CardBrand.博派;
                    axiscommpara.CardModelName = CardModel.ETH_NEC_NLM;
                    axiscommpara.CardIndex = ushort.Parse(index);
                    var propertygrid = GenAxisParametersPropertyGrid(axiscommpara.Name);
                    propertygrid.SelectedObject = axiscommpara;
                    list.Add(propertygrid);
                
                }
                foreach (var item in lbx_axis_name_index.Items)
                {
                    string name = RegularExpression.RegexEnglishLetter(item.ToString());

                    if (model == CardModel.ETH_NEC_NLM.ToString())
                    {
                        //生成轴的单个参数
                        var axispara = PublicMethod.StringConvertType<ETH_NEC_NLM_AxisParameter>("JGVision.硬件类.运动板卡.博派." + model + "_" + "AxisParameter");
                        axispara.AxisName = item.ToString();
                        var propertygrid = GenAxisParametersPropertyGrid(name);
                        propertygrid.SelectedObject = axispara;
                        list.Add(propertygrid);
                    
                    }
                }
                AddPropertyGridToTabParameter(list.ToArray());
            }

            else if (brand == CardBrand.雷赛.ToString())
            {
                //生成轴的公共参数
                if (model == CardModel.DMC2410B.ToString() || model == CardModel.DMC2410.ToString() || model == CardModel.DMC2410C.ToString())
                {

                    var axiscommpara = PublicMethod.StringConvertType<DMC2410_CommonParameter>("JGVision.硬件类.运动板卡.雷赛." + model + "_" + "CommonParameter");
                    axiscommpara.CardBrandName = CardBrand.雷赛;
                    axiscommpara.CardModelName = (CardModel)Enum.Parse(typeof(CardModel), model);
                    axiscommpara.CardIndex = ushort.Parse(index);

                    var propertygrid = GenAxisParametersPropertyGrid(axiscommpara.Name);
                    propertygrid.SelectedObject = axiscommpara;
                    list.Add(propertygrid);
                 
                }
                foreach (var item in lbx_axis_name_index.Items)
                {
                    string name = RegularExpression.RegexEnglishLetter(item.ToString());

                    if (model == CardModel.DMC2410.ToString() || model == CardModel.DMC2410B.ToString() || model == CardModel.DMC2410C.ToString())
                    {
                        //生成轴的单个参数
                        var axispara = PublicMethod.StringConvertType<DMC2410_AxisParameter>("JGVision.硬件类.运动板卡.雷赛." + model + "_" + "AxisParameter");
                        axispara.AxisName = item.ToString();
                        var propertygrid = GenAxisParametersPropertyGrid(name);
                        propertygrid.SelectedObject = axispara;
                        list.Add(propertygrid);
                        listPara.Add(axispara);
                    }
                }

                AddPropertyGridToTabParameter(list.ToArray());
            }
            else if (brand == CardBrand.固高.ToString())
            {
                DispDynMessage.Disp.ShowInfoTip("固高板卡暂时没有封装,待后续更新", 600);
                return;
            }


            CusMessageBox.CloseMessageBox(null, "温馨提示");
        }
        /// <summary>
        /// 生成一个PropertyGrid控件
        /// </summary>
        /// <returns></returns>
        PropertyGrid GenAxisParametersPropertyGrid(string name)
        {
            PropertyGrid grid = new PropertyGrid();
            grid.Text = name;
            grid.Dock = DockStyle.Fill;
            return grid;
        }
        /// <summary>
        /// 将PropertyGrid控件添加进TabParameter控件容器内
        /// </summary>
        /// <param name="propertyGrids"></param>
        void AddPropertyGridToTabParameter(params PropertyGrid[] propertyGrids)
        {
            TabPage[]tabPages=new TabPage[propertyGrids.Length];
            for (int i = 0; i < tabPages.Length; i++)
            {
                tabPages[i]=new TabPage();
                tabPages[i].Text= propertyGrids[i].Text;
                tabPages[i].Dock = DockStyle.Fill;
                tabPages[i].Controls.Add(propertyGrids[i]);
            }
            tab_axis_parameters.TabPages.AddRange(tabPages);
        }
        /// <summary>
        /// 保存板卡轴配置参数
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void bt_save_Click(object sender, EventArgs e)
        {
            using (SaveMotorCardPara para=new SaveMotorCardPara())
            {
                List<MotorParaBase> para1 = new List<MotorParaBase>();
                if(list.Count> 0) 
                {
                    list.ForEach(t =>
                    {
                        para1.Add(t.SelectedObject as MotorParaBase);
                    });
                }
                else
                {
                    list2.ForEach(t =>
                    {
                        para1.Add(t.SelectedObject as MotorParaBase);
                    });
                }
                
                bool ret = para.SavePara(SaveMode.Binary_Serializa, para1);
                if (ret)
                {
                    DispDynMessage.Disp.ShowSuccessTip("参数保存成功", 600);
                }
                else
                {
                    DispDynMessage.Disp.ShowErrorTip("参数保存失败", 600);
                }
             
                LoadCardAxisPara();
            }
            tab_axis_parameters.SelectTab(tabIndex);
            
        }
        #endregion

        #region IO相关
        Dictionary<string, List<Label>> dic_disp_position = new Dictionary<string, List<Label>>();
        //生成坐标
        void GenDispPosition()
        {
            if (cmb_axis_name1.Items.Count == 0) return;
            dic_disp_position.Clear();
     
            foreach (var v in cmb_axis_name1.Items)
            {
                string axisname = v.ToString();
                Label[] lbls = new Label[3];
                for(int i = 0;i<lbls.Length;i++)
                {
                    Label lbl=new Label();
                    lbl.Dock= DockStyle.Fill;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.Font = new Font("宋体", 16, FontStyle.Bold);
                    lbl.ForeColor = Color.Green;
                    if (i ==0) {
                        lbl.Text = axisname;
                        lbl.Name = axisname;
                    }
                    if (i == 1) { lbl.Text = "0.0000"; lbl.Name = "position"; }
                    if (i == 2) { lbl.Text = "0.0000"; lbl.Name = "speed"; }
         
                
                    lbls[i] = lbl; 
                }
                dic_disp_position.Add(axisname, lbls.ToList());
        
            }
            int row = 1, col = 0;
            tlp_disp_coord.RowStyles.Insert(0,new RowStyle(SizeType.Percent, 100 / (dic_disp_position.Count + 1) * 100));
            dic_disp_position.ForEach(x =>
            {               
                x.Value.ForEach(x1 =>
                {
                    tlp_disp_coord.Controls.Add(x1, col, row);
                    col++;
                });
                col = 0;
                tlp_disp_coord.RowStyles.Insert(row, new RowStyle(SizeType.Percent, 100 / (dic_disp_position.Count + 1) * 100));
           
                row++;
            });

        }
        Dictionary<string, List<Label>> dic_disp_Zio = new Dictionary<string, List<Label>>();
        void GenDispZIO()
        {
            if (Z_IO.Count == 0) return;
            foreach (string v in cmb_axis_name1.Items)
            {
                string axisname = v.ToString();
                Dictionary<string,string> tempdic= Z_IO.Where(k => k.Key.Contains(axisname)).ToDictionary(key => key.Key, valeu => valeu.Value);
                List<Label>list=new List<Label>();
                Label lbl = new Label();
                lbl.Dock = DockStyle.Fill;
                lbl.TextAlign = ContentAlignment.MiddleCenter;
                lbl.Font = new Font("宋体", 16, FontStyle.Bold);
                lbl.ForeColor = Color.Green;
                lbl.Name = axisname;
                lbl.Text = axisname;
                list.Add(lbl);
                tempdic.ForEach(t =>
                {
                    string sign = string.Empty;
                    if(t.Key.Contains("正限位"))
                    {
                        sign = "正限位";
                    }
                    else if (t.Key.Contains("原点"))
                    {
                        sign = "原点";
                    }
                    else if (t.Key.Contains("负限位"))
                    {
                        sign = "负限位";
                    }
                    Label lbl1 = new Label();
                    lbl1.Dock = DockStyle.Fill;
                    lbl1.TextAlign = ContentAlignment.MiddleCenter;
                    lbl1.Font = new Font("宋体", 16, FontStyle.Bold);
                    lbl1.BackColor = Color.Green;
                    lbl1.Name =axisname+ sign;
                    lbl1.Tag = t.Value;
                    list.Add(lbl1);
                });
                dic_disp_Zio.Add(v, list);
            }
            int row = 1, col = 0;
            tlp_disp_zio.RowStyles.Insert(0, new RowStyle(SizeType.Percent, 100 / (dic_disp_Zio.Count + 1) * 100));
            dic_disp_Zio.ForEach(x =>
            {
                x.Value.ForEach(x1 =>
                {
                    tlp_disp_zio.Controls.Add(x1, col, row);
                    col++;
                });
                col = 0;
                tlp_disp_zio.RowStyles.Insert(row, new RowStyle(SizeType.Percent, 100 / (dic_disp_Zio.Count + 1) * 100));

                row++;
            });
        }
        Dictionary<string,List<Label>>dic_disp_Tio= new Dictionary<string,List<Label>>();
        void GenDispTIO()
        {
            if (T_IO.Count == 0) return;
            T_IO.ForEach(t =>
            {

                if (t.Value != "专用口")
                {
                    List<Label> list = new List<Label>();
                    Label lbl = new Label();
                    lbl.Dock = DockStyle.Fill;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.Font = new Font("宋体", 16, FontStyle.Bold);
                    lbl.ForeColor = Color.Green;
                    lbl.Name = t.Key;
                    lbl.Text = t.Key;
                    list.Add(lbl);
                    Label lbl1 = new Label();
                    lbl1.Dock = DockStyle.Fill;
                    lbl1.TextAlign = ContentAlignment.MiddleCenter;
                    lbl1.Font = new Font("宋体", 16, FontStyle.Bold);
                    lbl1.ForeColor = Color.Green;
                    lbl1.Name = t.Value;
                    lbl1.Text = t.Value;
                    list.Add(lbl1);
                    Label lbl2 = new Label();
                    lbl2.Dock = DockStyle.Fill;
                    lbl2.TextAlign = ContentAlignment.MiddleCenter;
                    lbl2.Font = new Font("宋体", 16, FontStyle.Bold);
                    lbl2.BackColor = Color.Green;
                    list.Add(lbl2);
                    dic_disp_Tio.Add(t.Key, list);
                }
            });
            int row = 1, col = 0;
            tlp_disp_tio.RowStyles.Insert(0, new RowStyle(SizeType.Percent, 100 / (dic_disp_Tio.Count + 1) * 100));
            dic_disp_Tio.ForEach(x =>
            {
                x.Value.ForEach(x1 =>
                {
                    tlp_disp_tio.Controls.Add(x1, col, row);
                    col++;
                });
                col = 0;
                tlp_disp_tio.RowStyles.Insert(row, new RowStyle(SizeType.Percent, 100 / (dic_disp_Tio.Count + 1) * 100));

                row++;
            });
        }
        Dictionary<string, List<Label>> dic_disp_Tio_out = new Dictionary<string, List<Label>>();
        void GenDispTIO_Out()
        {
            if (T_IO_out.Count == 0) return;
            T_IO_out.ForEach(t =>
            {

                if (t.Value != "专用口")
                {
                    List<Label> list = new List<Label>();
                    Label lbl = new Label();
                    lbl.Dock = DockStyle.Fill;
                    lbl.TextAlign = ContentAlignment.MiddleCenter;
                    lbl.Font = new Font("宋体", 16, FontStyle.Bold);
                    lbl.ForeColor = Color.Green;
                    lbl.Name = t.Key;
                    lbl.Text = t.Key;
                    list.Add(lbl);
                    Label lbl1 = new Label();
                    lbl1.Dock = DockStyle.Fill;
                    lbl1.TextAlign = ContentAlignment.MiddleCenter;
                    lbl1.Font = new Font("宋体", 16, FontStyle.Bold);
                    lbl1.ForeColor = Color.Green;
                    lbl1.Name = t.Value;
                    lbl1.Text = t.Value;
                    list.Add(lbl1);
                    Label lbl2 = new Label();
                    lbl2.Dock = DockStyle.Fill;
                    lbl2.TextAlign = ContentAlignment.MiddleCenter;
                    lbl2.Font = new Font("宋体", 16, FontStyle.Bold);
                    lbl2.BackColor = Color.Green;
                    list.Add(lbl2);
                    dic_disp_Tio_out.Add(t.Key, list);
                }
            });
            int row = 1, col = 0;
            tlp_disp_io_out.RowStyles.Insert(0, new RowStyle(SizeType.Percent, 100 / (dic_disp_Tio_out.Count + 1) * 100));
            dic_disp_Tio_out.ForEach(x =>
            {
                x.Value.ForEach(x1 =>
                {
                    tlp_disp_io_out.Controls.Add(x1, col, row);
                    col++;
                });
                col = 0;
                tlp_disp_io_out.RowStyles.Insert(row, new RowStyle(SizeType.Percent, 100 / (dic_disp_Tio_out.Count + 1) * 100));

                row++;
            });
        }
        #endregion

        #region 添加与保存坐标点相关
        //添加保存坐标点

        private void bt_clear_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("确定要全部清除坐标数据吗?","温馨提示")==DialogResult.OK)
            {
                dgv_position_list.Rows.Clear();
            }
           
        }
        private void bt_del_position_Click(object sender, EventArgs e)
        {
            if (dgv_position_list.SelectedRows.Count > 0)
                dgv_position_list.Rows.Remove(dgv_position_list.SelectedRows[0]);
        }
        private void bt_add_one_row_Click(object sender, EventArgs e)
        {
            int row = dgv_position_list.RowCount + 1;
            dgv_position_list.Rows.Add(row, "");
            dgv_position_list.Rows[row - 1].Cells[1].Value = TrajectoryType.直线.ToString();
            dgv_position_list.Rows[row-1].Selected = true;
        }
        private void bt_add_position_Click(object sender, EventArgs e)
        {
            if(dgv_position_list.SelectedRows.Count == 0)
            {
                DispDynMessage.Disp.ShowInfoTip("请先选择添加坐标的行", 600);
                return;
            }
            var row=dgv_position_list.SelectedRows[0];
            if (row.Cells[2].Value == null || row.Cells[3].Value==null)
            {
                string xpos= dic_disp_position[cmb_axis_name1.Items[0].ToString()].Find(t => t.Name == "position").Text;
                string ypos= dic_disp_position[cmb_axis_name1.Items[1].ToString()].Find(t => t.Name == "position").Text;
                dgv_position_list.Rows[row.Index].SetValues(row.Index, row.Cells[1].Value, xpos, ypos);
            }
            else if (row.Cells[4].Value == null || row.Cells[5].Value == null)
            {
                string xpos = dic_disp_position[cmb_axis_name1.Items[0].ToString()].Find(t => t.Name == "position").Text;
                string ypos = dic_disp_position[cmb_axis_name1.Items[1].ToString()].Find(t => t.Name == "position").Text;
                dgv_position_list.Rows[row.Index].SetValues(row.Index, row.Cells[1].Value,row.Cells[2].Value,row.Cells[3].Value,xpos, ypos);
            }
            else if (row.Cells[6].Value == null || row.Cells[7].Value == null)
            {
                string xpos = dic_disp_position[cmb_axis_name1.Items[0].ToString()].Find(t => t.Name == "position").Text;
                string ypos = dic_disp_position[cmb_axis_name1.Items[1].ToString()].Find(t => t.Name == "position").Text;
                dgv_position_list.Rows[row.Index].SetValues(row.Index, row.Cells[1].Value, row.Cells[2].Value,row.Cells[3].Value,row.Cells[4].Value,row.Cells[5].Value,xpos, ypos);
            }
            else if (row.Cells[8].Value == null)
            {
                string xpos = dic_disp_position[cmb_axis_name1.Items[2].ToString()].Find(t => t.Name == "position").Text;
                dgv_position_list.Rows[row.Index].SetValues(row.Index, row.Cells[1].Value, row.Cells[2].Value, row.Cells[3].Value, row.Cells[4].Value, row.Cells[5].Value, row.Cells[6].Value, row.Cells[7].Value, xpos); ;
            }
        }
        private void bt_import_cad_Click(object sender, EventArgs e)
        {

        }
        private void bt_save_pos_point_Click(object sender, EventArgs e)
        {
            //保存坐标点 xml序列化
            TestPoints test = new TestPoints();
            foreach (DataGridViewRow row in dgv_position_list.Rows)
            {
                Points point = new Points();
                point.num = int.Parse(row.Cells[0].Value.ToString());
                point.trajectoryType = row.Cells[1].Value.ToString();
                point.onepoint=new PointF(float.Parse(row.Cells[2].Value.ToString()), float.Parse(row.Cells[3].Value.ToString()));
                point.twopoint = new PointF(float.Parse(row.Cells[4].Value.ToString()), float.Parse(row.Cells[5].Value.ToString()));
              
                if(row.Cells[6].Value !=null&& row.Cells[7].Value!=null)
                point.threepoint = new PointF(float.Parse(row.Cells[6].Value?.ToString()), float.Parse(row.Cells[7].Value?.ToString()));

                point.zpoint = float.Parse(row.Cells[8].Value?.ToString());
                test.points.Add(point);
            }
           bool ret= new SaveMotorCardPara().SaveTestPoint(SaveMode.Xml,test,test.GetType());
           if (ret)
            {
                DispDynMessage.Disp.ShowInfoTip("坐标保存成功", 600);
            }
            else
            {
                DispDynMessage.Disp.ShowInfoTip("坐标保存失败", 600);
            }
        }
        //读取测试坐标
        void ReadTestPoints()
        {
            object obj = new SaveMotorCardPara().ReadTestPoint(SaveMode.Xml, typeof(TestPoints));
            if(obj != null)
            {
                dgv_position_list.Rows.Clear();
                TestPoints test=obj as TestPoints;
                test.points.ForEach(p =>
                {
                   dgv_position_list.Rows.Add(p.num,p.trajectoryType,p.onepoint.X,p.onepoint.Y,p.twopoint.X,p.twopoint.Y,p.threepoint.X,p.threepoint.Y,p.zpoint);

                });
            }
        }


        #endregion

        #region 运动相关
        //实时临控原点 限位 其它IO
        SynchronizationContext syn = null;
        void MonitorIO()
        {
            while (motor.IsConnect())
            {              
                dic_disp_Zio.ForEach(d =>
                {
                    try
                    {
                        //------------------监控正限位------------------------
                        string axisname = d.Key;
                        Label label = d.Value.Find(t => RegularExpression.RegexChinese(t.Name) == "正限位");
                        if (motor == null) return;
                        bool ret = motor.IsPel(RegularExpression.RegexNoChinese(label.Name));
                        if (ret)
                        {
                            label.BackColor = Color.Red;
                        }
                        else { label.BackColor = Color.Green; }
                        //------------------监控负限位------------------------
                        string axisname1 = d.Key;
                        Label label1 = d.Value.Find(t => RegularExpression.RegexChinese(t.Name) == "负限位");
                        if (motor == null) return;
                        bool ret1 = motor.IsNel(RegularExpression.RegexNoChinese(label1.Name));
                        if (ret1)
                        {
                            label1.BackColor = Color.Red;
                        }
                        else { label1.BackColor = Color.Green; }
                        //------------------监控原点位------------------------
                        string axisname2 = d.Key;
                        Label label2 = d.Value.Find(t => RegularExpression.RegexChinese(t.Name) == "原点");
                        if (motor == null) return;
                        bool ret2 = motor.IsHome(RegularExpression.RegexNoChinese(label2.Name));
                        if (ret2)
                        {
                            label2.BackColor = Color.Red;
                        }
                        else { label2.BackColor = Color.Green; }
                        //------------------监控其它IO------------------------

                    }
                    catch { return; }

                });
                //------------------监控坐标与速度--------------------------
                dic_disp_position.ForEach(p =>
                {
                    try
                    {
                        Label label = p.Value.Find(t => t.Name == "position");
                        label.Text = motor.GetCurrentInsPos(p.Key).ToString();

                        Label label1 = p.Value.Find(t => t.Name == "speed");
                        label1.Text = motor.GetCurrentInsSpeed(p.Key).ToString();
                    }catch { return; }
                });
                Thread.Sleep(2);
            }
            motor = null;
        }
        MotorBase motor = null;
        private void JogMove(object sender, MouseEventArgs e)
        {
            if (motor == null) return;
            if((sender as Button).Name== "bt_jog_pos")//正方向
            {
                motor.JogMotion(cmb_axis_name1.Text,MotionDir.Positive,e.Button==MouseButtons.Left?1:0.5);
            }
            else//负方向
            {
                motor.JogMotion(cmb_axis_name1.Text, MotionDir.Negative, e.Button == MouseButtons.Left ? 1 : 0.5);
            }
        }

        private void JogStop(object sender, MouseEventArgs e)
        {
            if (motor == null) return;
            motor.JogStopMotion(cmb_axis_name1.Text);
        }

        private void bt_location_Click(object sender, EventArgs e)
        {
            if (motor == null) return;
            if(rdb_abs.Checked)
            {
                motor.PtPMotion(cmb_axis_name1.Text, double.Parse(txb_distance.Text), PositionMode.Abs_Location) ;
            }
            else
            {
                motor.PtPMotion(cmb_axis_name1.Text, double.Parse(txb_distance.Text), PositionMode.Rela_Location);
            }
        }

        private void bt_single_home_Click(object sender, EventArgs e)
        {
            if (motor == null) return;
            Task.Run(() => motor.Home(cmb_axis_name1.Text));
        }

        private void bt_all_home_Click(object sender, EventArgs e)
        {
            if (motor == null) return;
            foreach (var item in cmb_axis_name1.Items)
            {
                Task.Run(() => motor.Home(item.ToString()));
            }
        }
        //回原停止
        private void bt_home_stop_Click(object sender, EventArgs e)
        {
            if (motor == null) return;

            foreach (var item in cmb_axis_name1.Items)
            {
                bool ret = motor.HomeStop(cmb_axis_name1.Text);
                
            
            }


        }
        private void bt_open_card_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(cmb_card_index.Text)) return;
            MotorBase motor1 = null;
            if(motor==null)
            {
                 motor1 = cardEnviromental.GetMotorInstance(int.Parse(cmb_card_index.Text));
                if (motor1 == null)
                {
                    DispDynMessage.Disp.ShowWarningTip("打开板卡失败", 600);
                    return;
                }
            }

            motor = motor1;
            motor.ConnectCard();
            if(motor.IsConnect())//如果板卡己经连接上
            {
                motor = motor1;
                bt_open_card.Enabled = false;
                bt_close_card.Enabled = true;
                bt_ret_card.Enabled = true;
                DispDynMessage.Disp.ShowWarningTip("打开板卡成功", 600);
                new Thread(() => MonitorIO()) { IsBackground=true}.Start();
            }
            else { motor = null; }
        }
   
        private void bt_ret_card_Click(object sender, EventArgs e)
        {
            if (motor == null) return;
            if (MessageBox.Show("确定要复位板卡吗,复位板卡会将设置的参数恢复到出厂设置","温馨提示") == DialogResult.OK)
            {
                bool ret = motor.ResetCard();
                if (ret)
                {
                    DispDynMessage.Disp.ShowWarningTip("复位板卡成功", 600);
                }
                else
                {
                    DispDynMessage.Disp.ShowWarningTip("复位板卡失败", 600);
                }
            }
        }

        private void bt_close_card_Click(object sender, EventArgs e)
        {
            if (motor == null) return;
            bool ret=motor.DisconnectCard();
            if (ret)
            {
                bt_open_card.Enabled = true;
                bt_close_card.Enabled = false;
                bt_ret_card.Enabled = false;
                DispDynMessage.Disp.ShowWarningTip("关闭板卡成功", 600);
            }
            else
            {
                DispDynMessage.Disp.ShowWarningTip("关闭板卡失败", 600);
            }
        }
        ManualResetEvent pasue = new ManualResetEvent(true);
        private void bt_start_Click(object sender, EventArgs e)
        {
            if (motor == null) return;
            bt_start.Enabled = false;
            bt_pause.Enabled = true;
            bt_stop.Enabled = true;
            stop = false;
            Task.Factory.StartNew(new Action(()=> Run()),TaskCreationOptions.LongRunning);

        }

        private void bt_pause_Click(object sender, EventArgs e)
        {
            if (motor == null) return;
            if(bt_pause.Text.Equals("暂 停"))
            {
                stop = true;
                bt_start.Enabled = false;
                bt_pause.Enabled = true;
                bt_stop.Enabled = false;
                pasue.Reset();
            }
            else
            {
                bt_start.Enabled = false;
                bt_pause.Enabled = true;
                bt_stop.Enabled = true;
                stop = false;
                pasue.Set();
            }
           bt_pause.Text= bt_pause.Text.Equals("暂 停") ? "复 位" : "暂 停";
        }

        private void bt_stop_Click(object sender, EventArgs e)
        {
            if (motor == null) return;
            stop = true;
            motor.EmergencyStop();
            bt_start.Enabled = true;
            bt_pause.Enabled = false;
            bt_stop.Enabled = false;
           
        }

        private void bt_emg_Click(object sender, EventArgs e)
        {
            if (motor == null) return;
            stop = true;
            motor.EmergencyStop();
        }
        //运行轨迹
        bool stop=default(bool);
        void Run()
        {
           
            int loop = 0;
            do
            {
                List<Point5D> points = new List<Point5D>();
                loop = 0;
                foreach (DataGridViewRow item in dgv_position_list.Rows)
                {
                    if (stop) return;
                    points.Clear();

                    if (item.Cells[1].Value.ToString() == TrajectoryType.直线.ToString())
                    {
                        dgv_position_list.Rows[loop].Selected = false;

                        Point5D p5d = new Point5D();
                        p5d.X = double.Parse(item.Cells[2].Value.ToString());
                        p5d.Y = double.Parse(item.Cells[3].Value.ToString());
                        points.Add(p5d);


                        Point5D p5d1 = new Point5D();
                        p5d1.X = double.Parse(item.Cells[4].Value.ToString());
                        p5d1.Y = double.Parse(item.Cells[5].Value.ToString());
                        points.Add(p5d1);

                    }
                    else if (item.Cells[1].Value.ToString() == TrajectoryType.圆弧.ToString())
                    {
                        dgv_position_list.Rows[loop].Selected = false;

                        Point5D p5d = new Point5D();
                        p5d.X = double.Parse(item.Cells[2].Value.ToString());
                        p5d.Y = double.Parse(item.Cells[3].Value.ToString());
                        points.Add(p5d);


                        Point5D p5d1 = new Point5D();
                        p5d1.X = double.Parse(item.Cells[4].Value.ToString());
                        p5d1.Y = double.Parse(item.Cells[5].Value.ToString());
                        points.Add(p5d1);


                        Point5D p5d2 = new Point5D();
                        p5d2.X = double.Parse(item.Cells[6].Value.ToString());
                        p5d2.Y = double.Parse(item.Cells[7].Value.ToString());
                        points.Add(p5d2);
                    }

                    dgv_position_list.Rows[loop == 0 ? loop : loop - 1].DefaultCellStyle.BackColor = Color.White;
                    dgv_position_list.Rows[loop].DefaultCellStyle.BackColor = Color.Red;
              
                    pasue.WaitOne();
                    if (item.Cells[1].Value.ToString() == TrajectoryType.直线.ToString())
                    {
                        pasue.WaitOne();
                        motor.PtPMotion("Z3", float.Parse(item.Cells[8].Value?.ToString()), PositionMode.Abs_Location);
                        motor.LineInterpolation(new string[] { "X1", "Y2" }, points, true);
                        pasue.WaitOne();
                    }
                    else if (item.Cells[1].Value.ToString() == TrajectoryType.圆弧.ToString())
                    {
                        pasue.WaitOne();
                        motor.PtPMotion("Z3", float.Parse(item.Cells[8].Value?.ToString()), PositionMode.Abs_Location);
                        motor.ArcInterpolation(new string[] { "X1", "Y2" }, points, ArcDiretion.CCW, true);
                        pasue.WaitOne();
                    }
                    dgv_position_list.Rows[loop].DefaultCellStyle.BackColor = Color.White;
                    loop++;
                }
         
            } while (ckb_is_loop.Checked);



        }
        private void cmb_axis_name1_TextChanged(object sender, EventArgs e)
        {
            axisName = cmb_axis_name1.Text;
        }


        #endregion

        private void ControlCard_Frm_FormClosed(object sender, FormClosedEventArgs e)
        {
            if (motor == null) return;
            motor.DisconnectCard();
        }
    }
    /// <summary>
    /// 测试用的坐标类,主要用于存储XYZ的坐标点
    /// </summary>
    [XmlRoot("TestPoints")]
    public class TestPoints
    {
        [XmlArrayItem]
        public List<Points> points=new List<Points>();
    }
    [XmlRoot("Points")]
    public class Points
    {
        [XmlElement("坐标行号")]
        public int num;
        [XmlElement("轨迹类型")]
        public string trajectoryType;
        [XmlElement("第一点坐标")]
        public PointF onepoint;
        [XmlElement("第二点坐标")]
        public PointF twopoint;
        [XmlElement("第三点坐标")]
        public PointF threepoint;
        [XmlElement("Z坐标")]
        public float zpoint;

    }
}
