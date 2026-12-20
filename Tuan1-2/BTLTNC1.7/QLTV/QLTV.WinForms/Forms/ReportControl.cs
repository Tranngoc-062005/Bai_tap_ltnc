using System.Collections.Generic;
using System.Windows.Forms;
using QLTV.Business.Services;

namespace QLTV.WinForms.Forms
{
    /// <summary>Thong ke sach muon nhieu nhat va danh sach doc gia con no sach.</summary>
    [System.ComponentModel.DesignerCategory("")]
    public class ReportControl : UserControl
    {
        private readonly IReportService service;
        private readonly NumericUpDown numTop = new NumericUpDown { Minimum = 1, Maximum = 100, Value = 5, Width = 70 };
        private readonly DataGridView gridTop = Ui.Grid();
        private readonly TextBox txtReaderId = new TextBox { Width = 110 };
        private readonly TextBox txtCourse = new TextBox { Width = 110 };
        private readonly CheckBox chkOverdue = new CheckBox { Text = "Chỉ quá hạn", AutoSize = true };
        private readonly DataGridView gridOwing = Ui.Grid();

        public ReportControl(IReportService service)
        {
            this.service = service;
            Dock = DockStyle.Fill;
            BackColor = Ui.Page;

            // ----- Thong ke luot muon -----
            var barTop = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(8, 6, 0, 0), BackColor = System.Drawing.Color.White };
            barTop.Controls.Add(new Label { Text = "Số đầu sách", AutoSize = true, Font = Ui.Bold, Margin = new Padding(3, 10, 3, 0) });
            numTop.Margin = new Padding(3, 7, 3, 0);
            barTop.Controls.Add(numTop);
            barTop.Controls.Add(Ui.Button("Thống kê", Ui.Blue, delegate { LoadTop(); }, 100));
            Ui.Column(gridTop, "Rank", "Hạng", 25);
            Ui.Column(gridTop, "BookId", "Mã sách", 35);
            Ui.Column(gridTop, "Title", "Tiêu đề", 120);
            Ui.Column(gridTop, "Author", "Tác giả", 70);
            Ui.Column(gridTop, "BorrowCount", "Lượt mượn", 40);

            var panelTop = new Panel { Dock = DockStyle.Fill };
            panelTop.Controls.Add(gridTop);
            panelTop.Controls.Add(barTop);
            panelTop.Controls.Add(Ui.SectionTitle("Sách có lượt mượn cao nhất"));

            // ----- Doc gia con no sach -----
            var barOwing = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 46, Padding = new Padding(8, 6, 0, 0), BackColor = System.Drawing.Color.White };
            barOwing.Controls.Add(new Label { Text = "Mã độc giả", AutoSize = true, Font = Ui.Bold, Margin = new Padding(3, 10, 3, 0) });
            txtReaderId.Margin = new Padding(3, 7, 3, 0);
            barOwing.Controls.Add(txtReaderId);
            barOwing.Controls.Add(new Label { Text = "Khóa học", AutoSize = true, Font = Ui.Bold, Margin = new Padding(12, 10, 3, 0) });
            txtCourse.Margin = new Padding(3, 7, 3, 0);
            barOwing.Controls.Add(txtCourse);
            chkOverdue.Margin = new Padding(12, 10, 3, 0);
            barOwing.Controls.Add(chkOverdue);
            barOwing.Controls.Add(Ui.Button("Xem danh sách", Ui.Blue, delegate { LoadOwing(); }, 130));
            Ui.Column(gridOwing, "ReaderId", "Mã ĐG", 35);
            Ui.Column(gridOwing, "ReaderName", "Độc giả", 90);
            Ui.Column(gridOwing, "Course", "Khóa", 35);
            Ui.Column(gridOwing, "CopyId", "Mã bản sao", 45);
            Ui.Column(gridOwing, "Title", "Tiêu đề", 110);
            Ui.Column(gridOwing, "DueDate", "Hạn trả", 45, "dd/MM/yyyy");
            Ui.Column(gridOwing, "DaysOverdue", "Số ngày quá hạn", 50);

            var panelOwing = new Panel { Dock = DockStyle.Fill };
            panelOwing.Controls.Add(gridOwing);
            panelOwing.Controls.Add(barOwing);
            panelOwing.Controls.Add(Ui.SectionTitle("Độc giả còn nợ sách"));

            var split = new SplitContainer { Dock = DockStyle.Fill, Orientation = Orientation.Horizontal, BackColor = Ui.Page };
            split.Panel1.Controls.Add(panelTop);
            split.Panel2.Controls.Add(panelOwing);
            Controls.Add(split);

            Load += delegate { split.SplitterDistance = Height / 2; LoadTop(); LoadOwing(); };
            VisibleChanged += delegate { if (Visible) { LoadTop(); LoadOwing(); } };
        }

        private void LoadTop()
        {
            List<BookBorrowStat> list = null;
            if (Ui.Run(() => list = service.TopBorrowedBooks((int)numTop.Value))) gridTop.DataSource = list;
        }

        private void LoadOwing()
        {
            List<TicketView> list = null;
            if (Ui.Run(() => list = service.ReadersOwingBooks(txtReaderId.Text, txtCourse.Text, chkOverdue.Checked)))
                gridOwing.DataSource = list;
        }
    }
}
