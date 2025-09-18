using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using BLL;

namespace Store
{
    public partial class frm_billList : Form
    {
        private BillBL myBill;
        private DetailBL myDetail;
        private DataTable myDataTable;

        public frm_billList()
        {
            InitializeComponent();
            myBill = new BillBL();
            myDetail = new DetailBL();
        }

        private void UnenableInputControl()
        {
            btn_billDelete.Enabled = false;
            txt_billCName.Enabled = false;
            txt_billEName.Enabled = false;
            txt_billID.Enabled = false;
            txt_billProductName.Enabled = false;
            txt_billProductPrice.Enabled = false;
            txt_billQuantity.Enabled = false;
            txt_billTotalPrice.Enabled = false;
            txt_billTotalPay.Enabled = false;
            dtp_billDate.Enabled = false;
        }

        private void ResetInputControl()
        {
            txt_billCName.Clear();
            txt_billEName.Clear();
            txt_billID.Clear();
            txt_billProductName.Clear();
            txt_billProductPrice.Clear();
            txt_billQuantity.Clear();
            txt_billTotalPrice.Clear();
            txt_billTotalPay.Clear();
            dtp_billDate.Value = DateTime.Today;
            dtgv_billDetailList.DataSource = null;
        }

        private void CustomizeBillDataGridView()
        {
            dtgv_billList.AllowUserToAddRows = false;
            dtgv_billList.AllowUserToResizeColumns = false;
            dtgv_billList.Columns["b_id"].HeaderText = "Mã HĐ";
            dtgv_billList.Columns["b_date"].HeaderText = "Ngày lập";
            dtgv_billList.Columns["b_totalpay"].HeaderText = "Tổng tiền";
            dtgv_billList.Columns["e_id"].HeaderText = "Mã NV";
            dtgv_billList.Columns["c_id"].HeaderText = "Mã KH";
            dtgv_billList.Columns["b_status"].Visible = false;
        }

        private void CustomizeDetailDataGridView()
        {
            dtgv_billDetailList.AllowUserToAddRows = false;
            dtgv_billDetailList.AllowUserToResizeColumns = false;
            dtgv_billDetailList.Columns["p_name"].HeaderText = "Sản phẩm";
            dtgv_billDetailList.Columns["d_amount"].HeaderText = "Số lượng";
            dtgv_billDetailList.Columns["p_price"].HeaderText = "Đơn giá";
            dtgv_billDetailList.Columns["total"].HeaderText = "Thành tiền";
        }

        private void LoadData()
        {
            try
            {
                myDataTable = myBill.GetAllBills();
                dtgv_billList.DataSource = myDataTable;
                CustomizeBillDataGridView();
                ResetInputControl();
                UnenableInputControl();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không hiển thị được thông tin. Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void frm_billList_Load(object sender, EventArgs e)
        {
            dtp_billDate.Value = DateTime.Today;
            LoadData();
        }

        private void dtgv_billList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || dtgv_billList.Rows.Count == 0)
                {
                    return;
                }

                btn_billDelete.Enabled = true;

                var row = dtgv_billList.Rows[e.RowIndex];
                txt_billID.Text = row.Cells["b_id"].Value.ToString();
                dtp_billDate.Value = Convert.ToDateTime(row.Cells["b_date"].Value);
                txt_billTotalPay.Text = Convert.ToDecimal(row.Cells["b_totalpay"].Value).ToString("N0");
                txt_billEName.Text = myBill.GetEmployeeName(row.Cells["e_id"].Value.ToString());
                txt_billCName.Text = myBill.GetCustomerName(row.Cells["c_id"].Value.ToString());

                DataTable detailTable = myDetail.GetDetailsByBillId(txt_billID.Text);
                dtgv_billDetailList.DataSource = detailTable;
                CustomizeDetailDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn hóa đơn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtgv_billDetailList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0 || dtgv_billDetailList.Rows.Count == 0)
                {
                    return;
                }

                var row = dtgv_billDetailList.Rows[e.RowIndex];
                txt_billProductName.Text = row.Cells["p_name"].Value.ToString();
                txt_billQuantity.Text = row.Cells["d_amount"].Value.ToString();
                txt_billProductPrice.Text = Convert.ToDecimal(row.Cells["p_price"].Value).ToString("N0");
                txt_billTotalPrice.Text = Convert.ToDecimal(row.Cells["total"].Value).ToString("N0");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn chi tiết hóa đơn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_findBill_Click(object sender, EventArgs e)
        {
            try
            {
                string findString = txt_findBill.Text.Trim();
                myDataTable = myBill.FindBills(findString).Tables[0];
                dtgv_billList.DataSource = myDataTable;
                CustomizeBillDataGridView();
                txt_findBill.Clear();
                ResetInputControl();
                UnenableInputControl();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm hóa đơn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_billDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txt_billID.Text))
                {
                    MessageBox.Show("Vui lòng chọn hóa đơn để xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                DialogResult response = MessageBox.Show("Xác nhận xóa hóa đơn?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (response == DialogResult.Yes)
                {
                    if (myBill.DeleteBill(txt_billID.Text))
                    {
                        MessageBox.Show("Xóa hóa đơn thành công!", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Xóa hóa đơn thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa hóa đơn: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}