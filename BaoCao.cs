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

namespace KtraGiuaKy
{
    public partial class BaoCao : Form
    {
        public BaoCao()
        {
            InitializeComponent();
            LoadTrangThai();
        }

        private void dgvReport_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BaoCao_Load(object sender, EventArgs e)
        {
            string query = @"
            SELECT 
                dp.MaDP AS [Mã ĐP],
                dp.TenDP AS [Tên ĐP],
                dp.SoCaNhiemMoi AS [Số ca nhiễm mới],
                tt.TenTT AS [Trạng thái]
            FROM DiaPhuong dp
            INNER JOIN TrangThai tt ON dp.MaTT = tt.MaTT";
            var dt = ExecuteQuery(query);
            dgvBaoCao.DataSource = dt;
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

        private DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(Form1.GetConnectionString()))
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

        private void btnXem_Click(object sender, EventArgs e)
        {
            int maTT = (int)cboTrangThai.SelectedValue;
            string tenTT = cboTrangThai.Text.Replace("\r", "").Replace("\n", " - ");

            string query = @"
                SELECT 
                    dp.MaDP AS [Mã ĐP],
                    dp.TenDP AS [Tên ĐP],
                    dp.SoCaNhiemMoi AS [Số ca nhiễm]
                FROM DiaPhuong dp
                WHERE dp.MaTT = @MaTT";

            dgvBaoCao.DataSource = ExecuteQuery(query, new[] { new SqlParameter("@MaTT", maTT) });
        }
    }   
}
