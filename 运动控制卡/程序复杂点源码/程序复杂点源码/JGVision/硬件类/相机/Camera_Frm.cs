using JGVision.弹窗;
using JGVision.硬件类.运动板卡;
using JGVision.自定义控件类;

using JGVision.逻辑模块类.保存硬件参数;
using JGVision.逻辑模块类.初始化硬件参数;
using Sunny.UI.Win32;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JGVision.硬件类.相机
{
    public partial class Camera_Frm : Form
    {
    
        public Camera_Frm()
        {
            InitializeComponent();
        }
        private static Camera_Frm instance = null;
        Camera camera = null;//声明一个基类实例
        public static Camera_Frm Instance
        {
            get
            {
                if (instance == null || instance.IsDisposed)
                {
                    return instance = new Camera_Frm();
                }
                return instance;
            }
        }
  
        private void Camera_Frm_Load(object sender, EventArgs e)
        {
            cmb_device.Items.AddRange(new object[] { CameraDriver.GenICamTL, CameraDriver.GigEvision2, CameraDriver.MVision,CameraDriver.DirectShow });
            cmb_device.SelectedIndex = 2;
            cmb_brand.Items.AddRange(new object[] { CameraBrand.海康,CameraBrand.映美精,CameraBrand.大恒,CameraBrand.巴士勒 });
            cmb_brand.SelectedIndex = 0;

            var v = new CustomContextMenuStrip(dgv_camera_list,new string[] { "删除选中行", "全部删除" });
            v.ReturnOperationEvent += V_ReturnOperationEvent;//注册快捷菜单事件
            dgv_camera_list.DataError += Dgv_camera_list_DataError;
            bt_close_camera.Enabled = false;
            halconDIspImage1.FreqEvent += Disp_FreqEvent;

            dgv_camera_list.Rows.Clear();
            List<CameraParamet>list= new initializationCameraPara().InitialCameraPara();
            
            foreach (var item in list)
            {
                dgv_camera_list.Rows.Add(item.cameraNum, item.cameraBrand, item.cameraDriver, item.cameraType, item.gainRange, item.exposeRange, item.acquisitionMode);
            }
        }

        private void Disp_FreqEvent(double obj)
        {
            lbl_disp_freq.Text =Math.Round( obj,6).ToString();
        }

        private void Dgv_camera_list_DataError(object sender, DataGridViewDataErrorEventArgs e)
        {
            e.Cancel = true;
        }

        private void V_ReturnOperationEvent(string obj)
        {
            if (obj.Equals("全部删除"))
            {
                dgv_camera_list.Rows.Clear();
            }
            else if (obj.Equals("删除选中行"))
            {
                if (dgv_camera_list.SelectedRows.Count > 0)
                {
                    dgv_camera_list.Rows.Remove(dgv_camera_list.SelectedRows[0]);
                }
            }
        }

        void LoadCameras()
        {

        }
        List<string> cameraList = null;//相机清单
        private void bt_search_camera_Click(object sender, EventArgs e)
        {
            CameraBrand cameraBrand = (CameraBrand)Enum.Parse(typeof(CameraBrand), cmb_brand.Text);
            if(cameraList == null)cameraList=new List<string>();
            switch (cameraBrand)
            {
                case CameraBrand.海康:
                    string[] s = new HikCamera_ETH(null).SearchCameraType(cmb_device.Text);
                    if(s!=null)
                    cameraList .AddRange(s);
                    break;
                case CameraBrand.映美精:
                    string[] s1 = new ImagingSourceCamera_USB(null).SearchCameraType(cmb_device.Text);
                    if (s1 != null)
                        cameraList .AddRange(s1);
                    break;
                case CameraBrand.大恒:
                    string[] s2 = new DaHengCamera(null).SearchCameraType(cmb_device.Text);
                    if (s2 != null)
                    cameraList.AddRange(s2);
                    break;
                case CameraBrand.迈德威视:
                    string[] s3 = new DaHengCamera(null).SearchCameraType(cmb_device.Text);
                    if (s3 != null)
                        cameraList.AddRange(s3);
                    break;
                case CameraBrand.大华:
                    string[] s4 = new DaHengCamera(null).SearchCameraType(cmb_device.Text);
                    if (s4 != null)
                        cameraList.AddRange(s4);
                    break;
            }
            //去掉重复的元素
            cameraList = cameraList.ToArray().Distinct().ToList();
            if (camera != null || cameraList.Count != 0)
            {
                foreach (var item in cameraList)
                {
                    int row = dgv_camera_list.Rows.Count;
                    dgv_camera_list.Rows.Add();
                    dgv_camera_list.Rows[row].Cells[0].Value = row;
                    dgv_camera_list.Rows[row].Cells[1].Value = cmb_brand.Text;
                    dgv_camera_list.Rows[row].Cells[2].Value = cmb_device.Text;
                    dgv_camera_list.Rows[row].Cells[3].Value = item;
                    dgv_camera_list.Rows[row].Cells[6].Value = AcquisitionMode.Continue.ToString();
                }
            }
            else
            {
                DispDynMessage.Disp.ShowInfoTip("获取相机失败", 600);
            }
        }

        private void bt_open_camera_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgv_camera_list.Rows.Count == 0) return;
                if (dgv_camera_list.SelectedRows.Count == 0) return;
                DataGridViewRow row = dgv_camera_list.SelectedRows[0];
                CameraBrand cameraBrand = (CameraBrand)Enum.Parse(typeof(CameraBrand), row.Cells[1].Value.ToString());
                string drive = row.Cells[2].Value.ToString();
                string type = row.Cells[3].Value.ToString();
                AcquisitionMode mode = (AcquisitionMode)Enum.Parse(typeof(AcquisitionMode), row.Cells[6].Value is null ? AcquisitionMode.Continue.ToString() : row.Cells[6].Value.ToString());
                bool open = default(bool);
                switch (cameraBrand)
                {
                    case CameraBrand.海康:
                        camera = new HikCamera_ETH(null);
                        open = camera.OpenCamera(drive, type);
                        break;
                    case CameraBrand.映美精:
                        camera = new ImagingSourceCamera_USB(null);
                        open=camera.OpenCamera(drive, type);
                        break;

                }
                if (open)
                {
                    try
                    {                            
                        double[] gain = camera.GetCamerParameterRange(CameraParameter.Gain);
                        double[] exposure = camera.GetCamerParameterRange(CameraParameter.Exposure);
                        if (gain == null || exposure == null)
                        {
                            DispDynMessage.Disp.ShowSuccessTip("打开相机失败", 600);
                            return;
                        }
                        DispDynMessage.Disp.ShowSuccessTip("打开相机成功", 600);
                        bt_open_camera.Enabled = false;
                        bt_close_camera.Enabled = true;
                        row.Cells[4].Value = Math.Round(gain[0], 1) + ":" + Math.Round(gain[1], 1);
                        row.Cells[5].Value = Math.Round(exposure[0], 1) + ":" + Math.Round(exposure[1], 1);
                        hbar_gain.Minimum = (int)(gain[0]);
                        hbar_gain.Maximum = (int)(gain[1]);
                        hbar_gain.Value = (int)((gain[1] + gain[0]) / 2);
                        hbar_exposure.Minimum = (int)(exposure[0]);
                        hbar_exposure.Maximum = (int)(exposure[1]);
                        hbar_exposure.Value = (int)((exposure[1] + exposure[0]) / 2);

                        if (mode.Equals(AcquisitionMode.Continue))
                        {
                            camera.SetCameraAcquisitionMode(AcquisitionMode.Continue);
                            new Thread(() => camera.RealAcquisitionImage(true)) { IsBackground = true }.Start();

                        }
                        else if (mode.Equals(AcquisitionMode.HardTrigger))
                        {
                            camera.SetCameraAcquisitionMode(AcquisitionMode.HardTrigger);
                            new Thread(() => camera.HardAcquisitionImage()) { IsBackground = true }.Start();
                        }
                        else if (mode.Equals(AcquisitionMode.SoftTrigger))
                        {
                            camera.SetCameraAcquisitionMode(AcquisitionMode.SoftTrigger);
                            new Thread(() => camera.SoftAcquisitionImage()) { IsBackground = true }.Start();
                        }
                        halconDIspImage1.RegisterCameraCallBackEvent<Camera>(camera);
                    }
                    catch { return; }
                }
                else
                {
                    DispDynMessage.Disp.ShowInfoTip("打开相机失败", 600);
                    return;
                }
            }
            catch (Exception error) { DispDynMessage.Disp.ShowInfoTip(error.Message.ToString(), 600); return; }
        }
        private void bt_close_camera_Click(object sender, EventArgs e)
        {
            if(camera==null) return;
            bool ret=camera.CloseCamera();
            if (ret)
            {
                halconDIspImage1.StopCount();
                bt_open_camera.Enabled = true;
                bt_close_camera.Enabled = false;
                camera = null;
            }
        }
        private void hbar_gain_Scroll(object sender, ScrollEventArgs e)
        {
            if (camera == null) return;
            camera.SetCameraParameter(CameraParameter.Gain,hbar_gain.Value);
        }

        private void hbar_exposure_Scroll(object sender, ScrollEventArgs e)
        {
            if(camera == null) return;
            camera.SetCameraParameter(CameraParameter.Exposure,hbar_exposure.Value);
        }

        private void bt_soft_trigger_Click(object sender, EventArgs e)
        {

            if(camera is ImagingSourceCamera_USB)
            {
                camera.SoftAcquisitionImage(false);
            }
        }
        //保存相机参数
        private void bt_save_para_Click(object sender, EventArgs e)
        {
            if (dgv_camera_list.Rows.Count == 0) return;
            List<CameraParamet>list=new List<CameraParamet>();
            foreach ( DataGridViewRow row in dgv_camera_list.Rows)
            {
                CameraParamet para = new CameraParamet();
                para.cameraNum = int.Parse(row.Cells[0].Value?.ToString());
                para.cameraBrand = (CameraBrand)Enum.Parse(typeof(CameraBrand), row.Cells[1].Value?.ToString());
                para.cameraDriver = (CameraDriver)Enum.Parse(typeof(CameraDriver), row.Cells[2].Value?.ToString());
                para.cameraType = (row.Cells[3].Value?.ToString());
                para.gainRange = row.Cells[4].Value?.ToString();
                para.exposeRange = row.Cells[5].Value?.ToString();
                para.acquisitionMode=(AcquisitionMode)Enum.Parse(typeof(AcquisitionMode), row.Cells[6].Value?.ToString());
                list.Add(para);
            }
            bool ret=new SaveCameraPara().SavePara(SaveMode.Binary_Serializa, list); 
            if(ret)
            {
                DispDynMessage.Disp.ShowSuccessTip("相机参数保存成功", 600);
            }
            else
            {
                DispDynMessage.Disp.ShowSuccessTip("相机参数保存失败", 600);
            }
        }
    }
}
