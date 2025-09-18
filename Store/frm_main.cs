using System;
using System.Drawing;
using System.Windows.Forms;
using DTO;
using Store.Login;

namespace Store
{
    public partial class frm_main : Form
    {
        Color background1 = Color.FromArgb(242, 222, 186); // Màu da đậm 
        Color background2 = Color.FromArgb(255, 239, 214); // Màu da nhạt

        public AccountDTO tk { get; set; }
        public bool IsRole; 
        
        public frm_main(AccountDTO account)
        {
            InitializeComponent();
            tk = account;
            this.Load += new EventHandler(frm_main_Load);
        }

        private void frm_main_Load(object sender, EventArgs e)
        {
            hideUIItem();
            setRole();
        }

        public void setRole()
        {
            if (tk.IsRole == false)
            {
                btn_showEmployeeUI.Enabled = false;
                btn_showAccountUI.Enabled = false;
                btn_showStatistic.Enabled = false;
                lblRoleName.Text = "NV";
            }
            if (tk.IsRole == true)
            {
                btn_showEmployeeUI.Enabled = true;
                btn_showAccountUI.Enabled = true;
                btn_showStatistic.Enabled = true;
                lblRoleName.Text = "Quản lý";
            }
            lblRoleID.Text = string.IsNullOrEmpty(tk.EmployeeName) ? tk.EmployeeId : tk.EmployeeName;
        }

        private void hideUIItem()
        {
            this.us_employeeUI.Visible = false;
            this.us_productUI.Visible = false;
            this.us_customerUI.Visible = false;
            this.us_accountUI.Visible = false;
            this.us_supplyUI.Visible = false;
            this.us_paymentUI.Visible = false;
            this.us_staticUI.Visible = false;
        }

        private void makeDefaulColor()
        {
            this.btn_showPaymentUI.BackColor = background1;
            this.btn_showProductUI.BackColor = background1;
            this.btn_showCustomerUI.BackColor = background1;
            this.btn_showEmployeeUI.BackColor = background1;
            this.btn_showStatistic.BackColor = background1;
            this.btn_showSupplyUI.BackColor = background1;
            this.btn_showAccountUI.BackColor = background1;
            this.pn_navigation.BackColor = background1;
        }

        private void btn_showPaymentUI_Click(object sender, EventArgs e)
        {
            pn_notify.Text = "Đây là trang thanh toán";
            makeDefaulColor();
            hideUIItem();
            this.btn_showPaymentUI.BackColor = background2;
            us_paymentUI.Account = tk; // Truyền dữ liệu tài khoản nếu User Control hỗ trợ
            us_paymentUI.IsRole = tk.IsRole; // Truyền vai trò nếu User Control hỗ trợ
            us_paymentUI.Visible = true;
            us_paymentUI.us_paymentUI_Load(sender, e); // Gọi sự kiện Load
            us_paymentUI.BringToFront();
        }

        private void btn_showProductUI_Click(object sender, EventArgs e)
        {
            pn_notify.Text = "Đây là trang sản phẩm";
            makeDefaulColor();
            hideUIItem();
            this.btn_showProductUI.BackColor = background2;
            //us_productUI.tk = accountBL; // Truyền dữ liệu tài khoản
            us_productUI.isRole = tk.IsRole; // Truyền vai trò
            us_productUI.Visible = true;
            us_productUI.us_productUI_Load(sender, e);
            us_productUI.BringToFront();
        }

        private void btn_showEmployeeUI_Click(object sender, EventArgs e)
        {
            pn_notify.Text = "Đây là trang nhân viên";
            makeDefaulColor();
            hideUIItem();
            this.btn_showEmployeeUI.BackColor = background2;
            //us_employeeUI.tk = tk; // Truyền dữ liệu tài khoản
            //us_employeeUI.isRole = tk.IsRole; // Truyền vai trò
            us_employeeUI.Visible = true;
            us_employeeUI.BringToFront();
        }

        private void btn_showCustomerUI_Click(object sender, EventArgs e)
        {
            pn_notify.Text = "Đây là trang khách hàng";
            makeDefaulColor();
            hideUIItem();
            this.btn_showCustomerUI.BackColor = background2;
            //us_customerUI.tk = tk; // Truyền dữ liệu tài khoản
            us_customerUI.isRole = tk.IsRole; // Truyền vai trò
            us_customerUI.Visible = true;
            us_customerUI.us_customerUI_Load(sender, e);
            us_customerUI.BringToFront();
        }

        private void btn_showAccountUI_Click(object sender, EventArgs e)
        {
            pn_notify.Text = "Đây là trang tài khoản";
            makeDefaulColor();
            hideUIItem();
            this.btn_showAccountUI.BackColor = background2;
            //us_accountUI.tk = tk; // Truyền dữ liệu tài khoản
            //us_accountUI.isRole = tk.IsRole; // Truyền vai trò
            us_accountUI.Visible = true;
            us_accountUI.BringToFront();
        }

        private void btn_showSupplyUI_Click(object sender, EventArgs e)
        {
            pn_notify.Text = "Đây là trang nhà cung cấp";
            makeDefaulColor();
            hideUIItem();
            this.btn_showSupplyUI.BackColor = background2;
            //us_supplyUI.tk = tk; // Truyền dữ liệu tài khoản
            //us_supplyUI.isRole = tk.IsRole; // Truyền vai trò
            us_supplyUI.Visible = true;
            us_supplyUI.BringToFront();
        }

        private void btn_showStatistic_Click(object sender, EventArgs e)
        {
            pn_notify.Text = "Đây là trang thống kê";
            makeDefaulColor();
            hideUIItem();
            this.btn_showStatistic.BackColor = background2;
            //us_staticUI.tk = tk; // Truyền dữ liệu tài khoản
            //us_staticUI.IsRole = tk.IsRole; // Truyền vai trò
            us_staticUI.Visible = true;
            us_staticUI.BringToFront();
        }

        private void btn_logout_Click(object sender, EventArgs e)
        {
            frm_login loginForm = new frm_login();
            loginForm.Show();
            this.Close();
        }
    }
}