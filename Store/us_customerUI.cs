using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using BLL;
using DTO;

namespace Store
{
    public partial class us_customerUI : UserControl
    {
        public AccountBL tk;
        public bool isRole;

        private readonly CustomerBL dbCustomer;
        private bool addFlag;
        private static int customerCounter = 1;
        public us_customerUI()
        {
            InitializeComponent();
            dbCustomer = new CustomerBL();
        }

        public void setRole()
        {
            btn_customerDelete.Enabled = isRole;
        }

        void loadData()
        {
            try
            {
                List<CustomerDTO> customers = dbCustomer.GetAllCustomers();
                dtgv_customerList.DataSource = customers;

                setDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không load được dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

         
            initial_Status();
        }

        void initial_Status()
        {
            not_fillingStatus();
            clearTextbox();

            btn_customerAdd.Enabled = true;
            btn_customerUpdate.Enabled = true;
            btn_customerDelete.Enabled = false;
            btn_customerSave.Enabled = false;
            btn_customerCancel.Enabled = false;
        }

        void setDataGridView()
        {
            if (dtgv_customerList != null)
            {
               
                dtgv_customerList.Columns[nameof(CustomerDTO.CustomerID)].HeaderText = "ID";
                dtgv_customerList.Columns[nameof(CustomerDTO.Name)].HeaderText = "Tên";
                dtgv_customerList.Columns[nameof(CustomerDTO.Gender)].HeaderText = "Giới tính";
                dtgv_customerList.Columns[nameof(CustomerDTO.BirthDate)].HeaderText = "Sinh nhật";
                dtgv_customerList.Columns[nameof(CustomerDTO.Address)].HeaderText = "Địa chỉ";
                dtgv_customerList.Columns[nameof(CustomerDTO.Phone)].HeaderText = "Phone";
                dtgv_customerList.Columns[nameof(CustomerDTO.Point)].HeaderText = "Điểm";
                dtgv_customerList.Columns[nameof(CustomerDTO.Status)].HeaderText = "Trạng thái";

                
                dtgv_customerList.Columns[nameof(CustomerDTO.Gender)].DisplayIndex = 2;
                dtgv_customerList.Columns[nameof(CustomerDTO.Gender)].ValueType = typeof(bool);
                dtgv_customerList.Columns[nameof(CustomerDTO.Gender)].DefaultCellStyle.FormatProvider = new GenderFormatter();

                
                dtgv_customerList.Columns[nameof(CustomerDTO.BirthDate)].Visible = false;
                dtgv_customerList.Columns[nameof(CustomerDTO.Address)].Visible = false;
                dtgv_customerList.Columns[nameof(CustomerDTO.Status)].Visible = false;

                
                dtgv_customerList.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
               
              
            }
        }

        void not_fillingStatus()
        {
            txt_customerID.Enabled = false;
            txt_customerName.Enabled = false;
            rb_customerMale.Enabled = false;
            rb_customerFemale.Enabled = false;
            dtp_customerBirthdate.Enabled = false;
            txt_customerAddress.Enabled = false;
            txt_customerPhone.Enabled = false;
            txt_customerPoint.Enabled = false;
        }

        void fillingStatus()
        {
            txt_customerID.Enabled = true;
            txt_customerName.Enabled = true;
            rb_customerMale.Enabled = true;
            rb_customerFemale.Enabled = true;
            dtp_customerBirthdate.Enabled = true;
            txt_customerAddress.Enabled = true;
            txt_customerPhone.Enabled = true;
            txt_customerPoint.Enabled = true;
        }

        void clearTextbox()
        {
            txt_customerID.Text = string.Empty;
            txt_customerName.Text = string.Empty;
            txt_customerAddress.Text = string.Empty;
            txt_customerPhone.Text = string.Empty;
            txt_customerPoint.Text = string.Empty;
            txt_findCustomer.Text = string.Empty;
            rb_customerMale.Checked = false;
            rb_customerFemale.Checked = false;
            dtp_customerBirthdate.Value = DateTime.Now;
        }

        private string AutoGenerateID()
        {
            string id = $"CUS{customerCounter:D2}";
            customerCounter++;
            return id;
        }


        public void us_customerUI_Load(object sender, EventArgs e)
        {
            loadData();
            setRole();
        }

        private void btn_customerAdd_Click(object sender, EventArgs e)
        {
            addFlag = true;
            btn_customerAdd.Enabled = false;
            btn_customerSave.Enabled = true;
            btn_customerCancel.Enabled = true;
            btn_customerUpdate.Enabled = false;
            btn_customerDelete.Enabled = false;

            
            fillingStatus();
            clearTextbox();
            txt_customerID.Text = AutoGenerateID();
            txt_customerID.Enabled = false;
            txt_customerPoint.Text = "0";
            txt_customerPoint.Enabled = false;
        }

        private void btn_customerUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_customerID.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần chỉnh sửa thông tin.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            addFlag = false;
            btn_customerAdd.Enabled = false;
            btn_customerSave.Enabled = true;
            btn_customerCancel.Enabled = true;
            btn_customerUpdate.Enabled = false;
            btn_customerDelete.Enabled = false;

           
            fillingStatus();
            txt_customerID.Enabled = false;
        }

