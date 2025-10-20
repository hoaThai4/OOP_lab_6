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
    public partial class th4 : Form
    {
        private const string CONN_STR =
"Host=localhost;Port=5432;Database=QuanLiBanSach;Username=postgres;Password=12345678;Pooling=true;Include Error Detail=true;Trust Server Certificate=true;";
        private readonly NpgsqlConnection _conn;

            public th4()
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
                lsvNXB.Columns.Add("Tên NXB", 180);
                lsvNXB.Columns.Add("Địa chỉ", 220);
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

            private void ThucHanh4_Load(object sender, EventArgs e)
            {
                try { LoadList(); } catch { }
            }

            private void btnXoa_Click(object sender, EventArgs e)
            {
                if (lsvNXB.SelectedItems.Count == 0)
                {
                    MessageBox.Show("Hãy chọn 1 nhà xuất bản trong danh sách để xóa.");
                    return;
                }

                var ma = lsvNXB.SelectedItems[0].SubItems[0].Text; // Mã NXB được chọn

                if (MessageBox.Show($"Xóa NXB có mã {ma}?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;

                OpenConn();
                using (var cmd = new NpgsqlCommand("CALL xoa_nxb(@ma)", _conn))
                {
                    cmd.Parameters.AddWithValue("@ma", NpgsqlDbType.Char, ma);

                    try
                    {
                        cmd.ExecuteNonQuery();
                        MessageBox.Show("Đã xóa nhà xuất bản.");
                        LoadList();
                    }
                    catch (PostgresException ex)
                    {
                        // Ví dụ nếu có khóa ngoại từ bảng Sách → 23503 foreign_key_violation
                        if (ex.SqlState == "23503")
                            MessageBox.Show("Không thể xóa do còn Sách tham chiếu (khóa ngoại).", "Lỗi");
                        else
                            MessageBox.Show("Lỗi DB: " + ex.Message, "Lỗi");
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi: " + ex.Message);
                    }
                }
            }
        }
    }
