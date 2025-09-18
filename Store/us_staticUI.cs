using System;
using System.Data;
using System.Windows.Forms;
using BLL;

namespace Store
{
    public partial class us_staticUI : UserControl
    {
        private StatisticBL dbStatis;
        private DataTable dtStatis;

        public us_staticUI()
        {
            InitializeComponent();
            dbStatis = new StatisticBL();
            dtStatis = new DataTable();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                
                var productNames = dbStatis.GetProductNames();
                cbNameProduct.Items.Clear();
                cbNameProduct.Items.AddRange(productNames.ToArray());

               
                txt_year.Text = DateTime.Now.Year.ToString();
                cbMonth.SelectedIndex = DateTime.Now.Month - 1;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_ProStas_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(cbNameProduct.Text) || string.IsNullOrEmpty(cbMonth.Text) || string.IsNullOrEmpty(txt_year.Text))
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm, tháng và năm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string productName = cbNameProduct.Text;
                string productID = dbStatis.GetProductID(productName);
                if (string.IsNullOrEmpty(productID))
                {
                    MessageBox.Show("Không tìm thấy sản phẩm!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                int month = Convert.ToInt32(cbMonth.Text);
                int year = Convert.ToInt32(txt_year.Text.Trim());
                DataSet ds = dbStatis.GetProductSalesByMonth(productID, month, year);

                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu thống kê cho sản phẩm này!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                dtStatis = ds.Tables[0];
                dgv_statistic.DataSource = dtStatis;

                dgv_statistic.AllowUserToAddRows = false;
                if (dgv_statistic.Columns.Count > 0)
                {
                    dgv_statistic.Columns[0].HeaderText = "Số lượng mua";
                    dgv_statistic.Columns[0].Width = 150;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thống kê sản phẩm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_BillStatistic_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = dbStatis.GetBillOfCustomer();
                if (ds == null || ds.Tables.Count == 0 || ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                dtStatis = ds.Tables[0];
                dgv_statistic.DataSource = dtStatis;

                dgv_statistic.AllowUserToAddRows = false;
                if (dgv_statistic.Columns.Count > 0)
                {
                    if (dgv_statistic.Columns.Contains("b_id")) dgv_statistic.Columns["b_id"].HeaderText = "Mã hóa đơn";
                    if (dgv_statistic.Columns.Contains("b_date")) dgv_statistic.Columns["b_date"].HeaderText = "Ngày lập";
                    if (dgv_statistic.Columns.Contains("b_totalpay")) dgv_statistic.Columns["b_totalpay"].HeaderText = "Tổng tiền";
                    if (dgv_statistic.Columns.Contains("e_id")) dgv_statistic.Columns["e_id"].HeaderText = "Mã nhân viên";
                    if (dgv_statistic.Columns.Contains("c_id")) dgv_statistic.Columns["c_id"].HeaderText = "Mã khách hàng";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thống kê hóa đơn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_Bill_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(cbMonth.Text) || string.IsNullOrEmpty(txt_year.Text))
                {
                    MessageBox.Show("Vui lòng chọn tháng và năm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                int selectedMonth = Convert.ToInt32(cbMonth.Text);
                int selectedYear = Convert.ToInt32(txt_year.Text.Trim());

                DataSet ds = dbStatis.GetBillOfCustomer();
                if (ds == null || ds.Tables.Count == 0)
                {
                    MessageBox.Show("Không có dữ liệu doanh thu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                decimal totalRevenue = 0;
                foreach (DataRow row in ds.Tables[0].Rows)
                {
                    if (row["b_date"] != DBNull.Value)
                    {
                        DateTime billDate = Convert.ToDateTime(row["b_date"]);
                        if (billDate.Month == selectedMonth && billDate.Year == selectedYear)
                        {
                            totalRevenue += Convert.ToDecimal(row["b_totalpay"]);
                        }
                    }
                }

                DataTable dtRevenue = new DataTable();
                dtRevenue.Columns.Add("Tháng", typeof(int));
                dtRevenue.Columns.Add("Năm", typeof(int));
                dtRevenue.Columns.Add("Tổng doanh thu", typeof(decimal));
                dtRevenue.Rows.Add(selectedMonth, selectedYear, totalRevenue);

                dtStatis = dtRevenue;
                dgv_statistic.DataSource = dtStatis;

                dgv_statistic.AllowUserToAddRows = false;
                dgv_statistic.Columns["Tháng"].Width = 100;
                dgv_statistic.Columns["Năm"].Width = 100;
                dgv_statistic.Columns["Tổng doanh thu"].Width = 150;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi thống kê doanh thu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_cancel_Click(object sender, EventArgs e)
        {
            cbNameProduct.SelectedIndex = -1;
            cbMonth.SelectedIndex = DateTime.Now.Month - 1;
            txt_year.Text = DateTime.Now.Year.ToString();
            dtStatis.Clear();
            dgv_statistic.DataSource = null;
            txt_pname.Clear();
            txt_pfind.Clear();
            txt_productImport.Clear();
        }

        private void btn_productGroupButton_Click(object sender, EventArgs e)
        {
            
        }
    }
}
