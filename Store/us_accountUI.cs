using System;
using System.Data;
using System.Windows.Forms;
using BLL;
using DTO;

namespace Store
{
    public partial class us_accountUI : UserControl
    {
        private AccountBL dbAccount = new AccountBL();
        private bool isAdd = false;

        public us_accountUI()
        {
            InitializeComponent();
            txt_accountPassword.UseSystemPasswordChar = true; 
        }

        private void us_accountUI_Load(object sender, EventArgs e)
        {
            btn_accountCancel.Enabled = false;
            btn_accountDelete.Enabled = false;
            btn_accountSave.Enabled = false;
            txt_accountUsername.Enabled = false;
            txt_accountPassword.Enabled = false;
            txt_accountEID.Enabled = false;
            rb_employee.Enabled = false;
            rb_manger.Enabled = false;
            cb_accountEName.Enabled = false;
            LoadData();
            PopulateEmployeeNames();
        }

        private void LoadData()
        {
            try
            {
                DataSet ds = dbAccount.GetAllAccounts();
                dtgv_accountList.DataSource = ds.Tables[0];
                CustomizeAccountDataGridView();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Không hiển thị được thông tin, Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void PopulateEmployeeNames()
        {
            try
            {
                cb_accountEName.Items.Clear();
                var names = dbAccount.GetENames();
                foreach (var name in names)
                {
                    cb_accountEName.Items.Add(name);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải danh sách nhân viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void CustomizeAccountDataGridView()
        {
            dtgv_accountList.AllowUserToAddRows = false;
            if (dtgv_accountList.Columns.Contains("a_username")) dtgv_accountList.Columns["a_username"].HeaderText = "Tên đăng nhập";
            if (dtgv_accountList.Columns.Contains("a_password")) dtgv_accountList.Columns["a_password"].HeaderText = "Mật khẩu";
            if (dtgv_accountList.Columns.Contains("e_id")) dtgv_accountList.Columns["e_id"].HeaderText = "Mã nhân viên";
            if (dtgv_accountList.Columns.Contains("e_name")) dtgv_accountList.Columns["e_name"].HeaderText = "Tên nhân viên";
            if (dtgv_accountList.Columns.Contains("a_status")) dtgv_accountList.Columns["a_status"].HeaderText = "Trạng thái";
            if (dtgv_accountList.Columns.Contains("isRole"))
            {
                dtgv_accountList.Columns["isRole"].HeaderText = "Vai trò";
            }
            // Hide sensitive or unused columns
            if (dtgv_accountList.Columns.Contains("a_password")) dtgv_accountList.Columns["a_password"].Visible = false;
            if (dtgv_accountList.Columns.Contains("a_status")) dtgv_accountList.Columns["a_status"].Visible = false;
            // Format isRole column
            if (dtgv_accountList.Columns.Contains("isRole"))
            {
                dtgv_accountList.Columns["isRole"].DefaultCellStyle.FormatProvider = new RoleFormatter();
            }
        }

        private void ResetContent()
        {
            txt_accountUsername.Clear();
            txt_accountPassword.Clear();
            txt_accountEID.Clear();
            cb_accountEName.SelectedIndex = -1;
            rb_manger.Checked = false;
            rb_employee.Checked = false;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txt_accountUsername.Text))
            {
                MessageBox.Show("Tên đăng nhập không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (string.IsNullOrWhiteSpace(txt_accountPassword.Text))
            {
                MessageBox.Show("Mật khẩu không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cb_accountEName.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn tên nhân viên!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!rb_employee.Checked && !rb_manger.Checked)
            {
                MessageBox.Show("Vui lòng chọn vai trò (Nhân viên hoặc Quản lý)!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btn_accountAdd_Click(object sender, EventArgs e)
        {
            isAdd = true;
            btn_accountAdd.Enabled = false;
            btn_accountUpdate.Enabled = false;
            btn_accountDelete.Enabled = false;
            btn_accountSave.Enabled = true;
            btn_accountCancel.Enabled = true;
            txt_accountUsername.Enabled = true;
            txt_accountPassword.Enabled = true;
            txt_accountEID.Enabled = true;
            cb_accountEName.Enabled = true;
            rb_employee.Enabled = true;
            rb_manger.Enabled = true;
            ResetContent();
        }

        private void btn_accountUpdate_Click(object sender, EventArgs e)
        {
            if (dtgv_accountList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            isAdd = false;
            btn_accountAdd.Enabled = false;
            btn_accountUpdate.Enabled = false;
            btn_accountDelete.Enabled = false;
            btn_accountSave.Enabled = true;
            btn_accountCancel.Enabled = true;
            txt_accountUsername.Enabled = false; 
            txt_accountPassword.Enabled = true;
            txt_accountEID.Enabled = false; 
            cb_accountEName.Enabled = true;
            rb_employee.Enabled = true;
            rb_manger.Enabled = true;

            
            DataGridViewRow row = dtgv_accountList.SelectedRows[0];
            txt_accountUsername.Text = row.Cells["a_username"].Value?.ToString();
            txt_accountPassword.Text = row.Cells["a_password"].Value?.ToString();
            txt_accountEID.Text = row.Cells["e_id"].Value?.ToString();
            cb_accountEName.SelectedItem = row.Cells["e_name"].Value?.ToString();
            bool isRole = Convert.ToBoolean(row.Cells["isRole"].Value); // Updated to use IsRole
            rb_manger.Checked = isRole;
            rb_employee.Checked = !isRole;
        }


        private void btn_accountSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs())
                return;

            try
            {
                string employeeId = dbAccount.GetEIdByName(cb_accountEName.SelectedItem.ToString());
                if (string.IsNullOrEmpty(employeeId))
                {
                    MessageBox.Show("Mã nhân viên không hợp lệ. Vui lòng chọn lại nhân viên!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                AccountDTO account = new AccountDTO
                {
                    Username = txt_accountUsername.Text.Trim(),
                    Password = txt_accountPassword.Text.Trim(),
                    EmployeeId = employeeId,
                    EmployeeName = cb_accountEName.SelectedItem.ToString(),
                    Status = true,
                    IsRole = rb_manger.Checked 
                };

                bool success;
                string message;
                if (isAdd)
                {
                    success = dbAccount.AddAccount(account);
                    message = success ? "Thêm tài khoản thành công!" : "Thêm tài khoản thất bại!";
                }
                else
                {
                    success = dbAccount.UpdateAccount(account);
                    message = success ? "Cập nhật tài khoản thành công!" : "Cập nhật tài khoản thất bại! Kiểm tra xem tài khoản có tồn tại không.";
                }

                MessageBox.Show(message, success ? "Thành công" : "Lỗi", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                if (success)
                {
                    LoadData();
                    ResetContent();
                    btn_accountAdd.Enabled = true;
                    btn_accountUpdate.Enabled = true;
                    btn_accountDelete.Enabled = false;
                    btn_accountSave.Enabled = false;
                    btn_accountCancel.Enabled = false;
                    txt_accountUsername.Enabled = false;
                    txt_accountPassword.Enabled = false;
                    txt_accountEID.Enabled = false;
                    cb_accountEName.Enabled = false;
                    rb_employee.Enabled = false;
                    rb_manger.Enabled = false;
                    isAdd = false;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_accountDelete_Click(object sender, EventArgs e)
        {
            if (dtgv_accountList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Vui lòng chọn một tài khoản để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string username = dtgv_accountList.SelectedRows[0].Cells["a_username"].Value?.ToString();
            if (string.IsNullOrEmpty(username))
            {
                MessageBox.Show("Tên đăng nhập không hợp lệ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa tài khoản {username}?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                try
                {
                    bool success = dbAccount.DeleteAccount(username);
                    MessageBox.Show(success ? "Xóa tài khoản thành công!" : "Xóa tài khoản thất bại! Kiểm tra xem tài khoản có tồn tại hoặc bị ràng buộc không.",
                        success ? "Thành công" : "Lỗi", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                    if (success)
                    {
                        LoadData();
                        ResetContent();
                        btn_accountDelete.Enabled = false;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa tài khoản: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
        private void btn_accountCancel_Click(object sender, EventArgs e)
        {
            ResetContent();
            btn_accountAdd.Enabled = true;
            btn_accountUpdate.Enabled = true;
            btn_accountDelete.Enabled = false;
            btn_accountSave.Enabled = false;
            btn_accountCancel.Enabled = false;
            txt_accountUsername.Enabled = false;
            txt_accountPassword.Enabled = false;
            txt_accountEID.Enabled = false;
            cb_accountEName.Enabled = false;
            rb_employee.Enabled = false;
            rb_manger.Enabled = false;
            isAdd = false;
        }

        

        private void btn_findAccount_Click(object sender, EventArgs e)
        {
            try
            {
                DataSet ds = dbAccount.FindAccount(txt_findAccount.Text.Trim());
                dtgv_accountList.DataSource = ds.Tables[0];
                CustomizeAccountDataGridView();
                if (ds.Tables[0].Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy tài khoản nào!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_reload_Click(object sender, EventArgs e)
        {
            LoadData();
            PopulateEmployeeNames();
            ResetContent();
        }

        private void dtgv_accountList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                btn_accountDelete.Enabled = true;
                DataGridViewRow row = dtgv_accountList.Rows[e.RowIndex];
                txt_accountUsername.Text = row.Cells["a_username"].Value?.ToString();
                txt_accountPassword.Text = row.Cells["a_password"].Value?.ToString();
                txt_accountEID.Text = row.Cells["e_id"].Value?.ToString();
                cb_accountEName.SelectedItem = row.Cells["e_name"].Value?.ToString();
                bool isRole = Convert.ToBoolean(row.Cells["isRole"].Value);
                rb_manger.Checked = isRole;
                rb_employee.Checked = !isRole;
            }
        }

        private void cb_accountEName_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cb_accountEName.SelectedIndex != -1)
            {
                try
                {
                    string employeeId = dbAccount.GetEIdByName(cb_accountEName.SelectedItem.ToString());
                    txt_accountEID.Text = employeeId;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi lấy mã nhân viên: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    txt_accountEID.Clear();
                }
            }
            else
            {
                txt_accountEID.Clear();
            }
        }

        private void cb_accountEName_SelectedValueChanged(object sender, EventArgs e)
        {
            // Optional: Handle if additional logic is needed
        }
    }

    public class RoleFormatter : IFormatProvider, ICustomFormatter
    {
        public object GetFormat(Type formatType)
        {
            return this;
        }

        public string Format(string format, object arg, IFormatProvider formatProvider)
        {
            if (arg is bool role)
            {
                return role ? "Quản lý" : "Nhân viên";
            }
            return arg?.ToString() ?? string.Empty;
        }
    }
}