        private void btn_customerSave_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(txt_customerID.Text) ||
                string.IsNullOrWhiteSpace(txt_customerName.Text) ||
                string.IsNullOrWhiteSpace(txt_customerAddress.Text) ||
                string.IsNullOrWhiteSpace(txt_customerPhone.Text) ||
                (!rb_customerMale.Checked && !rb_customerFemale.Checked))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.", "Cảnh báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                CustomerDTO customer = new CustomerDTO
                {
                    CustomerID = txt_customerID.Text.Trim(),
                    Name = txt_customerName.Text.Trim(),
                    Gender = rb_customerMale.Checked, 
                    BirthDate = dtp_customerBirthdate.Value,
                    Address = txt_customerAddress.Text.Trim(),
                    Phone = txt_customerPhone.Text.Trim(),
                    Point = int.TryParse(txt_customerPoint.Text.Trim(), out int point) ? point : 0,
                    Status = true
                };

                bool success;
                string message;

                if (addFlag)
                {
                    success = dbCustomer.AddCustomer(customer);
                    message = success ? "Thêm khách hàng thành công!" : "Thêm khách hàng không thành công.";
                }
                else
                {
                    success = dbCustomer.UpdateCustomer(customer);
                    message = success ? "Cập nhật thông tin khách hàng thành công!" : "Cập nhật không thành công.";
                }

                MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK,
                    success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                if (success)
                {
                    loadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_customerCancel_Click(object sender, EventArgs e)
        {
            initial_Status();
        }

        private void dtgv_customerList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dtgv_customerList.Rows.Count <= e.RowIndex)
                return;

            try
            {
                var customer = dtgv_customerList.Rows[e.RowIndex].DataBoundItem as CustomerDTO;
                if (customer != null)
                {
                    txt_customerID.Text = customer.CustomerID;
                    txt_customerName.Text = customer.Name;
                    rb_customerMale.Checked = customer.Gender; 
                    rb_customerFemale.Checked = !customer.Gender; 
                    dtp_customerBirthdate.Value = customer.BirthDate;
                    txt_customerAddress.Text = customer.Address;
                    txt_customerPhone.Text = customer.Phone;
                    txt_customerPoint.Text = customer.Point.ToString();

                    btn_customerDelete.Enabled = isRole;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi chọn khách hàng: {ex.Message}", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_findCustomer_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrWhiteSpace(txt_findCustomer.Text))
            {
                try
                {
                    List<CustomerDTO> customers = dbCustomer.SearchCustomers(txt_findCustomer.Text.Trim());
                    dtgv_customerList.DataSource = customers;
                    setDataGridView();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                loadData();
            }
        }

        private void btn_customerDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_customerID.Text))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa.", "Lỗi",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult response = MessageBox.Show("Bạn có chắc chắn muốn xóa khách hàng?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (response == DialogResult.Yes)
            {
                try
                {
                    bool success = dbCustomer.DeleteCustomer(txt_customerID.Text.Trim());
                    MessageBox.Show(success ? "Xóa khách hàng thành công!" : "Xóa khách hàng không thành công.",
                        "Thông báo", MessageBoxButtons.OK,
                        success ? MessageBoxIcon.Information : MessageBoxIcon.Error);

                    if (success)
                    {
                        loadData();
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa: {ex.Message}", "Lỗi",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }

    
    public class GenderFormatter : IFormatProvider, ICustomFormatter
    {
        public object GetFormat(Type formatType)
        {
            return formatType == typeof(ICustomFormatter) ? this : null;
        }

        public string Format(string format, object arg, IFormatProvider formatProvider)
        {
            if (arg is bool gender)
            {
                return gender ? "Nam" : "Nữ";
            }
            return arg?.ToString() ?? string.Empty;
        }
    }
}