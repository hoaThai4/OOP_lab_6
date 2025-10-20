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
    public partial class th2 : Form
    {
        private const string CONN_STR =
    "Host=localhost;Port=5432;Database=QuanLiBanSach;Username=postgres;Password=12345678;Pooling=true;Include Error Detail=true;Trust Server Certificate=true;";
        private readonly NpgsqlConnection _conn;

        public th2()
        {
            InitializeComponent();
            _conn = new NpgsqlConnection(CONN_STR);
            InitListView();
        }

        private void OpenConn()
        {
            if (_conn.State != System.Data.ConnectionState.Open) _conn.Open();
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

        private void ThucHanh2_Load(object sender, EventArgs e)
        {
            try { LoadList(); } catch { }
        }

        // ✅ GỌI PROCEDURE them_du_lieu (PostgreSQL)
        private void btnThem_Click(object sender, EventArgs e)
        {
            var ma = (txtMa.Text ?? "").Trim();
            var ten = (txtTen.Text ?? "").Trim();
            var dc = (txtDiaChi.Text ?? "").Trim();

            if (ma.Length == 0 || ten.Length == 0)
            {
                MessageBox.Show("Mã NXB và Tên NXB không được rỗng.");
                return;
            }

            OpenConn();

            // Gọi procedure them_du_lieu đã tạo trong PostgreSQL
            using (var cmd = new NpgsqlCommand("CALL them_du_lieu(@ma, @ten, @dc)", _conn))
            {
                cmd.Parameters.AddWithValue("@ma", NpgsqlDbType.Char, ma);
                cmd.Parameters.AddWithValue("@ten", NpgsqlDbType.Varchar, ten);
                if (string.IsNullOrWhiteSpace(dc))
                    cmd.Parameters.AddWithValue("@dc", NpgsqlDbType.Varchar, DBNull.Value);
                else
                    cmd.Parameters.AddWithValue("@dc", NpgsqlDbType.Varchar, dc);

                try
                {
                    cmd.ExecuteNonQuery();
                    MessageBox.Show("Đã thêm nhà xuất bản (PROC them_du_lieu).", "Thông báo");
                    LoadList();
                    ClearInputs();
                }
                catch (PostgresException ex)
                {
                    if (ex.SqlState == "23505")
                        MessageBox.Show("Mã NXB đã tồn tại.", "Lỗi");
                    else
                        MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message);
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi chung: " + ex.Message);
                }
            }
        }
    }
}
