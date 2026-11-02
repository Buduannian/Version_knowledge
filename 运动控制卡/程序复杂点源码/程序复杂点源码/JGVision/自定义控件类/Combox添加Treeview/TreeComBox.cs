using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace JGVision.自定义控件类.Combox添加Treeview
{
    public partial class TreeComBox : UserControl
    {
        public TreeComBox()
        {
            InitializeComponent();
            this.Load += TreeComBox_Load;
        }
        public TreeViewComboBox treeCombo = null;
        private void TreeComBox_Load(object sender, EventArgs e)
        {
            treeCombo = new TreeViewComboBox
            {
                Width = this.Width,
                Height = this.Height,
                Dock = DockStyle.Fill,
                
            };

        
        }
        public void AddTreeNode()
        {
            // 添加树节点
            treeCombo.TreeViewControl.Size = new Size(treeCombo.Width, 200);

            treeCombo.TreeViewControl.Nodes.Add("根节点");
            treeCombo.TreeViewControl.Nodes[0].Nodes.Add("子节点1");
            treeCombo.TreeViewControl.Nodes[0].Nodes.Add("子节点2");
            treeCombo.TreeViewControl.Nodes[0].Nodes[1].Nodes.Add("孙节点");

            treeCombo.TreeViewControl.ExpandAll(); // 展开所有节点

            Controls.Add(treeCombo);
        }



        // 添加设计时支持的方法
        public void AddRootNode(string text)
        {
            treeCombo.TreeViewControl.Nodes.Add(text);
        }

        public void AddChildNode(string parentPath, string text)
        {
            var node = FindNodeByPath(null, parentPath);
            if (node != null)
            {
                node.Nodes.Add(text);
            }
        }
        // 根据路径选择节点
        private void SelectNodeByPath(string path)
        {
            if (string.IsNullOrEmpty(path)) return;

            // 查找匹配路径的节点
            TreeNode foundNode = null;
            foreach (TreeNode node in treeCombo.TreeViewControl.Nodes)
            {
                foundNode = FindNodeByPath(node, path);
                if (foundNode != null) break;
            }

            if (foundNode != null)
            {
                treeCombo.TreeViewControl.SelectedNode = foundNode;
                treeCombo.TreeViewControl.Focus();
            }
        }

        // 递归查找节点
        private TreeNode FindNodeByPath(TreeNode parent, string path)
        {
            if (parent.FullPath == path) return parent;

            foreach (TreeNode node in parent.Nodes)
            {
                var result = FindNodeByPath(node, path);
                if (result != null) return result;
            }

            return null;
        }
    }
}
