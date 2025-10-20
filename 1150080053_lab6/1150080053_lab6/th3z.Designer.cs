// th3z.Designer.cs
using System.Drawing;
using System.Windows.Forms;

namespace _1150080053_lab6
{
    partial class th3z
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private GroupBox grpList;
        private ListView lsvNXB;
        private ColumnHeader colMa;
        private ColumnHeader colTen;
        private ColumnHeader colDiaChi;
        private GroupBox grpInput;
        private TextBox txtDiaChi;
        private TextBox txtTen;
        private TextBox txtMa;
        private Label lblDiaChi;
        private Label lblTen;
        private Label lblMa;
        private Button btnThem;
        private Button btnSua;
        private Button btnXoa;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new Label();
            this.grpList = new GroupBox();
            this.lsvNXB = new ListView();
            this.colMa = new ColumnHeader();
            this.colTen = new ColumnHeader();
            this.colDiaChi = new ColumnHeader();
            this.grpInput = new GroupBox();
            this.txtDiaChi = new TextBox();
            this.txtTen = new TextBox();
            this.txtMa = new TextBox();
            this.lblDiaChi = new Label();
            this.lblTen = new Label();
            this.lblMa = new Label();
            this.btnThem = new Button();
            this.btnSua = new Button();
            this.btnXoa = new Button();

            // ===== Form =====
            this.SuspendLayout();
            this.AutoScaleMode = AutoScaleMode.Font;
            this.ClientSize = new Size(900, 520);
            this.MinimumSize = new Size(920, 560);
            this.Text = "Thực hành 3";
            this.Load += new System.EventHandler(this.ThucHanh3_Load);

            // ===== Title =====
            this.lblTitle.Dock = DockStyle.Top;
            this.lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            this.lblTitle.Height = 50;
            this.lblTitle.Text = "Sửa / Xóa dữ liệu";
            this.lblTitle.TextAlign = ContentAlignment.MiddleCenter;

            // ===== Group: List =====
            this.grpList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;
            this.grpList.Text = "Danh sách NXB:";
            this.grpList.Location = new Point(12, 60);
            this.grpList.Size = new Size(560, 440);

            // ListView
            this.lsvNXB.Dock = DockStyle.Fill;
            this.lsvNXB.FullRowSelect = true;
            this.lsvNXB.GridLines = true;
            this.lsvNXB.HideSelection = false;
            this.lsvNXB.View = View.Details;
            this.lsvNXB.Columns.AddRange(new ColumnHeader[] { this.colMa, this.colTen, this.colDiaChi });
            this.lsvNXB.SelectedIndexChanged += new System.EventHandler(this.lsvNXB_SelectedIndexChanged);

            // Columns
            this.colMa.Text = "Mã NXB";
            this.colMa.Width = 90;
            this.colTen.Text = "Tên NXB";
            this.colTen.Width = 180;
            this.colDiaChi.Text = "Địa chỉ";
            this.colDiaChi.Width = 270;

            this.grpList.Controls.Add(this.lsvNXB);

            // ===== Group: Input =====
            this.grpInput.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            this.grpInput.Text = "Thông tin nhập liệu:";
            this.grpInput.Location = new Point(590, 60);
            this.grpInput.Size = new Size(298, 440);

            // Labels
            this.lblMa.AutoSize = true;
            this.lblMa.Location = new Point(16, 44);
            this.lblMa.Text = "Mã NXB:";

            this.lblTen.AutoSize = true;
            this.lblTen.Location = new Point(16, 84);
            this.lblTen.Text = "Tên NXB:";

            this.lblDiaChi.AutoSize = true;
            this.lblDiaChi.Location = new Point(16, 124);
            this.lblDiaChi.Text = "Địa chỉ:";

            // TextBoxes
            this.txtMa.Location = new Point(90, 40);
            this.txtMa.Size = new Size(190, 23);
            this.txtMa.MaxLength = 10;

            this.txtTen.Location = new Point(90, 80);
            this.txtTen.Size = new Size(190, 23);
            this.txtTen.MaxLength = 100;

            this.txtDiaChi.Location = new Point(90, 120);
            this.txtDiaChi.Size = new Size(190, 23);
            this.txtDiaChi.MaxLength = 500;

            // ===== Buttons with new colors =====
            // Thêm: xanh lam
            this.btnThem.Text = "Thêm";
            this.btnThem.Location = new Point(19, 180);
            this.btnThem.Size = new Size(261, 42);
            this.btnThem.FlatStyle = FlatStyle.Flat;
            this.btnThem.BackColor = Color.FromArgb(41, 128, 185);
            this.btnThem.ForeColor = Color.White;
            this.btnThem.FlatAppearance.BorderSize = 0;
            this.btnThem.FlatAppearance.MouseOverBackColor = Color.FromArgb(52, 152, 219);
            this.btnThem.Click += new System.EventHandler(this.btnThem_Click);

            // Sửa: xanh lá
            this.btnSua.Text = "Sửa";
            this.btnSua.Location = new Point(19, 232);
            this.btnSua.Size = new Size(261, 42);
            this.btnSua.FlatStyle = FlatStyle.Flat;
            this.btnSua.BackColor = Color.FromArgb(39, 174, 96);
            this.btnSua.ForeColor = Color.White;
            this.btnSua.FlatAppearance.BorderSize = 0;
            this.btnSua.FlatAppearance.MouseOverBackColor = Color.FromArgb(46, 204, 113);
            this.btnSua.Click += new System.EventHandler(this.btnSua_Click);

            // Xóa: đỏ cam
            this.btnXoa.Text = "Xóa";
            this.btnXoa.Location = new Point(19, 284);
            this.btnXoa.Size = new Size(261, 42);
            this.btnXoa.FlatStyle = FlatStyle.Flat;
            this.btnXoa.BackColor = Color.FromArgb(231, 76, 60);
            this.btnXoa.ForeColor = Color.White;
            this.btnXoa.FlatAppearance.BorderSize = 0;
            this.btnXoa.FlatAppearance.MouseOverBackColor = Color.FromArgb(241, 101, 67);
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);

            // Add controls to Input group
            this.grpInput.Controls.Add(this.lblMa);
            this.grpInput.Controls.Add(this.lblTen);
            this.grpInput.Controls.Add(this.lblDiaChi);
            this.grpInput.Controls.Add(this.txtMa);
            this.grpInput.Controls.Add(this.txtTen);
            this.grpInput.Controls.Add(this.txtDiaChi);
            this.grpInput.Controls.Add(this.btnThem);
            this.grpInput.Controls.Add(this.btnSua);
            this.grpInput.Controls.Add(this.btnXoa);

            // ===== Add to Form =====
            this.Controls.Add(this.grpInput);
            this.Controls.Add(this.grpList);
            this.Controls.Add(this.lblTitle);

            this.ResumeLayout(false);
        }
    }
}
