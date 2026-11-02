using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JGVision.自定义控件类.控件折叠
{
    public partial class CollapsiblePanel : UserControl
    {
        private bool isCollapsed = false;//是否折叠
        private int expandedHeight;//panel展开时的高度
        public CollapsiblePanel()
        {
            InitializeComponent();
            // 保存展开时的高度（即设计时的高度）
            expandedHeight = this.Height;
        }

        [Browsable(true)]
        [Category("Appearance")]
        [Description("The text displayed on the header button.")]
        public string HeaderText
        {
            get { return bt_expand.Text; }
            set { bt_expand.Text = value; }
        }
        [Browsable(false)]
        public bool IsCollapsed
        {
            get { return isCollapsed; }
            set
            {
                if (isCollapsed != value)
                {
                    ToggleCollapse();
                }
            }
        }
        private void ToggleCollapse()
        {
            isCollapsed = !isCollapsed;
            if (isCollapsed)
            {
                // 折叠：隐藏内容面板，并将高度设置为按钮的高度
                pl_expand.Visible = false;
                this.Height = bt_expand.Height;
            }
            else
            {
                // 展开：显示内容面板，并恢复高度
                pl_expand.Visible = true;
                this.Height = expandedHeight;
            }
            // 可选：更改按钮文本以表示状态
            bt_expand.Text = isCollapsed ? "+ " + HeaderText.TrimStart('+', '-', ' ') : "- " + HeaderText.TrimStart('+', '-', ' ');
        }

        private void CollapsiblePanel_Load(object sender, EventArgs e)
        {
            bt_expand.Click += Bt_expand_Click;
        }

        private void Bt_expand_Click(object sender, EventArgs e)
        {
            ToggleCollapse();
        }
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            // 如果设计时高度为0，则使用当前高度（避免在设计时被折叠）
            if (DesignMode)
            {
                expandedHeight = this.Height;
            }
        }
    }
}
