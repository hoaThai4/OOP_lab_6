using Npgsql;
using NpgsqlTypes;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace _1150080053_lab6
{
    public partial class th3z : Form
    {
        private const string CONN_STR =
"Host=localhost;Port=5432;Database=QuanLiBanSach;Username=postgres;Password=12345678;Pooling=true;Include Error Detail=true;Trust Server Certificate=true;";
        private readonly NpgsqlConnection _conn;

        public th3z()
        {
            InitializeComponent();
            _conn = new NpgsqlConnection(CONN_STR);
            InitListView();
        }

        private void OpenConn()
        {
            if (_conn.State != System.Data.ConnectionState.Open)
                _conn.Open();
        }

        private void InitListView()
        {
            lsvNXB.Columns.Clear();
            lsvNXB.Columns.Add("Mã NXB", 90);
            lsvNXB.Columns.Add("Tên NXB", 160);
            lsvNXB.Columns.Add("Địa chỉ", 180);
            lsvNXB.FullRowSelect = true;
            lsvNXB.GridLines = true;
            lsvNXB.View = View.Details;
        }

        private void LoadList()
        {
            OpenConn();
            using (var cmd = new NpgsqlCommand("SELECT ma_xb, ten_xb, dia_chi FROM nha_xuat_ban ORDER BY ma_xb", _conn))
            using (var rd = cmd.ExecuteReader())
            {
                lsvNXB.Items.Clear();
                while (rd.Read())
                {
                    var it = new ListViewItem(rd.GetString(0).Trim());
                    it.SubItems.Add(rd.IsDBNull(1) ? "" : rd.GetString(1));
                    it.SubItems.Add(rd.IsDBNull(2) ? "" : rd.GetString(2));
                    lsvNXB.Items.Add(it);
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

        private void ThucHanh3_Load(object sender, EventArgs e)
        {
            try { LoadList(); } catch { }
        }

        private void lsvNXB_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lsvNXB.SelectedItems.Count == 0) return;
            var it = lsvNXB.SelectedItems[0];
            txtMa.Text = it.SubItems[0].Text;
            txtTen.Text = it.SubItems[1].Text;
            txtDiaChi.Text = it.SubItems[2].Text;
        }
        private void btnThem_Click(object sender, EventArgs e)
        {
            var ma = txtMa.Text.Trim();
            var ten = txtTen.Text.Trim();
            var dc = txtDiaChi.Text.Trim();

            if (ma == "" || ten == "")
            {
                MessageBox.Show("Vui lòng nhập Mã và Tên NXB");
                return;
            }

            OpenConn();
            using (var cmd = new NpgsqlCommand("CALL them_du_lieu(@ma, @ten, @dc)", _conn))
            {
                cmd.Parameters.AddWithValue("@ma", NpgsqlDbType.Char, ma);
                cmd.Parameters.AddWithValue("@ten", NpgsqlDbType.Varchar, ten);
                cmd.Parameters.AddWithValue("@dc", NpgsqlDbType.Varchar, string.IsNullOrWhiteSpace(dc) ? (object)DBNull.Value : dc);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm nhà xuất bản.");
                    LoadList();
                    ClearInputs();
                }
                catch (PostgresException ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message);
                }
            }
        }
        private void btnSua_Click(object sender, EventArgs e)
        {
            var ma = txtMa.Text.Trim();
            var ten = txtTen.Text.Trim();
            var dc = txtDiaChi.Text.Trim();

            if (ma == "")
            {
                MessageBox.Show("Nhập Mã cần sửa.");
                return;
            }

            OpenConn();
            using (var cmd = new NpgsqlCommand("CALL sua_du_lieu(@ma, @ten, @dc)", _conn))
            {
                cmd.Parameters.AddWithValue("@ma", NpgsqlDbType.Char, ma);
                cmd.Parameters.AddWithValue("@ten", NpgsqlDbType.Varchar, ten);
                cmd.Parameters.AddWithValue("@dc", NpgsqlDbType.Varchar, string.IsNullOrWhiteSpace(dc) ? (object)DBNull.Value : dc);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã sửa thông tin NXB.");
                    LoadList();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi sửa: " + ex.Message);
                }
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            var ma = txtMa.Text.Trim();
            if (ma == "")
            {
                MessageBox.Show("Nhập Mã cần xóa.");
                return;
            }

            if (MessageBox.Show("Bạn có chắc muốn xóa NXB này?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.No)
                return;

            OpenConn();
            using (var cmd = new NpgsqlCommand("CALL xoa_du_lieu(@ma)", _conn))
            {
                cmd.Parameters.AddWithValue("@ma", NpgsqlDbType.Char, ma);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã xóa NXB.");
                    LoadList();
                    ClearInputs();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi xóa: " + ex.Message);
                }
            }
        }
    }
}

