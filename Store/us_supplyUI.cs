using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using BLL;
using DTO;
using Guna.UI2.WinForms;

namespace Store
{
    public partial class us_supplyUI : UserControl
    {
        private readonly SupplyBL dbSupply;
        private bool Flag; 

        public us_supplyUI()
        {
            InitializeComponent();
            dbSupply = new SupplyBL();
            LoadData();
        }

        private void LoadData()
        {
            try
            {
                // Disable input fields
                txt_supplyID.Enabled = false;
                txt_supplyAddress.Enabled = false;
                txt_supplyName.Enabled = false;
                txt_supplyPhone.Enabled = false;
                cb_nameProduct.Enabled = false;

                // Reset input field styles
                ResetTextBoxStyles();

                // Clear input fields
                txt_supplyID.Text = string.Empty;
                txt_supplyName.Text = string.Empty;
                txt_supplyPhone.Text = string.Empty;
                txt_supplyAddress.Text = string.Empty;
                cb_nameProduct.SelectedIndex = -1;

                // Load supplier data
                DataTable dtSupply = new DataTable();
                dtSupply.Clear();
                DataSet ds = dbSupply.GetSupplyList();
                dtSupply = ds.Tables[0];
                dtgv_supplyList.DataSource = dtSupply;

                // Configure DataGridView
                dtgv_supplyList.AutoResizeColumns();
                int width = dtgv_supplyList.Width / 5;
                for (int i = 0; i < dtgv_supplyList.Columns.Count - 1; i++)
                    dtgv_supplyList.Columns[i].Width = width;
                dtgv_supplyList.AllowUserToAddRows = false;
                dtgv_supplyList.Columns["s_status"].Visible = false;

                // Load product names into ComboBox
                cb_nameProduct.Items.Clear();
                cb_nameProduct.Items.AddRange(dbSupply.GetProductNames().ToArray());

                // Set button states
                btn_supplyAdd.Enabled = true;
                btn_supplyDelete.Enabled = false;
                btn_supplySave.Enabled = false;
                btn_supplyUpdate.Enabled = false;
                btn_findSupply.Enabled = true;
                btn_supplyCancel.Enabled = false;
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error loading data: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void us_supplyUI_Load(object sender, EventArgs e)
        {
            btn_supplySave.Enabled = false;
            btn_supplyCancel.Enabled = false;
            btn_supplyDelete.Enabled = false;
            btn_supplyUpdate.Enabled = false;
        }

        private void btn_supplyAdd_Click(object sender, EventArgs e)
        {
            Flag = true;
            btn_supplySave.Enabled = true;
            btn_supplyCancel.Enabled = true;
            btn_supplyAdd.Enabled = false;
            btn_supplyUpdate.Enabled = false;
            btn_supplyDelete.Enabled = false;

            // Clear and enable input fields
           txt_supplyID.Text = dbSupply.AutoGenerateSupplyId();
            txt_supplyName.Text = string.Empty;
            txt_supplyPhone.Text = string.Empty;
            txt_supplyAddress.Text = string.Empty;
            cb_nameProduct.SelectedIndex = -1;

            ResetTextBoxStyles();

            txt_supplyID.Enabled = false; // Auto-generated, non-editable
            txt_supplyAddress.Enabled = true;
            txt_supplyName.Enabled = true;
            txt_supplyPhone.Enabled = true;
            cb_nameProduct.Enabled = true;
        }

        private void btn_supplyUpdate_Click(object sender, EventArgs e)
        {
            if (dtgv_supplyList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a supplier to update.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            Flag = false;
            btn_supplySave.Enabled = true;
            btn_supplyCancel.Enabled = true;
            btn_supplyAdd.Enabled = false;
            btn_supplyUpdate.Enabled = false;
            btn_supplyDelete.Enabled = false;

            txt_supplyID.Enabled = false;
            txt_supplyAddress.Enabled = true;
            txt_supplyName.Enabled = true;
            txt_supplyPhone.Enabled = true;
            cb_nameProduct.Enabled = true;

            ResetTextBoxStyles();
        }

        private void btn_supplySave_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txt_supplyID.Text) ||
                    string.IsNullOrWhiteSpace(txt_supplyName.Text) ||
                    string.IsNullOrWhiteSpace(txt_supplyAddress.Text) ||
                    string.IsNullOrWhiteSpace(txt_supplyPhone.Text) ||
                    cb_nameProduct.SelectedItem == null)
                {
                    MessageBox.Show("All fields must be filled.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    HighlightInvalidFields();
                    return;
                }

                var supply = new SupplyDTO
                {
                    Id = txt_supplyID.Text.Trim(),
                    Name = txt_supplyName.Text.Trim(),
                    Address = txt_supplyAddress.Text.Trim(),
                    Phone = txt_supplyPhone.Text.Trim(),
                    ProductId = dbSupply.GetProductIdByName(cb_nameProduct.SelectedItem.ToString()),
                    Status = true // Default to active
                };

                bool success;
                if (Flag)
                {
                    success = dbSupply.AddSupply(supply);
                    MessageBox.Show(success ? "Supplier added successfully!" : "Failed to add supplier.",
                        "Result", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                }
                else
                {
                    success = dbSupply.UpdateSupply(supply);
                    MessageBox.Show(success ? "Supplier updated successfully!" : "Failed to update supplier.",
                        "Result", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                }

                if (success)
                {
                    LoadData();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_supplyCancel_Click(object sender, EventArgs e)
        {
            LoadData();
            txt_findSupply.Text = string.Empty;
        }

        private void btn_supplyDelete_Click(object sender, EventArgs e)
        {
            if (dtgv_supplyList.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a supplier to delete.", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this supplier?",
                    "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    string s_id = txt_supplyID.Text;
                    bool success = dbSupply.DeleteSupply(s_id);
                    MessageBox.Show(success ? "Supplier deleted successfully!" : "Failed to delete supplier.",
                        "Result", MessageBoxButtons.OK, success ? MessageBoxIcon.Information : MessageBoxIcon.Error);
                    if (success)
                    {
                        LoadData();
                    }
                }
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error deleting supplier: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txt_findSupply_TextChanged(object sender, EventArgs e)
        {
            btn_findSupply.Enabled = !string.IsNullOrWhiteSpace(txt_findSupply.Text);
            btn_supplyCancel.Enabled = true;
        }

        private void btn_findSupply_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txt_findSupply.Text))
            {
                LoadData();
                return;
            }

            try
            {
                DataTable dtSupply = new DataTable();
                dtSupply.Clear();
                DataSet ds = dbSupply.FindSupply(txt_findSupply.Text);
                dtSupply = ds.Tables[0];
                dtgv_supplyList.DataSource = dtSupply;

                dtgv_supplyList.AutoResizeColumns();
                int width = dtgv_supplyList.Width / 5;
                for (int i = 0; i < dtgv_supplyList.Columns.Count - 1; i++)
                    dtgv_supplyList.Columns[i].Width = width;
                dtgv_supplyList.AllowUserToAddRows = false;
                dtgv_supplyList.Columns["s_status"].Visible = false;
            }
            catch (SqlException ex)
            {
                MessageBox.Show($"Error searching suppliers: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dtgv_supplyList_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dtgv_supplyList.Rows[e.RowIndex];
                txt_supplyID.Text = row.Cells["s_id"].Value.ToString();
                txt_supplyName.Text = row.Cells["s_name"].Value.ToString();
                txt_supplyAddress.Text = row.Cells["s_address"].Value.ToString();
                txt_supplyPhone.Text = row.Cells["s_phone"].Value.ToString();
                string p_name = dbSupply.GetProductNameForSupplier(txt_supplyID.Text);
                cb_nameProduct.SelectedItem = p_name;

                btn_supplyUpdate.Enabled = true;
                btn_supplyDelete.Enabled = true;

                ResetTextBoxStyles();
            }
        }

        private void ResetTextBoxStyles()
        {
            txt_supplyID.BorderColor = Color.FromArgb(58, 136, 145);
            txt_supplyName.BorderColor = Color.FromArgb(58, 136, 145);
            txt_supplyAddress.BorderColor = Color.FromArgb(58, 136, 145);
            txt_supplyPhone.BorderColor = Color.FromArgb(58, 136, 145);
        }

        private void HighlightInvalidFields()
        {
            if (string.IsNullOrWhiteSpace(txt_supplyID.Text))
                txt_supplyID.BorderColor = Color.Red;
            if (string.IsNullOrWhiteSpace(txt_supplyName.Text))
                txt_supplyName.BorderColor = Color.Red;
            if (string.IsNullOrWhiteSpace(txt_supplyAddress.Text))
                txt_supplyAddress.BorderColor = Color.Red;
            if (string.IsNullOrWhiteSpace(txt_supplyPhone.Text))
                txt_supplyPhone.BorderColor = Color.Red;
        }
    }
}