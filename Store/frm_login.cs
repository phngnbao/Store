using System;
using System.Data;
using System.Windows.Forms;
using DTO;
using BLL;
using System.Security.Principal;

namespace Store.Login
{
    public partial class frm_login : Form
    {
        public frm_main mainForm = null;
        AccountBL accountBLL = new AccountBL(); // đối tượng xử lý nghiệp vụ
       // AccountDTO accountInfo = null; // lưu dữ liệu tài khoản đã đăng nhập

        public frm_login()
        {
            InitializeComponent();
        }

        //private void btn_login_Click(object sender, EventArgs e)
        //{
        //    string username = txt_username.Text.Trim();
        //    string password = txt_password.Text.Trim();

        //    bool check = accountBLL.TestLogin(username, password);
        //    if (check)
        //    {
        //        accountInfo = accountBLL.GetAccount(username, password);
        //        if (accountInfo != null)
        //        {

        //            mainForm = new frm_main();

        //            // Gán thông tin tài khoản và vai trò vào frm_main
        //             mainForm.tk = accountInfo;  // Gán đối tượng AccountDTO vào tk
        //             mainForm.isRole = accountInfo.IsRole;  // Gán vai trò cho frm_main

        //            mainForm.Show();

        //            MessageBox.Show("Đăng nhập thành công");
        //            this.Reset();
        //        }
        //        else
        //        {
        //            MessageBox.Show("Không lấy được thông tin tài khoản.");
        //        }
        //    }
        //    else
        //    {
        //        MessageBox.Show("Đăng nhập thất bại");
        //    }
        //}

        private void btn_login_Click(object sender, EventArgs e)
        {
            string username = txt_username.Text.Trim();
            string password = txt_password.Text.Trim();

            try
            {
                AccountDTO account = accountBLL.Login(username, password);
                frm_main mainForm = new frm_main(account);
                mainForm.Show();
                this.Hide();
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi không mong muốn: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }


        private void frm_login_Load(object sender, EventArgs e)
        {

        }

        private void Reset()
        {
            txt_username.ResetText();
            txt_password.ResetText();
        }
    }
}
