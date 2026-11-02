namespace JGVision.自定义控件类.自定义图像显示控件
{
    partial class HDraw
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            this.ptb_hdraw = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.ptb_hdraw)).BeginInit();
            this.SuspendLayout();
            // 
            // ptb_hdraw
            // 
            this.ptb_hdraw.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ptb_hdraw.Location = new System.Drawing.Point(0, 0);
            this.ptb_hdraw.Name = "ptb_hdraw";
            this.ptb_hdraw.Size = new System.Drawing.Size(740, 603);
            this.ptb_hdraw.TabIndex = 0;
            this.ptb_hdraw.TabStop = false;
            // 
            // HDraw
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.DimGray;
            this.Controls.Add(this.ptb_hdraw);
            this.Name = "HDraw";
            this.Size = new System.Drawing.Size(740, 603);
            this.Load += new System.EventHandler(this.HDraw_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ptb_hdraw)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.PictureBox ptb_hdraw;
    }
}
