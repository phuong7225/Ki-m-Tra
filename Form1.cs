using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Configuration;

namespace KtraGiuaKy
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        public static string GetConnectionString()
        {
            return System.Configuration.ConfigurationManager
                .ConnectionStrings["Model1"].ConnectionString;
        }

        private DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    SqlDataAdapter da = new SqlDataAdapter(cmd);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    return dt;
                }
            }
        }

        private void ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    if (parameters != null) cmd.Parameters.AddRange(parameters);
                    cmd.ExecuteNonQuery();
                }
            }
        }
        private void dgv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgv.Rows[e.RowIndex];
                txtMaDP.Text = row.Cells["MaDP"].Value?.ToString() ?? "";
                txtTenDP.Text = row.Cells["TenDP"].Value?.ToString() ?? "";
                txtSoCaNhiemMoi.Text = row.Cells["SoCaNhiemMoi"].Value?.ToString() ?? "";

                string tenTT = row.Cells["TrangThai"].Value?.ToString() ?? "";
                var dt = ExecuteQuery("SELECT MaTT, TenTT FROM TrangThai");
                foreach (DataRow dr in dt.Rows)
                {
                    if (dr["TenTT"].ToString() == tenTT)
                    {
                        cboTrangThai.SelectedValue = dr["MaTT"];
                        break;
                    }
                }
            }
        }

        private void LoadData()
        {
            string query = @"
                SELECT 
                    dp.MaDP,
                    dp.TenDP,
                    dp.SoCaNhiemMoi,
                    tt.TenTT AS TrangThai
                FROM DiaPhuong dp
                INNER JOIN TrangThai tt ON dp.MaTT = tt.MaTT";
            dgv.DataSource = ExecuteQuery(query);
        }

        private void LoadTrangThai()
        {
            string query = "SELECT MaTT, TenTT FROM TrangThai";
            var dt = ExecuteQuery(query);
            cboTrangThai.DisplayMember = "TenTT";
            cboTrangThai.ValueMember = "MaTT";
            cboTrangThai.DataSource = dt;
            cboTrangThai.SelectedIndex = 0;
        }

        private void ClearForm()
        {
            txtMaDP.Clear();
            txtTenDP.Clear();
            txtSoCaNhiemMoi.Clear();
            cboTrangThai.SelectedIndex = 0;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMaDP.Text) ||
            string.IsNullOrWhiteSpace(txtTenDP.Text) ||
            string.IsNullOrWhiteSpace(txtSoCaNhiemMoi.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (txtMaDP.Text.Length != 3)
            {
                MessageBox.Show("Mã ĐP phải có đúng 3 ký tự!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtSoCaNhiemMoi.Text, out int soCa) || soCa < 0)
            {
                MessageBox.Show("Số ca nhiễm phải là số nguyên ≥ 0!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int maTT = (int)cboTrangThai.SelectedValue;

            string query = @"
                INSERT INTO DiaPhuong (MaDP, TenDP, SoCaNhiemMoi, MaTT)
                VALUES (@MaDP, @TenDP, @SoCaNhiemMoi, @MaTT)";

            ExecuteNonQuery(query, new[]
            {
                new SqlParameter("@MaDP", txtMaDP.Text),
                new SqlParameter("@TenDP", txtTenDP.Text),
                new SqlParameter("@SoCaNhiemMoi", soCa),
                new SqlParameter("@MaTT", maTT)
            });

            MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
            ClearForm();
        }

        private void btnCapNhat_Click(object sender, EventArgs e)
        {
            string maDP = txtMaDP.Text.Trim();
            if (string.IsNullOrEmpty(maDP))
            {
                MessageBox.Show("Vui lòng chọn địa phương để sửa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var exists = ExecuteQuery("SELECT COUNT(*) FROM DiaPhuong WHERE MaDP = @MaDP",
                new[] { new SqlParameter("@MaDP", maDP) }).Rows[0][0];
            if ((int)exists == 0)
            {
                MessageBox.Show("Không tìm thấy thông tin địa phương!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string tenTTMoi = cboTrangThai.Text;
            string tenTTCu = ExecuteQuery(@"
                SELECT tt.TenTT 
                FROM DiaPhuong dp 
                JOIN TrangThai tt ON dp.MaTT = tt.MaTT 
                WHERE dp.MaDP = @MaDP",
                new[] { new SqlParameter("@MaDP", maDP) }).Rows[0]["TenTT"].ToString();

            if (tenTTCu != tenTTMoi)
            {
                var result = MessageBox.Show(
                    $"Địa phương có sự thay đổi từ {tenTTCu} -> {tenTTMoi}?",
                    "Xác nhận thay đổi trạng thái",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);
                if (result == DialogResult.No) return;
            }

            if (!int.TryParse(txtSoCaNhiemMoi.Text, out int soCa) || soCa < 0)
            {
                MessageBox.Show("Số ca nhiễm phải là số nguyên ≥ 0!");
                return;
            }

            int maTT = (int)cboTrangThai.SelectedValue;
            string query = @"
                UPDATE DiaPhuong 
                SET TenDP = @TenDP, SoCaNhiemMoi = @SoCa, MaTT = @MaTT
                WHERE MaDP = @MaDP";

            ExecuteNonQuery(query, new[]
            {
                new SqlParameter("@MaDP", maDP),
                new SqlParameter("@TenDP", txtTenDP.Text),
                new SqlParameter("@SoCa", soCa),
                new SqlParameter("@MaTT", maTT)
            });

            MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LoadData();
            ClearForm();
        }

        private bool isAsc = false;
        private void sắpXếpTheoSốCaNhiễmToolStripMenuItem_Click(object sender, EventArgs e)
        {
            isAsc = !isAsc;
            string orderBy = isAsc ? "ASC" : "DESC";
            string query = $@"
                SELECT dp.MaDP, dp.TenDP, dp.SoCaNhiemMoi, tt.TenTT AS TrangThai
                FROM DiaPhuong dp
                INNER JOIN TrangThai tt ON dp.MaTT = tt.MaTT
                ORDER BY dp.SoCaNhiemMoi {orderBy}";

            dgv.DataSource = ExecuteQuery(query);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadData();
            LoadTrangThai();
        }

        private void cácĐịaPhươngNhómNguyCơToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string query = @"
                SELECT dp.MaDP, dp.TenDP, dp.SoCaNhiemMoi, tt.TenTT AS TrangThai
                FROM DiaPhuong dp
                INNER JOIN TrangThai tt ON dp.MaTT = tt.MaTT
                WHERE tt.TenTT != N'Bình thường'";

            dgv.DataSource = ExecuteQuery(query);
        }

        private void dgv_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void xuấtBáoCáoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var reportForm = new BaoCao();
            reportForm.ShowDialog();
        }
    }
}
