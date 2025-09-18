using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DTO;
using Store;

namespace Store
{
    public partial class us_productUI : UserControl
    {
        private frm_typeList typeListForm;
        private readonly ProductBL productBL;
        private readonly TypeProductBL typeProductBL;
        public AccountBL tk;
        public bool isRole;
        private bool addFlag;
        private string imgLoc = "";

        public us_productUI()
        {
            InitializeComponent();
            productBL = new ProductBL();
            typeProductBL = new TypeProductBL();
        }

        private void btn_typeShowList_Click(object sender, EventArgs e)
        {
            this.typeListForm = new frm_typeList();
            this.typeListForm.Show();
        }

        public void SetRole()
        {
            btn_pdelete.Enabled = isRole;
            btn_pupdate.Enabled = isRole;
            btn_padd.Enabled = isRole;
        }

        private void LoadData()
        {
            try
            {
                // Lấy danh sách sản phẩm
                List<ProductDTO> products = productBL.GetAllProducts();
                dgv_product.DataSource = products;

                // Tùy chỉnh hiển thị DataGridView
                int width = dgv_product.Width / 5;
                dgv_product.AutoResizeColumns();
                dgv_product.Columns["ProductId"].Width = width;
                dgv_product.Columns["ProductName"].Width = width;
                dgv_product.Columns["ProductPrice"].Width = width;
                dgv_product.AllowUserToAddRows = false;

                // Chỉ hiển thị các cột cần thiết
                foreach (DataGridViewColumn column in dgv_product.Columns)
                {
                    if (column.Name != "ProductId" && column.Name != "ProductName" && column.Name != "ProductPrice")
                    {
                        column.Visible = false;
                    }
                }

                // Tải danh sách loại sản phẩm vào ComboBox
                LoadProductTypes();

                // Đặt lại các điều khiển
                txt_pid.ResetText();
                txt_pname.ResetText();
                num_pprice.ResetText();
                num_pquantity.ResetText();
                txt_pfind.ResetText();
                txt_productImport.ResetText();
                ptb_pimage.Image = null;
                cb_product.SelectedIndex = -1;

                txt_pid.Enabled = false;
                txt_pname.Enabled = false;
                txt_productImport.Enabled = false;
                num_pprice.Enabled = false;
                num_pquantity.Enabled = false;
                dtp_pidate.Enabled = false;
                dtp_pvdate.Enabled = false;
                cb_product.Enabled = false;
                btn_pfind.Enabled = true;
                btn_cancel.Enabled = false;
                btn_save.Enabled = false;
                btn_productImport.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không lấy được sản phẩm: " + ex.Message);
            }

            SetRole();
        }

        private void LoadProductTypes()
        {
            try
            {
                var types = typeProductBL.GetAllTypes();
                cb_product.DataSource = types;
                cb_product.DisplayMember = "TypeName";
                cb_product.ValueMember = "TypeID";
                cb_product.SelectedIndex = -1; // Không chọn mặc định
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải danh sách loại sản phẩm: " + ex.Message);
            }
        }

        public void us_productUI_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void btn_productAdd_Click(object sender, EventArgs e)
        {
            addFlag = true;
            btn_save.Enabled = true;
            btn_cancel.Enabled = true;
            btn_padd.Enabled = false;
            btn_pupdate.Enabled = false;
            btn_pdelete.Enabled = false;

            txt_pid.Enabled = true;
            txt_pname.Enabled = true;
            txt_productImport.Enabled = true;
            num_pprice.Enabled = true;
            num_pquantity.Enabled = true;
            btn_pupload.Enabled = true;
            dtp_pidate.Enabled = true;
            dtp_pvdate.Enabled = true;
            cb_product.Enabled = true;

            txt_pid.Text = GenerateProductId();
            txt_pid.Enabled = false;
        }

        private void btn_productUpdate_Click(object sender, EventArgs e)
        {
            addFlag = false;
            btn_save.Enabled = true;
            btn_cancel.Enabled = true;
            btn_padd.Enabled = false;
            btn_pupdate.Enabled = false;
            txt_pid.Enabled = false;
            btn_pdelete.Enabled = false;

            txt_pname.Enabled = true;
            txt_productImport.Enabled = true;
            num_pprice.Enabled = true;
            num_pquantity.Enabled = true;
            btn_pupload.Enabled = true;
            dtp_pidate.Enabled = true;
            dtp_pvdate.Enabled = true;
            cb_product.Enabled = true;
            btn_productImport.Enabled = true;
        }

        private void btn_productSave_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra đầu vào
                if (string.IsNullOrEmpty(txt_pid.Text) || string.IsNullOrEmpty(txt_pname.Text) ||
                    num_pprice.Value <= 0 || num_pquantity.Value < 0 || dtp_pidate.Value > dtp_pvdate.Value ||
                    cb_product.SelectedValue == null)
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ và đúng thông tin sản phẩm, bao gồm loại sản phẩm!");
                    return;
                }

                ProductDTO product = new ProductDTO
                {
                    ProductId = txt_pid.Text.Trim(),
                    ImportDate = dtp_pidate.Value,
                    ValidDate = dtp_pvdate.Value,
                    ProductName = txt_pname.Text.Trim(),
                    ProductImage = imgLoc,
                    ProductPrice = num_pprice.Value,
                    ProductQuantity = (int)num_pquantity.Value,
                    TypeId = cb_product.SelectedValue.ToString(),
                    ProductStatus = true
                };

