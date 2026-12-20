using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QLTV.Business.Services;

namespace QLTV.WinForms.Forms
{
    /// <summary>Doi mat khau cho thu thu dang dang nhap.</summary>
    [System.ComponentModel.DesignerCategory("")]
    public class FormChangePassword : Form
    {
        private readonly IAuthService auth;
        private readonly ErrorProvider ep = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };
        private readonly TextBox txtOld = new TextBox { UseSystemPasswordChar = true };
        private readonly TextBox txtNew = new TextBox { UseSystemPasswordChar = true };
        private readonly TextBox txtConfirm = new TextBox { UseSystemPasswordChar = true };

        public FormChangePassword(IAuthService auth)
        {
            this.auth = auth;
            Text = "Đổi mật khẩu";
            ClientSize = new Size(420, 230);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false; MinimizeBox = false;
            StartPosition = FormStartPosition.CenterParent;
            BackColor = Color.White;
            Font = Ui.Normal;

            AddRow("Mật khẩu cũ", txtOld, 25);
            AddRow("Mật khẩu mới", txtNew, 70);
            AddRow("Nhập lại", txtConfirm, 115);

            Button ok = Ui.Button("Lưu", Ui.Green, BtnOk_Click, 100);
            ok.Location = new Point(165, 170);
            Button cancel = Ui.Button("Hủy", Ui.Gray, delegate { DialogResult = DialogResult.Cancel; }, 100);
            cancel.Location = new Point(285, 170);
            Controls.Add(ok);
            Controls.Add(cancel);
            AcceptButton = ok;
            CancelButton = cancel;
        }

        private void AddRow(string label, TextBox box, int y)
        {
            Controls.Add(new Label { Text = label, Location = new Point(20, y + 3), Size = new Size(120, 24), Font = Ui.Bold, ForeColor = Ui.Text, TextAlign = ContentAlignment.MiddleRight });
            box.Location = new Point(150, y);
            box.Size = new Size(235, 28);
            Controls.Add(box);
        }

        private void BtnOk_Click(object sender, EventArgs e)
        {
            ep.Clear();
            if (txtNew.Text != txtConfirm.Text)
            {
                ep.SetError(txtConfirm, "Mật khẩu nhập lại không khớp.");
                return;
            }
            var fields = new Dictionary<string, Control> { { "OldPassword", txtOld }, { "NewPassword", txtNew } };
            if (Ui.Run(() => auth.ChangePassword(txtOld.Text, txtNew.Text), ep, fields))
            {
                Ui.Info("Đã đổi mật khẩu.");
                DialogResult = DialogResult.OK;
            }
        }
    }
}
