using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BLL;
using DTO;

namespace Store
{
    public partial class us_paymentUI : UserControl
    {
        private BillBL billBL;
        private DetailBL detailBL;
        private ProductBL productBL;
        private List<ProductDTO> productList;
        private List<TemDetail> temDetails = new List<TemDetail>();
        private decimal totalSum = 0;
        public AccountDTO Account { get; set; }
        public bool IsRole { get; set; }

        public us_paymentUI()
        {
            InitializeComponent();
            billBL = new BillBL();
            detailBL = new DetailBL();
            productBL = new ProductBL();
        }

        public void us_paymentUI_Load(object sender, EventArgs e)
        {
            InitializeUI();
            LoadCustomerList();
            LoadProductTypes();
            LoadProductList();
        }

        private void InitializeUI()
        {
            btn_billSave.Enabled = false;
            btn_billCancel.Enabled = false;
            btn_billDeleteDetail.Enabled = false;
            btn_billImportDetail.Enabled = false;
            txt_billProductPrice.Enabled = false;
            txt_billFinalPay.Enabled = false;
            txt_billTotalPrice.Enabled = false;
            txt_billInitalPay.Enabled = false;
            txt_customerPoint.Enabled = false;
            txtEmpName.Text = Account?.EmployeeName ?? "Unknown";
            txtEmpName.Enabled = false;
            dtp_billDate.Value = DateTime.Today;
            ClearInputs();
            DisableInputs();
        }

        private void LoadCustomerList()
        {
            cb_billCustomerName.Items.Clear();
            DataTable customers = billBL.GetCustomerList();
            foreach (DataRow row in customers.Rows)
            {
                cb_billCustomerName.Items.Add(row["c_name"].ToString());
            }
        }

        private void LoadProductTypes()
        {
            cb_billTypeName.Items.Clear();
            DataTable types = productBL.GetProductTypes();
            foreach (DataRow row in types.Rows)
            {
                cb_billTypeName.Items.Add(row["t_name"].ToString());
            }
        }

        private void LoadProductList()
        {
            productList = productBL.GetAllProducts();
            dtgv_productList.DataSource = productList;
            CustomizeProductGridView();
        }

        private void CustomizeProductGridView()
        {
            dtgv_productList.AllowUserToAddRows = false;
            dtgv_productList.AllowUserToResizeColumns = false;
            dtgv_productList.Columns["ProductId"].Visible = false;
            dtgv_productList.Columns["ImportDate"].Visible = false;
            dtgv_productList.Columns["ValidDate"].Visible = false;
            dtgv_productList.Columns["ProductName"].HeaderText = "Tên sản phẩm";
            dtgv_productList.Columns["ProductImage"].Visible = false;
            dtgv_productList.Columns["ProductPrice"].HeaderText = "Giá";
            dtgv_productList.Columns["ProductQuantity"].HeaderText = "Số lượng";
            dtgv_productList.Columns["TypeId"].Visible = false;
            dtgv_productList.Columns["ProductStatus"].Visible = false;
        }

        private void CustomizeDetailGridView()
        {
            dtgv_billDetialList.AllowUserToAddRows = false;
            dtgv_billDetialList.Columns[0].HeaderText = "Sản phẩm";
            dtgv_billDetialList.Columns[1].HeaderText = "Số lượng";
            dtgv_billDetialList.Columns[2].HeaderText = "Đơn giá";
            dtgv_billDetialList.Columns[3].HeaderText = "Thành tiền";
        }

        private void ClearInputs()
        {
            txt_billID.Clear();
            txt_billProductPrice.Clear();
            txt_billFinalPay.Clear();
            txt_billTotalPrice.Clear();
            txt_billInitalPay.Clear();
            txt_customerPoint.Clear();
            txt_productName.Clear();
            txt_productFindString.Clear();
            num_billProductQuantity.Value = 1;
            cb_billCustomerName.SelectedIndex = -1;
            cb_billTypeName.SelectedIndex = -1;
            temDetails.Clear();
            totalSum = 0;
            dtgv_billDetialList.DataSource = null;
        }

