using Npgsql;
using NpgsqlTypes;
using System;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace _1150080053_lab6
{
    public partial class th1 : Form
    {
        private const string CONN_STR =
    "Host=localhost;Port=5432;Database=QuanLiBanSach;Username=postgres;Password=12345678;Pooling=true;Include Error Detail=true;Trust Server Certificate=true;";


        private readonly NpgsqlConnection _conn;

        public th1()
        {
            InitializeComponent();
            _conn = new NpgsqlConnection(CONN_STR);
            InitListView();
        }

        private void OpenConn()
        {
            if (_conn.State != ConnectionState.Open) _conn.Open();
        }

        private void InitListView()
        {
            lsvNXB.Columns.Clear();
            lsvNXB.Columns.Add("MaXB", 100);
            lsvNXB.Columns.Add("TenXB", 220);
            lsvNXB.Columns.Add("DiaChi", 260);
            lsvNXB.FullRowSelect = true;
            lsvNXB.GridLines = true;
            lsvNXB.View = View.Details;
            lsvNXB.SelectedIndexChanged += lsvNXB_SelectedIndexChanged;
        }

        private void LoadNXB()
        {
            OpenConn();
            using (var cmd = new NpgsqlCommand("SELECT * FROM hien_thi_nxb()", _conn))
            using (var rd = cmd.ExecuteReader())
            {
                lsvNXB.Items.Clear();
                while (rd.Read())
                {
                    var item = new ListViewItem(rd.GetString(0).Trim());                 
                    item.SubItems.Add(rd.IsDBNull(1) ? "" : rd.GetString(1));            
                    item.SubItems.Add(rd.IsDBNull(2) ? "" : rd.GetString(2));            
                    lsvNXB.Items.Add(item);
                }
            }
        }

 
        private void LoadNXBDetail(string ma)
        {
            if (string.IsNullOrWhiteSpace(ma)) return;
            OpenConn();
            using (var cmd = new NpgsqlCommand("SELECT * FROM hien_thi_chi_tiet_nxb(@ma)", _conn))
            {
                cmd.Parameters.AddWithValue("@ma", NpgsqlDbType.Char, ma.Trim());
                using (var rd = cmd.ExecuteReader())
                {
                    if (rd.Read())
                    {
                        txtMa.Text = rd.GetString(0).Trim();
                        txtTen.Text = rd.IsDBNull(1) ? "" : rd.GetString(1);
                        txtDiaChi.Text = rd.IsDBNull(2) ? "" : rd.GetString(2);
                    }
                }
            }
        }

        private void ClearInputs()
        {
            txtMa.Text = "";
            txtTen.Text = "";
            txtDiaChi.Text = "";
            txtMa.Focus();
        }

 
        private void ThucHanh1_Load(object sender, EventArgs e)
        {
            try { LoadNXB(); } catch {  }
        }

        private void lsvNXB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvNXB.SelectedItems.Count == 0) return;
            var id = lsvNXB.SelectedItems[0].SubItems[0].Text; 
            LoadNXBDetail(id); 
        }

        private void btnLoad_Click(object sender, EventArgs e) => LoadNXB();

        private void btnClear_Click(object sender, EventArgs e) => ClearInputs();

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text) || string.IsNullOrWhiteSpace(txtTen.Text))
            {
                MessageBox.Show("Mã và Tên không được rỗng"); return;
            }

            OpenConn();
            const string sql = @"INSERT INTO nha_xuat_ban(ma_xb, ten_xb, dia_chi)
                                 VALUES (@ma, @ten, @dc)";
            using (var cmd = new NpgsqlCommand(sql, _conn))
            {
                cmd.Parameters.AddWithValue("@ma", NpgsqlDbType.Char, txtMa.Text.Trim());
                cmd.Parameters.AddWithValue("@ten", NpgsqlDbType.Varchar, txtTen.Text.Trim());
                var dc = (txtDiaChi.Text ?? "").Trim();
                if (dc.Length == 0) cmd.Parameters.AddWithValue("@dc", NpgsqlDbType.Varchar, DBNull.Value);
                else cmd.Parameters.AddWithValue("@dc", NpgsqlDbType.Varchar, dc);

                try
                {
                    var n = cmd.ExecuteNonQuery();
                    if (n > 0) { MessageBox.Show("Thêm thành công"); LoadNXB(); ClearInputs(); }
                }
                catch (PostgresException ex)
                {
                    if (ex.SqlState == "23505") MessageBox.Show("Trùng khóa chính MaXB");
                    else MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text))
            { MessageBox.Show("Nhập Mã cần sửa"); return; }

            OpenConn();
            const string sql = @"UPDATE nha_xuat_ban
                                 SET ten_xb=@ten, dia_chi=@dc
                                 WHERE ma_xb=@ma";
            using (var cmd = new NpgsqlCommand(sql, _conn))
            {
                cmd.Parameters.AddWithValue("@ma", NpgsqlDbType.Char, txtMa.Text.Trim());
                cmd.Parameters.AddWithValue("@ten", NpgsqlDbType.Varchar, txtTen.Text.Trim());
                var dc = (txtDiaChi.Text ?? "").Trim();
                if (dc.Length == 0) cmd.Parameters.AddWithValue("@dc", NpgsqlDbType.Varchar, DBNull.Value);
                else cmd.Parameters.AddWithValue("@dc", NpgsqlDbType.Varchar, dc);

                var n = cmd.ExecuteNonQuery();
                if (n > 0) { MessageBox.Show("Sửa thành công"); LoadNXB(); }
                else MessageBox.Show("Không tìm thấy MaXB để sửa");
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text))
            { MessageBox.Show("Nhập Mã cần xóa"); return; }
            if (MessageBox.Show("Xóa NXB này?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;

            OpenConn();
            using (var cmd = new NpgsqlCommand("DELETE FROM nha_xuat_ban WHERE ma_xb=@ma", _conn))
            {
                cmd.Parameters.AddWithValue("@ma", NpgsqlDbType.Char, txtMa.Text.Trim());
                var n = cmd.ExecuteNonQuery();
                if (n > 0) { MessageBox.Show("Xóa thành công"); LoadNXB(); ClearInputs(); }
                else MessageBox.Show("Không tìm thấy MaXB để xóa");
            }
        }

   
        private void btnChiTiet_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txtMa.Text))
                LoadNXBDetail(txtMa.Text.Trim());
        }
    }
}