                bool success;
                if (addFlag)
                {
                    success = productBL.AddProduct(product);
                    MessageBox.Show(success ? "Thêm sản phẩm thành công!" : "Thêm sản phẩm thất bại!");
                }
                else
                {
                    success = productBL.UpdateProduct(product);
                    MessageBox.Show(success ? "Cập nhật sản phẩm thành công!" : "Cập nhật sản phẩm thất bại!");
                }

                if (success)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void btn_productCancel_Click(object sender, EventArgs e)
        {
            btn_save.Enabled = false;
            btn_cancel.Enabled = false;
            btn_padd.Enabled = true;
            btn_pupdate.Enabled = true;
            btn_pdelete.Enabled = true;

            txt_pid.Enabled = false;
            txt_pname.Enabled = false;
            txt_productImport.Enabled = false;
            num_pprice.Enabled = false;
            num_pquantity.Enabled = false;
            dtp_pidate.Enabled = false;
            dtp_pvdate.Enabled = false;
            cb_product.Enabled = false;
            btn_productImport.Enabled = false;

            txt_pid.ResetText();
            txt_pname.ResetText();
            num_pprice.ResetText();
            num_pquantity.ResetText();
            txt_productImport.ResetText();
            ptb_pimage.Image = null;
            cb_product.SelectedIndex = -1;
        }

        private void dgv_product_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var row = dgv_product.Rows[e.RowIndex];
                txt_pid.Text = row.Cells["ProductId"].Value?.ToString();
                txt_pname.Text = row.Cells["ProductName"].Value?.ToString();
                num_pprice.Value = Convert.ToDecimal(row.Cells["ProductPrice"].Value);
                num_pquantity.Value = Convert.ToInt32(row.Cells["ProductQuantity"].Value);
                dtp_pidate.Value = Convert.ToDateTime(row.Cells["ImportDate"].Value);
                dtp_pvdate.Value = Convert.ToDateTime(row.Cells["ValidDate"].Value);
                imgLoc = row.Cells["ProductImage"].Value?.ToString();
                cb_product.SelectedValue = row.Cells["TypeId"].Value?.ToString();

                if (!string.IsNullOrEmpty(imgLoc) && File.Exists(imgLoc))
                {
                    ptb_pimage.Image = Image.FromFile(imgLoc);
                    ptb_pimage.SizeMode = PictureBoxSizeMode.StretchImage;
                }
                else
                {
                    ptb_pimage.Image = null;
                }
            }
        }

        private void btn_pupload_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog dlg = new OpenFileDialog())
                {
                    dlg.Filter = "JPG Files (*.jpg)|*.jpg|PNG Files (*.png)|*.png|GIF Files (*.gif)|*.gif|All Files (*.*)|*.*";
                    dlg.Title = "Chọn hình ảnh sản phẩm";
                    if (dlg.ShowDialog() == DialogResult.OK)
                    {
                        imgLoc = dlg.FileName;
                        ptb_pimage.Image = Image.FromFile(imgLoc);
                        ptb_pimage.SizeMode = PictureBoxSizeMode.StretchImage;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tải hình ảnh: " + ex.Message);
            }
        }

        private void btn_pfind_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txt_pfind.Text))
                {
                    MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm!");
                    return;
                }

                var products = productBL.SearchProducts(txt_pfind.Text);
                dgv_product.DataSource = products;

                // Tùy chỉnh hiển thị
                int width = dgv_product.Width / 5;
                dgv_product.AutoResizeColumns();
                dgv_product.Columns["ProductId"].Width = width;
                dgv_product.Columns["ProductName"].Width = width;
                dgv_product.Columns["ProductPrice"].Width = width;
                dgv_product.AllowUserToAddRows = false;

                foreach (DataGridViewColumn column in dgv_product.Columns)
                {
                    if (column.Name != "ProductId" && column.Name != "ProductName" && column.Name != "ProductPrice")
                    {
                        column.Visible = false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi tìm kiếm: " + ex.Message);
            }
        }

        private void btn_pdelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txt_pid.Text))
                {
                    MessageBox.Show("Vui lòng chọn sản phẩm để xóa!");
                    return;
                }

                DialogResult result = MessageBox.Show("Xác nhận xóa sản phẩm?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    bool success = productBL.DeleteProduct(txt_pid.Text);
                    MessageBox.Show(success ? "Xóa sản phẩm thành công!" : "Xóa sản phẩm thất bại!");
                    if (success)
                    {
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi xóa: " + ex.Message);
            }
        }

        private void btn_productImport_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrEmpty(txt_pid.Text) || !int.TryParse(txt_productImport.Text, out int quantity) || quantity <= 0)
                {
                    MessageBox.Show("Vui lòng nhập số lượng hợp lệ!");
                    return;
                }

                bool success = productBL.ImportProduct(txt_pid.Text, quantity);
                MessageBox.Show(success ? "Nhập hàng thành công!" : "Nhập hàng thất bại!");
                if (success)
                {
                    LoadData();
                }

                txt_productImport.ResetText();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi nhập hàng: " + ex.Message);
            }
        }

        private string GenerateProductId()
        {
            try
            {
                var products = productBL.GetAllProducts();
                int maxId = products.Any() ? products.Max(p => int.Parse(p.ProductId.Replace("P", ""))) : 0;
                return $"P{(maxId + 1):D3}";
            }
            catch
            {
                return "P001";
            }
        }
    }
}