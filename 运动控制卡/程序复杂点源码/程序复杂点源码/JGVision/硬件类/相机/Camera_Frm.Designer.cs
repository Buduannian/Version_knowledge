namespace JGVision.硬件类.相机
{
    partial class Camera_Frm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.lbl_disp_freq = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.hbar_exposure = new System.Windows.Forms.HScrollBar();
            this.bt_open_camera = new System.Windows.Forms.Button();
            this.hbar_gain = new System.Windows.Forms.HScrollBar();
            this.bt_close_camera = new System.Windows.Forms.Button();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.bt_search_camera = new System.Windows.Forms.Button();
            this.cmb_device = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cmb_brand = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.dgv_camera_list = new System.Windows.Forms.DataGridView();
            this.Column1 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column2 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column3 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column4 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column5 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column6 = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.Column7 = new System.Windows.Forms.DataGridViewComboBoxColumn();
            this.bt_soft_trigger = new System.Windows.Forms.Button();
            this.halconDIspImage1 = new JGVision.自定义控件类.自定义图像显示控件.HalconDIspImage();
            this.bt_save_para = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_camera_list)).BeginInit();
            this.SuspendLayout();
            // 
            // splitContainer1
            // 
            this.splitContainer1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.halconDIspImage1);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.bt_save_para);
            this.splitContainer1.Panel2.Controls.Add(this.lbl_disp_freq);
            this.splitContainer1.Panel2.Controls.Add(this.label5);
            this.splitContainer1.Panel2.Controls.Add(this.groupBox2);
            this.splitContainer1.Panel2.Controls.Add(this.bt_search_camera);
            this.splitContainer1.Panel2.Controls.Add(this.cmb_device);
            this.splitContainer1.Panel2.Controls.Add(this.label2);
            this.splitContainer1.Panel2.Controls.Add(this.cmb_brand);
            this.splitContainer1.Panel2.Controls.Add(this.label1);
            this.splitContainer1.Panel2.Controls.Add(this.groupBox1);
            this.splitContainer1.Size = new System.Drawing.Size(1276, 558);
            this.splitContainer1.SplitterDistance = 482;
            this.splitContainer1.TabIndex = 0;
            // 
            // lbl_disp_freq
            // 
            this.lbl_disp_freq.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.lbl_disp_freq.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.lbl_disp_freq.Location = new System.Drawing.Point(62, 416);
            this.lbl_disp_freq.Name = "lbl_disp_freq";
            this.lbl_disp_freq.Size = new System.Drawing.Size(205, 26);
            this.lbl_disp_freq.TabIndex = 12;
            this.lbl_disp_freq.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label5.Location = new System.Drawing.Point(14, 423);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(42, 14);
            this.label5.TabIndex = 11;
            this.label5.Text = "帧率:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.bt_soft_trigger);
            this.groupBox2.Controls.Add(this.hbar_exposure);
            this.groupBox2.Controls.Add(this.bt_open_camera);
            this.groupBox2.Controls.Add(this.hbar_gain);
            this.groupBox2.Controls.Add(this.bt_close_camera);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.groupBox2.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox2.Location = new System.Drawing.Point(0, 452);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(788, 104);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "操作相机";
            // 
            // hbar_exposure
            // 
            this.hbar_exposure.LargeChange = 1;
            this.hbar_exposure.Location = new System.Drawing.Point(331, 33);
            this.hbar_exposure.Name = "hbar_exposure";
            this.hbar_exposure.Size = new System.Drawing.Size(202, 24);
            this.hbar_exposure.TabIndex = 10;
            this.hbar_exposure.Scroll += new System.Windows.Forms.ScrollEventHandler(this.hbar_exposure_Scroll);
            // 
            // bt_open_camera
            // 
            this.bt_open_camera.Location = new System.Drawing.Point(194, 71);
            this.bt_open_camera.Name = "bt_open_camera";
            this.bt_open_camera.Size = new System.Drawing.Size(95, 30);
            this.bt_open_camera.TabIndex = 1;
            this.bt_open_camera.Text = "打开相机";
            this.bt_open_camera.UseVisualStyleBackColor = true;
            this.bt_open_camera.Click += new System.EventHandler(this.bt_open_camera_Click);
            // 
            // hbar_gain
            // 
            this.hbar_gain.LargeChange = 1;
            this.hbar_gain.Location = new System.Drawing.Point(62, 33);
            this.hbar_gain.Name = "hbar_gain";
            this.hbar_gain.Size = new System.Drawing.Size(205, 24);
            this.hbar_gain.TabIndex = 9;
            this.hbar_gain.Scroll += new System.Windows.Forms.ScrollEventHandler(this.hbar_gain_Scroll);
            // 
            // bt_close_camera
            // 
            this.bt_close_camera.Location = new System.Drawing.Point(307, 71);
            this.bt_close_camera.Name = "bt_close_camera";
            this.bt_close_camera.Size = new System.Drawing.Size(95, 30);
            this.bt_close_camera.TabIndex = 0;
            this.bt_close_camera.Text = "关闭相机";
            this.bt_close_camera.UseVisualStyleBackColor = true;
            this.bt_close_camera.Click += new System.EventHandler(this.bt_close_camera_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label4.Location = new System.Drawing.Point(286, 38);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(42, 14);
            this.label4.TabIndex = 8;
            this.label4.Text = "曝光:";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label3.Location = new System.Drawing.Point(14, 38);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(42, 14);
            this.label3.TabIndex = 7;
            this.label3.Text = "增益:";
            // 
            // bt_search_camera
            // 
            this.bt_search_camera.Location = new System.Drawing.Point(539, 374);
            this.bt_search_camera.Name = "bt_search_camera";
            this.bt_search_camera.Size = new System.Drawing.Size(87, 32);
            this.bt_search_camera.TabIndex = 5;
            this.bt_search_camera.Text = "搜索相机";
            this.bt_search_camera.UseVisualStyleBackColor = true;
            this.bt_search_camera.Click += new System.EventHandler(this.bt_search_camera_Click);
            // 
            // cmb_device
            // 
            this.cmb_device.FormattingEnabled = true;
            this.cmb_device.Location = new System.Drawing.Point(331, 380);
            this.cmb_device.Name = "cmb_device";
            this.cmb_device.Size = new System.Drawing.Size(202, 20);
            this.cmb_device.TabIndex = 4;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label2.Location = new System.Drawing.Point(286, 383);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(42, 14);
            this.label2.TabIndex = 3;
            this.label2.Text = "驱动:";
            // 
            // cmb_brand
            // 
            this.cmb_brand.FormattingEnabled = true;
            this.cmb_brand.Location = new System.Drawing.Point(62, 380);
            this.cmb_brand.Name = "cmb_brand";
            this.cmb_brand.Size = new System.Drawing.Size(205, 20);
            this.cmb_brand.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.label1.Location = new System.Drawing.Point(14, 383);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(42, 14);
            this.label1.TabIndex = 1;
            this.label1.Text = "品牌:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.dgv_camera_list);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Top;
            this.groupBox1.Font = new System.Drawing.Font("宋体", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(134)));
            this.groupBox1.Location = new System.Drawing.Point(0, 0);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(788, 356);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "相机设备清单";
            // 
            // dgv_camera_list
            // 
            this.dgv_camera_list.AllowUserToAddRows = false;
            this.dgv_camera_list.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgv_camera_list.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_camera_list.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.Column1,
            this.Column2,
            this.Column3,
            this.Column4,
            this.Column5,
            this.Column6,
            this.Column7});
            this.dgv_camera_list.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgv_camera_list.Location = new System.Drawing.Point(3, 19);
            this.dgv_camera_list.Name = "dgv_camera_list";
            this.dgv_camera_list.RowHeadersVisible = false;
            this.dgv_camera_list.RowTemplate.Height = 23;
            this.dgv_camera_list.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv_camera_list.Size = new System.Drawing.Size(782, 334);
            this.dgv_camera_list.TabIndex = 0;
            // 
            // Column1
            // 
            this.Column1.FillWeight = 60F;
            this.Column1.HeaderText = "相机编号";
            this.Column1.Name = "Column1";
            // 
            // Column2
            // 
            this.Column2.FillWeight = 80F;
            this.Column2.HeaderText = "品牌";
            this.Column2.Name = "Column2";
            // 
            // Column3
            // 
            this.Column3.FillWeight = 80F;
            this.Column3.HeaderText = "驱动";
            this.Column3.Name = "Column3";
            // 
            // Column4
            // 
            this.Column4.FillWeight = 120F;
            this.Column4.HeaderText = "型号";
            this.Column4.Name = "Column4";
            // 
            // Column5
            // 
            this.Column5.HeaderText = "增益范围";
            this.Column5.Name = "Column5";
            // 
            // Column6
            // 
            this.Column6.HeaderText = "曝光范围";
            this.Column6.Name = "Column6";
            // 
            // Column7
            // 
            this.Column7.FillWeight = 80F;
            this.Column7.HeaderText = "采集模式";
            this.Column7.Items.AddRange(new object[] {
            "Continue ",
            "SoftTrigger ",
            "HardTrigger"});
            this.Column7.Name = "Column7";
            this.Column7.Resizable = System.Windows.Forms.DataGridViewTriState.True;
            this.Column7.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.Automatic;
            // 
            // bt_soft_trigger
            // 
            this.bt_soft_trigger.Location = new System.Drawing.Point(419, 71);
            this.bt_soft_trigger.Name = "bt_soft_trigger";
            this.bt_soft_trigger.Size = new System.Drawing.Size(95, 30);
            this.bt_soft_trigger.TabIndex = 11;
            this.bt_soft_trigger.Text = "软触发";
            this.bt_soft_trigger.UseVisualStyleBackColor = true;
            this.bt_soft_trigger.Click += new System.EventHandler(this.bt_soft_trigger_Click);
            // 
            // halconDIspImage1
            // 
            this.halconDIspImage1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.halconDIspImage1.Location = new System.Drawing.Point(0, 0);
            this.halconDIspImage1.Name = "halconDIspImage1";
            this.halconDIspImage1.Size = new System.Drawing.Size(480, 556);
            this.halconDIspImage1.TabIndex = 0;
            // 
            // bt_save_para
            // 
            this.bt_save_para.Location = new System.Drawing.Point(539, 409);
            this.bt_save_para.Name = "bt_save_para";
            this.bt_save_para.Size = new System.Drawing.Size(87, 30);
            this.bt_save_para.TabIndex = 12;
            this.bt_save_para.Text = "保存相机参数";
            this.bt_save_para.UseVisualStyleBackColor = true;
            this.bt_save_para.Click += new System.EventHandler(this.bt_save_para_Click);
            // 
            // Camera_Frm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1276, 558);
            this.Controls.Add(this.splitContainer1);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "Camera_Frm";
            this.Text = "相机设备配置";
            this.Load += new System.EventHandler(this.Camera_Frm_Load);
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_camera_list)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.DataGridView dgv_camera_list;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button bt_open_camera;
        private System.Windows.Forms.Button bt_close_camera;
        private System.Windows.Forms.Button bt_search_camera;
        private System.Windows.Forms.ComboBox cmb_device;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cmb_brand;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.HScrollBar hbar_gain;
        private System.Windows.Forms.HScrollBar hbar_exposure;
        private System.Windows.Forms.Label lbl_disp_freq;
        private System.Windows.Forms.Label label5;
        private 自定义控件类.自定义图像显示控件.HalconDIspImage halconDIspImage1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column1;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column2;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column3;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column4;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column5;
        private System.Windows.Forms.DataGridViewTextBoxColumn Column6;
        private System.Windows.Forms.DataGridViewComboBoxColumn Column7;
        private System.Windows.Forms.Button bt_soft_trigger;
        private System.Windows.Forms.Button bt_save_para;
    }
}