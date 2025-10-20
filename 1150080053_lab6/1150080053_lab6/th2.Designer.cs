using System.Drawing;
using System.Windows.Forms;

namespace _1150080053_lab6
{
    partial class th2
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.lsvNXB = new System.Windows.Forms.ListView();
            this.grpInput = new System.Windows.Forms.GroupBox();
            this.txtDiaChi = new System.Windows.Forms.TextBox();
            this.txtTen = new System.Windows.Forms.TextBox();
            this.txtMa = new System.Windows.Forms.TextBox();
            this.lblDiaChi = new System.Windows.Forms.Label();
            this.lblTen = new System.Windows.Forms.Label();
            this.lblMa = new System.Windows.Forms.Label();
            this.btnThem = new System.Windows.Forms.Button();
            this.grpList.SuspendLayout();
            this.grpInput.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(0, 0);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(784, 40);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Thêm dữ liệu";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // grpList
            // 
            this.grpList.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Bottom)
                                | AnchorStyles.Left)));
            this.grpList.Controls.Add(this.lsvNXB);
            this.grpList.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.grpList.Location = new System.Drawing.Point(12, 48);
            this.grpList.Name = "grpList";
            this.grpList.Padding = new Padding(8, 6, 8, 8);
            this.grpList.Size = new System.Drawing.Size(460, 401);
            this.grpList.TabIndex = 1;
            this.grpList.TabStop = false;
            this.grpList.Text = "Danh sách nhà xuất bản:";
            // 
            // lsvNXB
            // 
            this.lsvNXB.Dock = DockStyle.Fill;
            this.lsvNXB.FullRowSelect = true;
            this.lsvNXB.GridLines = true;
            this.lsvNXB.HideSelection = false;
            this.lsvNXB.Location = new System.Drawing.Point(8, 20);
            this.lsvNXB.MultiSelect = false;
            this.lsvNXB.Name = "lsvNXB";
            this.lsvNXB.Size = new System.Drawing.Size(444, 373);
            this.lsvNXB.TabIndex = 0;
            this.lsvNXB.UseCompatibleStateImageBehavior = false;
            this.lsvNXB.View = View.Details;   // cột sẽ thêm trong code-behind
            // 
            // grpInput
            // 
            this.grpInput.Anchor = ((AnchorStyles)(((AnchorStyles.Top | AnchorStyles.Bottom)
                                | AnchorStyles.Right)));
            this.grpInput.Controls.Add(this.txtDiaChi);
            this.grpInput.Controls.Add(this.txtTen);
            this.grpInput.Controls.Add(this.txtMa);
            this.grpInput.Controls.Add(this.lblDiaChi);
            this.grpInput.Controls.Add(this.lblTen);
            this.grpInput.Controls.Add(this.lblMa);
            this.grpInput.Controls.Add(this.btnThem);
            this.grpInput.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.grpInput.Location = new System.Drawing.Point(490, 48);
            this.grpInput.Name = "grpInput";
            this.grpInput.Padding = new Padding(10);
            this.grpInput.Size = new System.Drawing.Size(282, 401);
            this.grpInput.TabIndex = 2;
            this.grpInput.TabStop = false;
            this.grpInput.Text = "Thông tin nhập liệu:";
            // 
            // txtDiaChi
            // 
            this.txtDiaChi.Location = new System.Drawing.Point(96, 120);
            this.txtDiaChi.MaxLength = 500;
            this.txtDiaChi.Name = "txtDiaChi";
            this.txtDiaChi.Size = new System.Drawing.Size(170, 21);
            this.txtDiaChi.TabIndex = 3;
            // 
            // txtTen
            // 
            this.txtTen.Location = new System.Drawing.Point(96, 82);
            this.txtTen.MaxLength = 100;
            this.txtTen.Name = "txtTen";
            this.txtTen.Size = new System.Drawing.Size(170, 21);
            this.txtTen.TabIndex = 2;
            // 
            // txtMa
            // 
            this.txtMa.Location = new System.Drawing.Point(96, 44);
            this.txtMa.MaxLength = 10;
            this.txtMa.Name = "txtMa";
            this.txtMa.Size = new System.Drawing.Size(170, 21);
            this.txtMa.TabIndex = 1;
            // 
            // lblDiaChi
            // 
            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Location = new System.Drawing.Point(16, 123);
            this.lblDiaChi.Name = "lblDiaChi";
            this.lblDiaChi.Size = new System.Drawing.Size(47, 15);
            this.lblDiaChi.TabIndex = 0;
            this.lblDiaChi.Text = "Địa chỉ:";
            // 
            // lblTen
            // 
            this.lblTen.AutoSize = true;
            this.lblTen.Location = new System.Drawing.Point(16, 85);
            this.lblTen.Name = "lblTen";
            this.lblTen.Size = new System.Drawing.Size(56, 15);
            this.lblTen.TabIndex = 0;
            this.lblTen.Text = "Tên NXB:";
            // 
            // lblMa
            // 
            this.lblMa.AutoSize = true;
            this.lblMa.Location = new System.Drawing.Point(16, 47);
            this.lblMa.Name = "lblMa";
            this.lblMa.Size = new System.Drawing.Size(52, 15);
            this.lblMa.TabIndex = 0;
            this.lblMa.Text = "Mã NXB:";
            // 
            // btnThem
            // 
            this.btnThem.BackColor = Color.FromArgb(198, 239, 206);  // xanh nhạt như ảnh
            this.btnThem.FlatStyle = FlatStyle.Flat;
            this.btnThem.Location = new System.Drawing.Point(19, 170);
            this.btnThem.Name = "btnThem";
            this.btnThem.Size = new System.Drawing.Size(247, 40);
            this.btnThem.TabIndex = 4;
            this.btnThem.Text = "Thêm nhà xuất bản";
            this.btnThem.UseVisualStyleBackColor = false;
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);
            // 
            // ThucHanh2
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(784, 461);
            this.Controls.Add(this.grpInput);
            this.Controls.Add(this.grpList);
            this.Controls.Add(this.lblTitle);
            this.MinimumSize = new System.Drawing.Size(800, 500);
            this.Name = "ThucHanh2";
            this.StartPosition = FormStartPosition.CenterScreen;
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.ThucHanh2_Load);
            this.grpList.ResumeLayout(false);
            this.grpInput.ResumeLayout(false);
            this.grpInput.PerformLayout();
            this.ResumeLayout(false);
        }
        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.ListView lsvNXB;
        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.TextBox txtDiaChi;
        private System.Windows.Forms.TextBox txtTen;
        private System.Windows.Forms.TextBox txtMa;
        private System.Windows.Forms.Label lblDiaChi;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.Button btnThem;
    }
}
