using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QLTV.Business.Services;

namespace QLTV.WinForms.Forms
{
    /// <summary>Thu thu phai dang nhap moi su dung duoc he thong.</summary>
    [System.ComponentModel.DesignerCategory("")]
    public class FormLogin : Form
    {
        private readonly IAuthService auth;
        private readonly ErrorProvider ep = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };
        private readonly TextBox txtId = new TextBox();
        private readonly TextBox txtPassword = new TextBox { UseSystemPasswordChar = true };

        public FormLogin(IAuthService auth)
        {
            this.auth = auth;
            Text = "Đăng nhập - Thư viện ĐH Việt Nhật";
            ClientSize = new Size(420, 300);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Color.White;
            Font = Ui.Normal;

            var header = new Panel { Dock = DockStyle.Top, Height = 70, BackColor = Ui.Navy };
            header.Controls.Add(new Label
            {
                Text = "THƯ VIỆN ĐẠI HỌC VIỆT NHẬT", ForeColor = Color.White, Font = Ui.Title,
                Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleCenter
            });
            Controls.Add(header);

            AddRow("Mã thủ thư", txtId, 100);
            AddRow("Mật khẩu", txtPassword, 145);

            Button btnLogin = Ui.Button("Đăng nhập", Ui.Green, BtnLogin_Click, 130);
            btnLogin.Location = new Point(145, 200);
            Button btnExit = Ui.Button("Thoát", Ui.Gray, delegate { DialogResult = DialogResult.Cancel; }, 100);
            btnExit.Location = new Point(285, 200);
            Controls.Add(btnLogin);
            Controls.Add(btnExit);
            Controls.Add(new Label
            {
                Text = "Tài khoản mặc định: admin / 123456", Location = new Point(20, 255), AutoSize = true,
                ForeColor = Ui.Gray, Font = new Font("Segoe UI", 8.5f)
            });

            AcceptButton = btnLogin;
            CancelButton = btnExit;
        }

        private void AddRow(string label, TextBox box, int y)
        {
            Controls.Add(new Label { Text = label, Location = new Point(20, y + 3), Size = new Size(115, 24), Font = Ui.Bold, ForeColor = Ui.Text, TextAlign = ContentAlignment.MiddleRight });
            box.Location = new Point(145, y);
            box.Size = new Size(240, 28);
            Controls.Add(box);
        }

        private void BtnLogin_Click(object sender, EventArgs e)
        {
            var fields = new Dictionary<string, Control> { { "LibrarianId", txtId }, { "Password", txtPassword } };
            if (Ui.Run(() => auth.Login(txtId.Text, txtPassword.Text), ep, fields))
                DialogResult = DialogResult.OK;
        }
    }
}
