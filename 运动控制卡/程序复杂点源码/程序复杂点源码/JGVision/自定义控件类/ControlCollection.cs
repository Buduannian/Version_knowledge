using Sunny.UI;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Web;

using System.Windows.Forms;

namespace JGVision.自定义控件类
{

    public class CustomContextMenuStrip:ContextMenuStrip
    {
        public event Action<string> ReturnOperationEvent = null;
        Control control = null;
        public CustomContextMenuStrip( Control control1,Image[]images, params string[]context)
        {
            for (int i=0;i<images.Length;i++)
            {
                this.Items.Add(context[i], images[i]);
                this.Items.Add("-");
            }
       
            control =control1;
            control.ContextMenuStrip = this;

            this.ItemClicked += CustomContextMenuStrip_ItemClicked;
        }
        public CustomContextMenuStrip(Control control1,params string[] itemname)
        {
            foreach (var item in itemname)
            {
                this.Items.Add(item);
                this.Items.Add("-");
            }
            this.Items.RemoveAt(this.Items.Count - 1);
            control = control1;
            control.ContextMenuStrip = this;
            control = control1;
            this.ItemClicked += CustomContextMenuStrip_ItemClicked;
        }
        private void CustomContextMenuStrip_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            ReturnOperationEvent?.Invoke(e.ClickedItem.ToString());
        }
    }
    public class CustomDataGridView:UIDataGridView
    {
        public CustomDataGridView(string fistname="序号", params string[]column_name)
        {
            
            this.BackgroundColor = Color.FromArgb(30, 30, 60);
            this.Dock = DockStyle.Fill;
            this.CellBorderStyle = DataGridViewCellBorderStyle.Sunken;
            this.SelectionMode= DataGridViewSelectionMode.FullRowSelect;

            this.MultiSelect = false;
            this.AutoSize = true;
            this.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Style = UIStyle.Custom;
            this.StyleCustomMode = true;
            this.BorderStyle = BorderStyle.FixedSingle;
            this.RowHeadersVisible = false;
            this.ForeColor = Color.Blue;
            this.BackgroundColor = Color.FromArgb(30, 30, 40);
            this.Columns.Add("",string.IsNullOrEmpty(fistname)?"序号":fistname);
            this.RowTemplate.Height = 20;
            foreach (var item in column_name)
            {
                this.Columns.Add("", item.ToString());
                
            }
            this.Visible = true;
            new  CustomContextMenuStrip(this);
        }
    }
    public class CustomToolTip:UIToolTip
    {
        Control toopControl = null;
        UIToolTip toolTip = null;
        string message = string.Empty;
        public CustomToolTip(Control toop,params string[] context)
        {
            toolTip = new UIToolTip();
            toopControl= toop;
            context.ForEach(item =>  message += item + Environment.NewLine);
        
            toolTip.AutoSize = true;
       
            toopControl.MouseEnter += ToopControl_MouseEnter;
        }
        Dictionary<Control,UIToolTip>dic = new Dictionary<Control,UIToolTip>();
        public CustomToolTip(Control[] toops, string[]context)
        {
            for (int k=0;k<toops.Length;k++)
            {
                toolTip=new UIToolTip();
                toolTip.Tag = k;
                toolTip.AutoSize = true;
                message = context[k] +Environment.NewLine;
                toops[k].MouseEnter+=ToopControls_MouseEnter;

                toops[k].Tag = message;
                dic.Add(toops[k], toolTip);
            }
        }
        UIToolTip toolTip1 = null;
        public void ToopControls_MouseEnter(object sender,EventArgs e)
        {
            var v = dic.Where(item => item.Key.Equals(sender)).ToDictionary(p => p.Key, p1 => p1.Value).ToList()[0];
            v.Value.SetToolTip(v.Key, v.Key.Tag.ToString());
        }
        private void ToopControl_MouseEnter(object sender, EventArgs e)
        {
            toolTip.SetToolTip(toopControl, message);
        }
    }
}
