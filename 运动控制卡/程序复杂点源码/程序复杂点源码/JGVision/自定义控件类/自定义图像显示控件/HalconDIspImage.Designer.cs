namespace JGVision.自定义控件类.自定义图像显示控件
{
    partial class HalconDIspImage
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
            this.hwind = new HalconDotNet.HWindowControl();
            this.SuspendLayout();
            // 
            // hwind
            // 
            this.hwind.BackColor = System.Drawing.Color.Black;
            this.hwind.BorderColor = System.Drawing.Color.Black;
            this.hwind.Dock = System.Windows.Forms.DockStyle.Fill;
            this.hwind.ImagePart = new System.Drawing.Rectangle(0, 0, 640, 480);
            this.hwind.Location = new System.Drawing.Point(0, 0);
            this.hwind.Name = "hwind";
            this.hwind.Size = new System.Drawing.Size(455, 328);
            this.hwind.TabIndex = 0;
            this.hwind.WindowSize = new System.Drawing.Size(455, 328);
            // 
            // HalconDIspImage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.hwind);
            this.Name = "HalconDIspImage";
            this.Size = new System.Drawing.Size(455, 328);
            this.Load += new System.EventHandler(this.HalconDIspImage_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private HalconDotNet.HWindowControl hwind;
    }
}
