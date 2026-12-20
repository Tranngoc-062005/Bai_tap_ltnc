using System;
using System.Drawing;
using System.Windows.Forms;
using Microsoft.Extensions.DependencyInjection;
using QLTV.Business;
using QLTV.Business.Services;

namespace QLTV.WinForms.Forms
{
    /// <summary>
    /// Form chinh: moi chuc nang la mot tab. Cac UserControl duoc DI tao san va truyen vao constructor.
    /// </summary>
    [System.ComponentModel.DesignerCategory("")]
    public class FormMain : Form
    {
        private readonly IAuthService auth;
        private readonly IServiceProvider services;

        /// <summary>True neu thu thu bam Dang xuat (Program se mo lai form dang nhap).</summary>
        public bool LoggedOut { get; private set; }

        public FormMain(UserSession session, IAuthService auth, IServiceProvider services,
                        CategoryControl categoryControl, BookControl bookControl, ImportControl importControl,
                        ReaderControl readerControl, BorrowControl borrowControl, ReportControl reportControl)
        {
            this.auth = auth;
            this.services = services;
            Text = "Quản lý thư viện - Trường Đại học Việt Nhật";
            ClientSize = new Size(1280, 800);
            MinimumSize = new Size(1100, 700);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = Ui.Page;
            Font = Ui.Normal;

            // ----- Thanh tieu de -----
            var header = new Panel { Dock = DockStyle.Top, Height = 52, BackColor = Ui.Navy };
            header.Controls.Add(new Label
            {
                Text = "QUẢN LÝ THƯ VIỆN – ĐẠI HỌC VIỆT NHẬT", ForeColor = Color.White, Font = new Font("Segoe UI", 13f, FontStyle.Bold),
                AutoSize = true, Location = new Point(18, 14)
            });
            var right = new FlowLayoutPanel
            {
                Dock = DockStyle.Right, Width = 520, FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 8, 10, 0), BackColor = Ui.Navy
            };
            right.Controls.Add(Ui.Button("Đăng xuất", Ui.Orange, BtnLogout_Click, 100));
            right.Controls.Add(Ui.Button("Đổi mật khẩu", Ui.Blue, BtnChangePassword_Click, 120));
            right.Controls.Add(new Label
            {
                Text = "Thủ thư: " + (session.CurrentLibrarian == null ? "" : session.CurrentLibrarian.Name),
                ForeColor = Color.White, AutoSize = true, Margin = new Padding(0, 12, 12, 0), Font = Ui.Bold
            });
            header.Controls.Add(right);

            // ----- Cac tab chuc nang -----
            var tabs = new TabControl { Dock = DockStyle.Fill, Font = Ui.Bold, Padding = new Point(16, 6) };
            AddTab(tabs, "Mượn / trả", borrowControl);
            AddTab(tabs, "Độc giả", readerControl);
            AddTab(tabs, "Đầu sách", bookControl);
            AddTab(tabs, "Phiếu nhập", importControl);
            AddTab(tabs, "Loại sách", categoryControl);
            AddTab(tabs, "Thống kê", reportControl);

            Controls.Add(tabs);
            Controls.Add(header);
        }

        private static void AddTab(TabControl tabs, string title, Control content)
        {
            var page = new TabPage(title) { BackColor = Ui.Page, Padding = new Padding(10) };
            content.Font = Ui.Normal;
            page.Controls.Add(content);
            tabs.TabPages.Add(page);
        }

        private void BtnChangePassword_Click(object sender, EventArgs e)
        {
            using (var f = services.GetRequiredService<FormChangePassword>())
                f.ShowDialog(this);
        }

        private void BtnLogout_Click(object sender, EventArgs e)
        {
            if (!Ui.Confirm("Đăng xuất khỏi hệ thống?")) return;
            auth.Logout();
            LoggedOut = true;
            Close();
        }
    }
}
