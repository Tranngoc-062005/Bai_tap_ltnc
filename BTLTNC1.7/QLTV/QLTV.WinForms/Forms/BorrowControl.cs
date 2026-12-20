using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QLTV.Business.Services;
using QLTV.DataAccess.Entities;

namespace QLTV.WinForms.Forms
{
    /// <summary>Ghi nhan muon sach (toi da 3 cuon, 14 ngay) va tra sach.</summary>
    [System.ComponentModel.DesignerCategory("")]
    public class BorrowControl : UserControl
    {
        private readonly IBorrowService borrowService;
        private readonly IReaderService readerService;
        private readonly IBookService bookService;
        private readonly ErrorProvider ep = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };

        private readonly TextBox txtReaderId = new TextBox();
        private readonly Label lblReader = new Label { ForeColor = Color.FromArgb(46, 100, 160) };
        private readonly TextBox txtCopyId = new TextBox();
        private readonly Label lblCopy = new Label { ForeColor = Color.FromArgb(46, 100, 160) };
        private readonly NumericUpDown numDays = new NumericUpDown { Minimum = 1, Maximum = BorrowService.MaxBorrowDays, Value = BorrowService.MaxBorrowDays };
        private readonly CheckBox chkBorrowingOnly = new CheckBox { Text = "Chỉ hiện phiếu đang mượn", Checked = true, AutoSize = true };
        private readonly DataGridView grid = Ui.Grid();
        private readonly Dictionary<string, Control> fields;

        public BorrowControl(IBorrowService borrowService, IReaderService readerService, IBookService bookService)
        {
            this.borrowService = borrowService;
            this.readerService = readerService;
            this.bookService = bookService;
            Dock = DockStyle.Fill;
            BackColor = Ui.Page;
            fields = new Dictionary<string, Control> { { "ReaderId", txtReaderId }, { "CopyId", txtCopyId }, { "Days", numDays } };

            TableLayoutPanel t = Ui.FieldTable(3);
            Ui.AddField(t, "Mã độc giả *", txtReaderId, 0, 0);
            Ui.AddField(t, "Độc giả", lblReader, 1, 0);
            Ui.AddField(t, "Mã bản sao *", txtCopyId, 0, 1);
            Ui.AddField(t, "Sách", lblCopy, 1, 1);
            Ui.AddField(t, "Số ngày mượn", numDays, 0, 2);
            lblReader.TextAlign = ContentAlignment.MiddleLeft;
            lblCopy.TextAlign = ContentAlignment.MiddleLeft;

            FlowLayoutPanel bar = Ui.ButtonBar();
            bar.Controls.Add(Ui.Button("Trả - sách hỏng", Ui.Red, delegate { ReturnSelected(true); }, 140));
            bar.Controls.Add(Ui.Button("Trả sách", Ui.Blue, delegate { ReturnSelected(false); }));
            bar.Controls.Add(Ui.Button("Cho mượn", Ui.Green, BtnBorrow_Click));
            chkBorrowingOnly.Margin = new Padding(12, 12, 12, 0);
            bar.Controls.Add(chkBorrowingOnly);
            chkBorrowingOnly.CheckedChanged += delegate { Reload(); };

            Ui.Column(grid, "TicketId", "Số phiếu", 35);
            Ui.Column(grid, "ReaderId", "Mã ĐG", 35);
            Ui.Column(grid, "ReaderName", "Độc giả", 90);
            Ui.Column(grid, "CopyId", "Mã bản sao", 45);
            Ui.Column(grid, "Title", "Tiêu đề", 120);
            Ui.Column(grid, "BorrowDate", "Ngày mượn", 45, "dd/MM/yyyy");
            Ui.Column(grid, "DueDate", "Hạn trả", 45, "dd/MM/yyyy");
            Ui.Column(grid, "ReturnDate", "Ngày trả", 45, "dd/MM/yyyy");
            Ui.Column(grid, "StatusText", "Tình trạng", 45);
            grid.CellFormatting += (s, e) =>
            {
                if (grid.Columns[e.ColumnIndex].Name == "colStatusText" && "Quá hạn".Equals(e.Value))
                    e.CellStyle.ForeColor = Ui.Red;
            };

            txtReaderId.TextChanged += delegate { ShowReaderInfo(); Reload(); };
            txtCopyId.TextChanged += delegate { ShowCopyInfo(); };

            Controls.Add(grid);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            Controls.Add(bar);
            Controls.Add(t);
            Controls.Add(Ui.SectionTitle("Mượn / trả sách  (tối đa " + BorrowService.MaxBooksPerReader + " cuốn, " + BorrowService.MaxBorrowDays + " ngày)"));

            Load += delegate { Reload(); };
            VisibleChanged += delegate { if (Visible) Reload(); };
        }

        private void ShowReaderInfo()
        {
            ep.SetError(txtReaderId, "");
            Reader r = null;
            int count = 0;
            Ui.Run(() =>
            {
                r = readerService.Get(txtReaderId.Text);
                if (r != null) count = borrowService.CountBorrowing(r.ReaderId);
            });
            lblReader.Text = r == null ? (txtReaderId.Text.Trim().Length == 0 ? "" : "Không tìm thấy độc giả")
                : r.Name + (string.IsNullOrEmpty(r.Course) ? "" : " - " + r.Course) + "   (đang mượn " + count + "/" + BorrowService.MaxBooksPerReader + ")";
        }

        private void ShowCopyInfo()
        {
            ep.SetError(txtCopyId, "");
            BookCopy c = null;
            Book b = null;
            Ui.Run(() =>
            {
                c = bookService.GetCopy(txtCopyId.Text);
                if (c != null) b = bookService.Get(c.BookId);
            });
            if (c == null) { lblCopy.Text = txtCopyId.Text.Trim().Length == 0 ? "" : "Không tìm thấy bản sao"; return; }
            string status = c.Status == CopyStatus.Available ? "còn trong thư viện" : c.Status == CopyStatus.Borrowed ? "đang cho mượn" : "hỏng";
            lblCopy.Text = (b == null ? "" : b.Title) + "   (" + status + ")";
        }

        private void Reload()
        {
            List<TicketView> list = null;
            if (!Ui.Run(() => list = borrowService.GetTickets(txtReaderId.Text, chkBorrowingOnly.Checked))) list = new List<TicketView>();
            grid.DataSource = list;
            grid.ClearSelection();
        }

        private void BtnBorrow_Click(object sender, EventArgs e)
        {
            BorrowTicket t = null;
            if (Ui.Run(() => t = borrowService.Borrow(txtReaderId.Text, txtCopyId.Text, (int)numDays.Value), ep, fields))
            {
                Ui.Info("Đã ghi phiếu mượn số " + t.TicketId + ". Hạn trả: " + t.DueDate.ToString("dd/MM/yyyy") + ".");
                txtCopyId.Text = "";
                ShowReaderInfo();
                Reload();
            }
        }

        private void ReturnSelected(bool damaged)
        {
            var v = grid.CurrentRow != null && grid.CurrentRow.Selected ? grid.CurrentRow.DataBoundItem as TicketView : null;
            if (v == null) { Ui.Info("Chọn phiếu mượn cần trả trong danh sách."); return; }
            if (!Ui.Confirm("Trả sách " + v.CopyId + " của " + v.ReaderName + (damaged ? " (sách bị hỏng)" : "") + "?")) return;
            if (Ui.Run(() => borrowService.Return(v.TicketId, damaged)))
            {
                ShowReaderInfo();
                Reload();
            }
        }
    }
}
