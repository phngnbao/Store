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
    public partial class us_employeeUI : UserControl
    {
        private EmployeeBL dbEmployee;
        private bool isAdding;

        public us_employeeUI()
        {
            InitializeComponent();
            dbEmployee = new EmployeeBL();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                
                txt_employeeID.Enabled = false;
                txt_employeeName.Enabled = false;
                txt_employeePhone.Enabled = false;
                txt_employeeAddress.Enabled = false;
                num_employeeSalary.Enabled = false;
                cb_employeeRole.Enabled = false;
                dtp_employeeBirthdate.Enabled = false;
                dtp_employeeHireDate.Enabled = true;
                rb_employeeFemale.Enabled = false;
                rb_employeeMale.Enabled = false;

                
                List<EmployeeDTO> employees = dbEmployee.GetAllEmployees();
                dgv_Employee.DataSource = employees;

                
                dgv_Employee.AllowUserToAddRows = false;
                dgv_Employee.AutoGenerateColumns = false;
                ConfigureDataGridViewColumns();

                
                txt_employeeID.ResetText();
                txt_employeeName.ResetText();
                txt_employeePhone.ResetText();
                txt_findEmployee.ResetText();
                txt_employeeAddress.ResetText();
                num_employeeSalary.Value = 0;
                cb_employeeRole.SelectedIndex = -1;
                rb_employeeFemale.Checked = false;
                rb_employeeMale.Checked = false;

                
                btn_employeeAdd.Enabled = true;
                btn_employeeDelete.Enabled = true;
                btn_employeeSave.Enabled = false;
                btn_employeeUpdate.Enabled = true;
                btn_findEmployee.Enabled = false;
                btn_employeeCancel.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ConfigureDataGridViewColumns()
        {
            
            dgv_Employee.Columns.Clear();

            
            dgv_Employee.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "EmployeeID",
                HeaderText = "Mã NV",
                Name = "EmployeeID",
                Visible = true
            });
            dgv_Employee.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Name",
                HeaderText = "Tên NV",
                Name = "Name",
                Visible = true
            });
            dgv_Employee.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Phone",
                HeaderText = "SĐT",
                Name = "Phone",
                Visible = true
            });
            dgv_Employee.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Position",
                HeaderText = "Chức vụ",
                Name = "Position",
                Visible = true
            });
            dgv_Employee.Columns.Add(new DataGridViewTextBoxColumn
            {
                DataPropertyName = "Salary",
                HeaderText = "Lương",
                Name = "Salary",
                Visible = true
            });

            
            foreach (DataGridViewColumn col in dgv_Employee.Columns)
            {
                if (col.Name != "EmployeeID" && col.Name != "Name" &&
                    col.Name != "Phone" && col.Name != "Position" &&
                    col.Name != "Salary")
                {
                    col.Visible = false;
                }
            }

            
            int width = dgv_Employee.Width / 5;
            foreach (DataGridViewColumn col in dgv_Employee.Columns)
            {
                if (col.Visible) col.Width = width;
            }

            
            dgv_Employee.CellFormatting += DgvEmployee_CellFormatting;
        }

        private void DgvEmployee_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;

            string columnName = dgv_Employee.Columns[e.ColumnIndex].DataPropertyName;

            if (e.Value != null)
            {
                bool boolValue;
                switch (columnName)
                {
                    case "Gender":
                        if (bool.TryParse(e.Value.ToString(), out boolValue))
                        {
                            e.Value = boolValue ? "Nam" : "Nữ";
                            e.FormattingApplied = true;
                        }
                        break;
                    case "Position":
                        if (bool.TryParse(e.Value.ToString(), out boolValue))
                        {
                            e.Value = boolValue ? "Quản Lí" : "Nhân Viên";
                            e.FormattingApplied = true;
                        }
                        break;
                    case "Status":
                        if (bool.TryParse(e.Value.ToString(), out boolValue))
                        {
                            e.Value = boolValue ? "Hoạt động" : "Không hoạt động";
                            e.FormattingApplied = true;
                        }
                        break;
                }
            }
        }

        private void us_employeeUI_Load(object sender, EventArgs e)
        {
            cb_employeeRole.Items.AddRange(new object[] { "Nhân Viên", "Quản Lí" });
            btn_employeeSave.Enabled = false;
            btn_employeeCancel.Enabled = false;
            btn_employeeDelete.Enabled = true;
            btn_findEmployee.Enabled = false;
        }

        private void btn_employeeAdd_Click(object sender, EventArgs e)
        {
            isAdding = true;
            btn_employeeSave.Enabled = true;
            btn_employeeCancel.Enabled = true;
            btn_employeeAdd.Enabled = false;
            btn_employeeUpdate.Enabled = false;

            txt_employeeID.Enabled = true;
            txt_employeeName.Enabled = true;
            txt_employeePhone.Enabled = true;
            txt_employeeAddress.Enabled = true;
            num_employeeSalary.Enabled = true;
            cb_employeeRole.Enabled = true;
            dtp_employeeBirthdate.Enabled = true;
            dtp_employeeHireDate.Enabled = true;
            rb_employeeFemale.Enabled = true;
            rb_employeeMale.Enabled = true;

            txt_employeeID.ResetText();
            txt_employeeName.ResetText();
            txt_employeePhone.ResetText();
            txt_employeeAddress.ResetText();
            num_employeeSalary.Value = 0;
            cb_employeeRole.SelectedIndex = -1;
            rb_employeeFemale.Checked = false;
            rb_employeeMale.Checked = false;

            txt_employeeID.Text = dbEmployee.GenerateEmployeeID();
            txt_employeeID.Enabled = false;
        }

        private void btn_employeeUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_employeeID.Text))
            {
                MessageBox.Show("Vui lòng chọn một nhân viên để sửa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isAdding = false;
            btn_employeeSave.Enabled = true;
            btn_employeeCancel.Enabled = true;
            btn_employeeAdd.Enabled = false;
            btn_employeeUpdate.Enabled = false;

            txt_employeeID.Enabled = false;
            txt_employeeName.Enabled = true;
            txt_employeePhone.Enabled = true;
            txt_employeeAddress.Enabled = true;
            num_employeeSalary.Enabled = true;
            cb_employeeRole.Enabled = true;
            dtp_employeeBirthdate.Enabled = true;
            dtp_employeeHireDate.Enabled = true;
            rb_employeeFemale.Enabled = true;
            rb_employeeMale.Enabled = true;
        }

        private void btn_employeeSave_Click(object sender, EventArgs e)
        {
            try
            {
                
                if (string.IsNullOrEmpty(txt_employeeName.Text))
                    throw new ArgumentException("Tên nhân viên không được để trống.");
                if (string.IsNullOrEmpty(txt_employeePhone.Text))
                    throw new ArgumentException("Số điện thoại không được để trống.");
                if (string.IsNullOrEmpty(txt_employeeAddress.Text))
                    throw new ArgumentException("Địa chỉ không được để trống.");
                if (!rb_employeeMale.Checked && !rb_employeeFemale.Checked)
                    throw new ArgumentException("Vui lòng chọn giới tính.");
                if (cb_employeeRole.SelectedIndex == -1)
                    throw new ArgumentException("Vui lòng chọn chức vụ.");
                if (num_employeeSalary.Value <= 0)
                    throw new ArgumentException("Lương phải lớn hơn 0.");

                
                EmployeeDTO employee = new EmployeeDTO
                {
                    EmployeeID = txt_employeeID.Text.Trim(),
                    Name = txt_employeeName.Text.Trim(),
                    Gender = rb_employeeMale.Checked,
                    BirthDate = dtp_employeeBirthdate.Value,
                    Address = txt_employeeAddress.Text.Trim(),
                    Phone = txt_employeePhone.Text.Trim(),
                    Position = cb_employeeRole.SelectedItem.ToString() == "Quản Lí",
                    HireDate = dtp_employeeHireDate.Value,
                    Salary = num_employeeSalary.Value,
                    Status = true 
                };

                
                if (isAdding)
                {
                    if (dbEmployee.AddEmployee(employee))
                    {
                        MessageBox.Show("Thêm nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Không thể thêm nhân viên. Vui lòng thử lại.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
                else
                {
                    if (dbEmployee.UpdateEmployee(employee))
                    {
                        MessageBox.Show("Cập nhật nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                    else
                    {
                        MessageBox.Show("Không thể cập nhật nhân viên. Vui lòng kiểm tra lại dữ liệu.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi hệ thống: {ex.Message}\nChi tiết: {ex.StackTrace}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_employeeCancel_Click(object sender, EventArgs e)
        {
            LoadData();
        }

        private void dgv_Employee_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                try
                {
                    var employee = (EmployeeDTO)dgv_Employee.Rows[e.RowIndex].DataBoundItem;
                    txt_employeeID.Text = employee.EmployeeID;
                    txt_employeeName.Text = employee.Name;
                    rb_employeeMale.Checked = employee.Gender;
                    rb_employeeFemale.Checked = !employee.Gender;
                    dtp_employeeBirthdate.Value = employee.BirthDate;
                    txt_employeeAddress.Text = employee.Address;
                    txt_employeePhone.Text = employee.Phone;
                    cb_employeeRole.SelectedItem = employee.Position ? "Quản Lí" : "Nhân Viên";
                    dtp_employeeHireDate.Value = employee.HireDate;
                    num_employeeSalary.Value = employee.Salary;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi chọn nhân viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void btn_findEmployee_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(txt_findEmployee.Text))
            {
                try
                {
                    List<EmployeeDTO> employees = dbEmployee.SearchEmployees(txt_findEmployee.Text);
                    dgv_Employee.DataSource = employees;
                    ConfigureDataGridViewColumns();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng nhập thông tin cần tìm.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_employeeDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_employeeID.Text))
            {
                MessageBox.Show("Vui lòng chọn một nhân viên để xóa.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DialogResult result = MessageBox.Show("Xác nhận xóa nhân viên?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    if (dbEmployee.DeleteEmployee(txt_employeeID.Text))
                    {
                        MessageBox.Show("Xóa nhân viên thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        LoadData();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi xóa: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txt_findEmployee_TextChanged(object sender, EventArgs e)
        {
            btn_findEmployee.Enabled = !string.IsNullOrEmpty(txt_findEmployee.Text);
            btn_employeeCancel.Enabled = true;
        }
    }
}