        private void EnableInputs()
        {
            txt_billID.Enabled = true;
            dtp_billDate.Enabled = true;
            cb_billCustomerName.Enabled = true;
            cb_billTypeName.Enabled = true;
            num_billProductQuantity.Enabled = true;
            txt_productFindString.Enabled = true;
            btn_findProduct.Enabled = true;
            btn_billImportDetail.Enabled = true;
        }

        private void DisableInputs()
        {
            txt_billID.Enabled = false;
            dtp_billDate.Enabled = false;
            cb_billCustomerName.Enabled = false;
            cb_billTypeName.Enabled = false;
            num_billProductQuantity.Enabled = false;
            txt_productFindString.Enabled = false;
            btn_findProduct.Enabled = false;
            btn_billImportDetail.Enabled = false;
        }

        private void btn_billAdd_Click(object sender, EventArgs e)
        {
            btn_billAdd.Enabled = false;
            btn_billSave.Enabled = true;
            btn_billCancel.Enabled = true;
            EnableInputs();
            txt_billID.Text = GenerateBillId();
        }

        private string GenerateBillId()
        {
            string yearMonth = DateTime.Now.ToString("yyyyMM"); 
            string sequence = "01"; 
            string billId = $"BL{yearMonth}{sequence}"; 
            return billId;
        }

        private void btn_billCancel_Click(object sender, EventArgs e)
        {
            InitializeUI();
            btn_billAdd.Enabled = true;
        }

