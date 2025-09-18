using System;
using System.Security.Policy;
using System.Windows.Forms;
using BLL;
using DTO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Store
{
    public partial class frm_typeList : Form
    {
        private TypeProductBL dbType = new TypeProductBL();
        private bool addFlag;

        public frm_typeList()
        {
            InitializeComponent();
        }

        private void frm_typeList_Load(object sender, EventArgs e)
        {
            btn_typeCancel.Enabled = false;
            btn_typeSave.Enabled = false;
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                var types = dbType.GetAllTypes();
                dtgv_typeList.DataSource = types;
                dtgv_typeList.Columns["TypeID"].HeaderText = "Mã loại";
                dtgv_typeList.Columns["TypeName"].HeaderText = "Tên loại";
                dtgv_typeList.Columns["Status"].Visible = false; // Ẩn cột Status
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tải dữ liệu: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            InitialStatus();
        }

        private void InitialStatus()
        {
            NotFillingStatus();
            ClearTextBox();
            btn_typeAdd.Enabled = true;
            btn_typeUpdate.Enabled = true;
            btn_typeCancel.Enabled = false;
            btn_typeSave.Enabled = false;
            btn_typeDelete.Enabled = false;
            txt_findType.Enabled = true;
            btn_findType.Enabled = true;
        }

        private void ClearTextBox()
        {
            txt_typeID.Text = string.Empty;
            txt_typeName.Text = string.Empty;
            txt_findType.Text = string.Empty;
        }

        private void NotFillingStatus()
        {
            txt_typeID.Enabled = false;
            txt_typeName.Enabled = false;
        }

        private void FillingStatus()
        {
            txt_typeID.Enabled = true;
            txt_typeName.Enabled = true;
        }

        private void btn_typeAdd_Click(object sender, EventArgs e)
        {
            addFlag = true;
            btn_typeDelete.Enabled = false;
            btn_typeCancel.Enabled = true;
            btn_typeSave.Enabled = true;
            btn_typeUpdate.Enabled = false;
            btn_typeAdd.Enabled = false;
            txt_findType.Text = string.Empty;
            txt_findType.Enabled = false;
            btn_findType.Enabled = false;

            FillingStatus();
            ClearTextBox();
            txt_typeID.Text = GenerateTypeID(); // Tạo mã loại tự động
            txt_typeID.Enabled = false;
        }

        private void btn_typeUpdate_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_typeID.Text))
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm để sửa.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            addFlag = false;
            btn_typeDelete.Enabled = false;
            btn_typeCancel.Enabled = true;
            btn_typeSave.Enabled = true;
            btn_typeAdd.Enabled = false;
            btn_typeUpdate.Enabled = false;
            txt_typeID.Enabled = false;
            txt_findType.Text = string.Empty;
            txt_findType.Enabled = false;
            btn_findType.Enabled = false;

            FillingStatus();
        }

        private void btn_typeCancel_Click(object sender, EventArgs e)
        {
            InitialStatus();
        }

        private void btn_typeSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_typeID.Text) || string.IsNullOrEmpty(txt_typeName.Text))
            {
                MessageBox.Show("Vui lòng điền đầy đủ thông tin.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            try
            {
                var type = new TypeProductDTO
                    {
                    TypeID = txt_typeID.Text.Trim(),
                    TypeName = txt_typeName.Text.Trim(),
                    Status = true
                }
                ;

                if (addFlag)
                {
                    dbType.AddType(type);
                    MessageBox.Show("Thêm loại sản phẩm thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    dbType.UpdateType(type);
                    MessageBox.Show("Cập nhật loại sản phẩm thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                LoadData();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_findType_Click(object sender, EventArgs e)
        {
            try
            {
                var types = dbType.FindTypes(txt_findType.Text.Trim());
                dtgv_typeList.DataSource = types;
                dtgv_typeList.Columns["TypeID"].HeaderText = "Mã loại";
                dtgv_typeList.Columns["TypeName"].HeaderText = "Tên loại";
                dtgv_typeList.Columns["Status"].Visible = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Lỗi khi tìm kiếm: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_typeDelete_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txt_typeID.Text))
            {
                MessageBox.Show("Vui lòng chọn loại sản phẩm cần xóa.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DialogResult response = MessageBox.Show($"Bạn có chắc chắn muốn xóa loại sản phẩm {txt_typeName.Text} không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (response == DialogResult.Yes)
            {
                try
                {
                    dbType.DeleteType(txt_typeID.Text);
                    MessageBox.Show("Xóa loại sản phẩm thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadData();
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Lỗi khi xóa: {ex.Message}", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dtgv_typeList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txt_typeID.Text = dtgv_typeList.Rows[e.RowIndex].Cells["TypeID"].Value?.ToString();
                txt_typeName.Text = dtgv_typeList.Rows[e.RowIndex].Cells["TypeName"].Value?.ToString();
                btn_typeDelete.Enabled = true;
            }
        }

        private string GenerateTypeID()
        {
            // Tạo mã loại tự động (ví dụ: T001, T002, ...)
            var types = dbType.GetAllTypes();
            int maxId = 0;
            foreach (var type in types)
            {
                if (type.TypeID.StartsWith("T") && int.TryParse(type.TypeID.Substring(1), out int id))
                {
                    maxId = Math.Max(maxId, id);
                }
            }
            return $"T{(maxId + 1):D3}";
        }

        private void guna2ControlBox1_Click(object sender, EventArgs e)
        {

        }
    }
}