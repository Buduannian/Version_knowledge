using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;


namespace JGVision.自定义控件类.Combox添加Treeview
{
    public class TreeViewComboBox:System.Windows.Forms.ComboBox
    {
        private ToolStripControlHost treeViewHost;
        private ToolStripDropDown dropDown;
        private TreeView treeView;
        public TreeViewComboBox()
        {
            this.DropDownHeight = 1; // 隐藏原生下拉
            this.DropDownStyle = ComboBoxStyle.DropDown;
            this.Font = new Font("宋体", 12);
            this.ForeColor = Color.Black;
            this.DrawMode = DrawMode.Normal;
            // 创建 TreeView
            treeView = new TreeView
            {
                BorderStyle = BorderStyle.None,
                ShowLines = true,
                ShowRootLines = true,
                CheckBoxes = false, // 可选：是否显示复选框
                Dock = DockStyle.Fill,
                ItemHeight = 20,
                Size = new Size(this.Width, this.Height + 10),
                Font = new Font("宋体", 12),
            
            };

            treeView.AfterSelect += (s, e) =>
            {
         
                this.Text = e.Node.FullPath;       
                dropDown.Close();

            };
 

        // 创建下拉容器
        treeViewHost = new ToolStripControlHost(treeView);
            dropDown = new ToolStripDropDown
            {
                AutoSize = false,
                Margin = Padding.Empty,
                Padding = Padding.Empty,
                Size=new Size(200, 200),
                
            };
            dropDown.Items.Add(treeViewHost);
        }
        protected override void OnDrawItem(DrawItemEventArgs e)
        {
            e.DrawBackground();
            if (e.Index >= 0) return; // 忽略默认项绘制

            // 手动绘制当前文本
            using (var brush = new SolidBrush(e.ForeColor))
            {
                e.Graphics.DrawString(Text, e.Font, brush, e.Bounds);
            }
            e.DrawFocusRectangle();
        }
        protected override void OnDropDown(EventArgs e)
        {
            base.OnDropDown(e);

            // 设置下拉框大小
            treeViewHost.Size = new Size(this.DropDownWidth - 2, 200); // 自定义高度
            
            // 显示下拉框
            dropDown.Show(this, 0, this.Height);
            
        }
        // 公开 TreeView 属性以便外部访问
        public TreeView TreeViewControl => treeView;
        public ToolStripDropDown DrowDown => dropDown;

        private string _text = string.Empty;
        public override string Text
        {
            get => _text;
            set
            {
                if (_text != value)
                {
                    _text = value;
                    base.Text = value; // 设置基类的Text，用于显示
                    Text = value;           // 尝试根据文本选中TreeView中的节点
                    if (treeView != null && treeView.Nodes.Count > 0)
                    {
                        // 查找匹配的节点，这里使用FullPath匹配（也可以根据需求调整）
                        TreeNode foundNode = FindNodeByFullPath(treeView.Nodes, value);
                        if (foundNode != null)
                        {
                            treeView.SelectedNode = foundNode;
                        }
                    }
                }
            }
        }
        // 递归查找节点
        private TreeNode FindNodeByFullPath(TreeNodeCollection nodes, string fullPath)
        {
            foreach (TreeNode node in nodes)
            {
                if (node.FullPath == fullPath)
                    return node;
                var found = FindNodeByFullPath(node.Nodes, fullPath);
                if (found != null)
                    return found;
            }
            return null;
        }
    }
}
