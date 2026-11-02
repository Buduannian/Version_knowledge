using Sunny.UI;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
namespace JGVision.弹窗
{
    class DispDynMessage : UIPage
    {
        private static DispDynMessage disp = null;
        public static DispDynMessage Disp
        {
            get
            {
                try
                {
                    return (disp is null || disp.IsDisposed) ? disp = new DispDynMessage() : disp;
                }
                catch { return new DispDynMessage(); }
            }
        }
        public new void Close()
        {

            base.Close();
            base.Dispose();

        }
    }
    class DispCustomMessage : Sunny.UI.UIForm
    {
        private static DispCustomMessage disp = null;
        public static bool isOpen = false;
        public static DispCustomMessage Disp
        {
            get
            {
                try
                {
                    return (disp is null || disp.IsDisposed) ? disp = new DispCustomMessage() : disp;

                }
                catch { return new DispCustomMessage(); }
            }
        }

        /// <summary>
        /// 自定义弹窗
        /// </summary>
        /// <param name="title"></param>
        /// <param name="message"></param>
        /// <param name="time">秒</param>
        public void Show(string title, string message, int time = 0)
        {

            this.TopLevel = true;
            this.TopMost = true;
            this.ShowTitle = false;

            this.Width = 800;
            this.Height = 200;


            FontFamily[] v = FontFamily.Families;
            Label label1 = new Label();
            label1.Text = title;
            label1.Dock = DockStyle.Fill;
            label1.BackColor = Color.Green;
            label1.ForeColor = Color.Blue;

            Label label2 = new Label();
            label2.Text = message;

            label2.Dock = DockStyle.Fill;
            label2.BackColor = Color.Red;


            label2.ForeColor = Color.Blue;


            label2.Font = label1.Font = new Font(v[78], 26, FontStyle.Bold);

            label1.TextAlign = label2.TextAlign = ContentAlignment.MiddleCenter;

            TableLayoutPanel panel = new TableLayoutPanel();
            panel.RowCount = 2;
            panel.ColumnCount = 1;
            panel.Dock = DockStyle.Fill;

            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 30));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 70));

            panel.Controls.Add(label1);

            panel.Controls.Add(label2);


            this.BackColor = Color.FromArgb(30, 30, 60);
            this.Visible = true;
            this.TopLevel = true;
            this.TopMost = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ShowInTaskbar = false;
            this.Controls.Add(panel);

            this.Show();

            this.Refresh();
            if (time != 0)
            {
                Stopwatch watch = new Stopwatch();
                watch.Restart();
                do
                {
                    Application.DoEvents();

                }
                while (watch.ElapsedMilliseconds <= time * 1000);
                watch.Stop();
                this.Close();
            }
        }


        public void Show(string title, string message, int time = 0, int width = 200, int height = 100, float fontsize = 10)
        {
            try
            {
                isOpen = true;
                this.ShowTitle = true;
                this.Width = width;
                this.Height = height;
                this.Text = "提示";
                this.MaximizeBox = false;
                this.MinimizeBox = false;

                FontFamily[] v = FontFamily.Families;
                Label label1 = new Label();
                label1.Text = title;
                label1.Dock = DockStyle.Fill;
                label1.BackColor = Color.Green;
                label1.ForeColor = Color.Blue;
                this.FormClosed += DispCustomMessage_FormClosed;
                Label label2 = new Label();
                label2.Text = message;

                label2.Dock = DockStyle.Fill;
                label2.BackColor = Color.Red;


                label2.ForeColor = Color.Blue;


                label2.Font = label1.Font = new Font(v[78], fontsize, FontStyle.Bold);

                label1.TextAlign = label2.TextAlign = ContentAlignment.MiddleCenter;

                TableLayoutPanel panel = new TableLayoutPanel();
                panel.RowCount = 2;
                panel.ColumnCount = 1;
                panel.Dock = DockStyle.Fill;

                panel.RowStyles.Add(new RowStyle(SizeType.Percent, 30));
                panel.RowStyles.Add(new RowStyle(SizeType.Percent, 70));

                panel.Controls.Add(label1);

                panel.Controls.Add(label2);


                this.BackColor = Color.FromArgb(30, 30, 60);
                this.Visible = true;
                this.TopLevel = true;
                this.TopMost = true;
                this.StartPosition = FormStartPosition.CenterScreen;
                this.ShowInTaskbar = false;
                this.Controls.Add(panel);
                this.Show();
                this.Refresh();
                if (time != 0)
                {
                    Stopwatch watch = new Stopwatch();
                    watch.Restart();
                    do
                    {
                        Application.DoEvents();

                    }
                    while (watch.ElapsedMilliseconds <= time * 1000);
                    watch.Stop();
                    this.Close();
                }
            }
            catch { return; }
        }

        private void DispCustomMessage_FormClosed(object sender, FormClosedEventArgs e)
        {
            isOpen = false;
        }

        TextBox txbBox = null;
        string InputValue => txbBox.Text;

        public static event Action TriggerOpenFunEvent = null;
        public static event Action TriggerOpenCalibFunEvent = null;
        /// <summary>
        /// 显示密码弹框
        /// </summary>
        public void ShowPassWordPop(string title, int time = 0, int width = 200, int height = 100, float fontsize = 10)
        {

            this.ShowTitle = false;
            this.Width = width;
            this.Height = height;

            FontFamily[] v = FontFamily.Families;
            Label label1 = new Label();
            label1.Text = title;
            label1.Dock = DockStyle.Fill;
            label1.BackColor = Color.Green;
            label1.ForeColor = Color.Blue;

            TextBox txb = new TextBox();

            txb.Name = "txb_password";
            txb.Dock = DockStyle.Fill;
            txb.BackColor = Color.Red;


            txb.ForeColor = Color.Blue;


            txb.Font = label1.Font = new Font(v[78], fontsize, FontStyle.Bold);

            label1.TextAlign = ContentAlignment.MiddleCenter;

            txb.TextAlign = HorizontalAlignment.Center;
            txbBox = txb;
            txbBox.Focus();
            UISymbolButton bt = new UISymbolButton();
            bt.Name = "bt_confirm";
            bt.Size = new Size(40, 30);
            //bt.Location = new Point(this.Width / 2 - bt.Width / 2, bt.Location.Y);
            bt.Text = "确 定";
            bt.FillColor = Color.FromArgb(50, 50, 50);
            bt.SymbolColor = Color.White;
            bt.Symbol = 61528;
            bt.RectColor = Color.FromArgb(80, 80, 80);
            bt.Dock = DockStyle.Fill;
            //bt.Click += Bt_Click;

            TableLayoutPanel panel = new TableLayoutPanel();
            panel.RowCount = 3;
            panel.ColumnCount = 1;
            panel.Dock = DockStyle.Fill;

            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 30));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 35));
            panel.RowStyles.Add(new RowStyle(SizeType.Percent, 35));

            panel.Controls.Add(label1);

            panel.Controls.Add(txb);
            txb.TabIndex = 0;
            txb.Focus();
            panel.Controls.Add(bt);
            this.BackColor = Color.FromArgb(30, 30, 60);
            this.Visible = true;
            this.TopLevel = true;
            this.TopMost = true;
            this.StartPosition = FormStartPosition.CenterScreen;
            this.ShowInTaskbar = false;
            this.Controls.Add(panel);
            this.Show();
            this.Refresh();
            if (time != 0)
            {
                Stopwatch watch = new Stopwatch();
                watch.Restart();
                do
                {
                    Application.DoEvents();

                }
                while (watch.ElapsedMilliseconds <= time * 1000);
                watch.Stop();
                this.Close();
            }
        }

        //private void Bt_Click(object sender, EventArgs e)
        //{
        //    if (string.IsNullOrEmpty(txbBox.Text))
        //    {
        //        this.Close();
        //        return;
        //    }
        //    if (new AppConfig().ReadAppConfig("厂商更改功能权限密码") == txbBox.Text.Trim())
        //    {

        //        TriggerOpenFunEvent?.BeginInvoke(null, null);
        //        txbBox.Text = null;
        //        this.Close();
        //    }
        //    else if (new AppConfig().ReadAppConfig("厂商标定权限密码") == txbBox.Text.Trim())
        //    {
        //        TriggerOpenCalibFunEvent?.BeginInvoke(null, null);
        //        txbBox.Text = null;
        //        this.Close();
        //    }
        //    else
        //    {
        //        MessageBox.Show(this, "密码错误", "温馨提示");
        //        this.Close();
        //    }
        //}

        public new void Close()
        {
            base.Close();

        }
    }
}