        private void btn_billSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txt_billID.Text))
                {
                    MessageBox.Show("Vui lòng nhập mã hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (string.IsNullOrEmpty(cb_billCustomerName.Text))
                {
                    MessageBox.Show("Vui lòng chọn khách hàng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                if (temDetails.Count == 0)
                {
                    MessageBox.Show("Vui lòng thêm sản phẩm vào hóa đơn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var bill = new BillDTO
                {
                    BillId = txt_billID.Text,
                    BillDate = dtp_billDate.Value,
                    TotalPay = (float)totalSum,
                    EmployeeId = Account.EmployeeId,
                    CustomerId = billBL.GetCustomerIdByName(cb_billCustomerName.Text),
                    Status = true
                };

                if (billBL.AddBill(bill))
                {
                    foreach (var detail in temDetails)
                    {
                        string productId = detailBL.GetProductIdByName(detail.PName);
                        int availableQuantity = productBL.GetProductQuantity(productId);
                        if (availableQuantity < detail.Amount)
                        {
                            var result = MessageBox.Show($"Sản phẩm {detail.PName} không đủ số lượng. Tiếp tục?", "Cảnh báo", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                            if (result == DialogResult.No)
                                continue;
                        }

                        var detailDTO = new DetailDTO
                        {
                            Amount = detail.Amount,
                            BillId = bill.BillId,
                            ProductId = productId,
                            Status = true
                        };

                        if (!detailBL.AddDetail(detailDTO))
                        {
                            MessageBox.Show($"Thêm chi tiết hóa đơn cho sản phẩm {detail.PName} thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }

                        if (!productBL.ReduceProductQuantity(productId, (int)detail.Amount))
                        {
                            MessageBox.Show($"Cập nhật số lượng sản phẩm {detail.PName} thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            return;
                        }
                    }

                    MessageBox.Show("Thêm hóa đơn thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    InitializeUI();
                    btn_billAdd.Enabled = true;
                    LoadProductList();
                }
                else
                {
                    MessageBox.Show("Thêm hóa đơn thất bại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_billImportDetail_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_productName.Text) || string.IsNullOrEmpty(txt_billProductPrice.Text) || string.IsNullOrEmpty(txt_billTotalPrice.Text))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm và nhập đầy đủ thông tin.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            var temDetail = new TemDetail
            {
                PName = txt_productName.Text,
                Amount = (float)num_billProductQuantity.Value,
                Price = float.Parse(txt_billProductPrice.Text),
                Total = float.Parse(txt_billTotalPrice.Text)
            };

            AddToTemDetailList(temDetail);
            dtgv_billDetialList.DataSource = ToDataTable(temDetails);
            CustomizeDetailGridView();

            txt_billFinalPay.Text = totalSum.ToString("N0");
            txt_billInitalPay.Text = ((int)totalSum / 10000).ToString();
            ClearProductInputs();

            btn_billDeleteDetail.Enabled = true;
        }

        private void AddToTemDetailList(TemDetail temDetail)
        {
            var existingDetail = temDetails.FirstOrDefault(d => d.PName == temDetail.PName);
            if (existingDetail == null)
            {
                temDetails.Add(temDetail);
                totalSum += (decimal)temDetail.Total;
            }
            else
            {
                existingDetail.Amount += temDetail.Amount;
                totalSum += (decimal)temDetail.Total;
                existingDetail.Total = existingDetail.Amount * existingDetail.Price;
            }
        }

        private void btn_billDeleteDetail_Click(object sender, EventArgs e)
        {
            if (dtgv_billDetialList.CurrentRow == null)
                return;

            string productName = dtgv_billDetialList.CurrentRow.Cells[0].Value.ToString();
            var detail = temDetails.FirstOrDefault(d => d.PName == productName);
            if (detail != null)
            {
                totalSum -= (decimal)detail.Total;
                temDetails.Remove(detail);
                dtgv_billDetialList.DataSource = ToDataTable(temDetails);
                txt_billFinalPay.Text = totalSum.ToString("N0");
                txt_billInitalPay.Text = ((int)totalSum / 10000).ToString();
            }
        }

        private DataTable ToDataTable(List<TemDetail> data)
        {
            DataTable table = new DataTable();
            table.Columns.Add("Sản phẩm");
            table.Columns.Add("Số lượng", typeof(float));
            table.Columns.Add("Đơn giá", typeof(float));
            table.Columns.Add("Thành tiền", typeof(float));

            foreach (var item in data)
            {
                table.Rows.Add(item.PName, item.Amount, item.Price, item.Total);
            }

            return table;
        }

        private void dtgv_productList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            var product = productList[e.RowIndex];
            txt_productName.Text = product.ProductName;
            decimal price = product.ProductPrice * 1.15m;
            txt_billProductPrice.Text = price.ToString("N0");
            txt_billTotalPrice.Text = (price * (decimal)num_billProductQuantity.Value).ToString("N0");
            cb_billTypeName.Text = GetTypeNameById(product.TypeId);
        }

        private string GetTypeNameById(string typeId)
        {
            var types = productBL.GetProductTypes();
            foreach (DataRow row in types.Rows)
            {
                if (row["t_id"].ToString() == typeId)
                    return row["t_name"].ToString();
            }
            return string.Empty;
        }

        private void num_billProductQuantity_ValueChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txt_billProductPrice.Text))
            {
                decimal price = decimal.Parse(txt_billProductPrice.Text);
                txt_billTotalPrice.Text = (price * (decimal)num_billProductQuantity.Value).ToString("N0");
            }
        }

        private void btn_findProduct_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txt_productFindString.Text))
            {
                productList = productBL.SearchProducts(txt_productFindString.Text);
                dtgv_productList.DataSource = productList;
                CustomizeProductGridView();
            }
            else
            {
                LoadProductList();
            }
        }

        private void cb_billCustomerName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(cb_billCustomerName.Text))
            {
                txt_customerPoint.Text = billBL.GetCustomerPoint(cb_billCustomerName.Text);
            }
        }

        private void ClearProductInputs()
        {
            txt_productName.Clear();
            txt_billProductPrice.Clear();
            txt_billTotalPrice.Clear();
            num_billProductQuantity.Value = 1;
            cb_billTypeName.SelectedIndex = -1;
        }

        private void btn_billShowList_Click(object sender, EventArgs e)
        {
            var billListForm = new frm_billList();
            billListForm.Show();
        }
    }
}