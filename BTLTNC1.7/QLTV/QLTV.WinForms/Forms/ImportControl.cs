using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using QLTV.Business.Services;
using QLTV.DataAccess.Entities;

namespace QLTV.WinForms.Forms
{
    /// <summary>Quan ly phieu nhap sach: nhap moi / nhap bo sung, sua, xoa.</summary>
    [System.ComponentModel.DesignerCategory("")]
    public class ImportControl : UserControl
    {
        /// <summary>Dong hien thi phieu nhap kem tieu de sach.</summary>
        private class ReceiptRow
        {
            public int ReceiptId { get; set; }
            public string BookId { get; set; }
            public string Title { get; set; }
            public int Quantity { get; set; }
            public DateTime ImportDate { get; set; }
            public string Supplier { get; set; }
            public string LibrarianId { get; set; }
        }

        private readonly IImportService importService;
        private readonly IBookService bookService;
        private readonly ErrorProvider ep = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };

        private readonly TextBox txtReceiptId = new TextBox { ReadOnly = true };
        private readonly ComboBox cboBook = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly NumericUpDown numQuantity = new NumericUpDown { Minimum = 1, Maximum = 1000, Value = 1 };
        private readonly DateTimePicker dtpDate = new DateTimePicker { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };
        private readonly TextBox txtSupplier = new TextBox();
        private readonly DataGridView grid = Ui.Grid();
        private readonly Dictionary<string, Control> fields;

        public ImportControl(IImportService importService, IBookService bookService)
        {
            this.importService = importService;
            this.bookService = bookService;
            Dock = DockStyle.Fill;
            BackColor = Ui.Page;
            fields = new Dictionary<string, Control> { { "BookId", cboBook }, { "Quantity", numQuantity }, { "ImportDate", dtpDate } };

            TableLayoutPanel t = Ui.FieldTable(3);
            Ui.AddField(t, "Số phiếu", txtReceiptId, 0, 0);
            Ui.AddField(t, "Đầu sách *", cboBook, 1, 0);
            Ui.AddField(t, "Số lượng *", numQuantity, 0, 1);
            Ui.AddField(t, "Ngày nhập *", dtpDate, 1, 1);
            Ui.AddField(t, "Nhà cung cấp", txtSupplier, 0, 2);

            FlowLayoutPanel bar = Ui.ButtonBar();
            bar.Controls.Add(Ui.Button("↻ Làm mới", Ui.Gray, delegate { ClearForm(); }));
            bar.Controls.Add(Ui.Button("Xóa", Ui.Red, BtnDelete_Click));
            bar.Controls.Add(Ui.Button("✎ Sửa", Ui.Blue, BtnEdit_Click));
            bar.Controls.Add(Ui.Button("Lập phiếu", Ui.Green, BtnAdd_Click));

            Ui.Column(grid, "ReceiptId", "Số phiếu", 40);
            Ui.Column(grid, "ImportDate", "Ngày nhập", 50, "dd/MM/yyyy");
            Ui.Column(grid, "BookId", "Mã sách", 40);
            Ui.Column(grid, "Title", "Tiêu đề", 140);
            Ui.Column(grid, "Quantity", "Số lượng", 40);
            Ui.Column(grid, "Supplier", "Nhà cung cấp", 80);
            Ui.Column(grid, "LibrarianId", "Thủ thư", 40);
            grid.SelectionChanged += Grid_SelectionChanged;

            Controls.Add(grid);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            Controls.Add(bar);
            Controls.Add(t);
            Controls.Add(Ui.SectionTitle("Quản lý phiếu nhập sách"));

            Load += delegate { LoadBooks(); Reload(); ClearForm(); };
            VisibleChanged += delegate { if (Visible) { LoadBooks(); Reload(); } };
        }

        private void LoadBooks()
        {
            List<Book> books = null;
            if (!Ui.Run(() => books = bookService.Search("", null))) books = new List<Book>();
            cboBook.Items.Clear();
            foreach (Book b in books) cboBook.Items.Add(new ComboItem(b.BookId, b.BookId + " - " + b.Title));
        }

        private void Reload()
        {
            List<ImportReceipt> receipts = null;
            List<Book> books = null;
            if (!Ui.Run(() => { receipts = importService.GetAll(); books = bookService.Search("", null); })) return;

            Dictionary<string, string> titles = books.ToDictionary(b => b.BookId, b => b.Title);
            grid.SelectionChanged -= Grid_SelectionChanged;
            grid.DataSource = receipts.Select(r => new ReceiptRow
            {
                ReceiptId = r.ReceiptId, BookId = r.BookId, Title = titles.ContainsKey(r.BookId) ? titles[r.BookId] : "",
                Quantity = r.Quantity, ImportDate = r.ImportDate, Supplier = r.Supplier, LibrarianId = r.LibrarianId
            }).ToList();
            grid.ClearSelection();
            grid.SelectionChanged += Grid_SelectionChanged;
        }

        private void ClearForm()
        {
            txtReceiptId.Text = "";
            cboBook.Enabled = true;
            cboBook.SelectedIndex = -1;
            numQuantity.Value = 1;
            dtpDate.Value = DateTime.Today;
            txtSupplier.Text = "";
            ep.Clear();
            grid.ClearSelection();
        }

        private string SelectedBookId()
        {
            var item = cboBook.SelectedItem as ComboItem;
            return item == null ? null : item.Value;
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            var r = grid.CurrentRow != null && grid.CurrentRow.Selected ? grid.CurrentRow.DataBoundItem as ReceiptRow : null;
            if (r == null) return;
            txtReceiptId.Text = r.ReceiptId.ToString();
            cboBook.SelectedItem = cboBook.Items.Cast<ComboItem>().FirstOrDefault(i => i.Value == r.BookId);
            cboBook.Enabled = false; // khong doi dau sach cua phieu da lap
            numQuantity.Value = Math.Min(numQuantity.Maximum, r.Quantity);
            dtpDate.Value = r.ImportDate;
            txtSupplier.Text = r.Supplier;
            ep.Clear();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (txtReceiptId.Text.Length > 0) { Ui.Info("Bấm \"Làm mới\" trước khi lập phiếu nhập mới."); return; }
            ImportReceipt r = null;
            if (Ui.Run(() => r = importService.Add(SelectedBookId(), (int)numQuantity.Value, dtpDate.Value, txtSupplier.Text), ep, fields))
            {
                Reload(); ClearForm();
                Ui.Info("Đã lập phiếu nhập số " + r.ReceiptId + " và tạo " + r.Quantity + " bản sao.");
            }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtReceiptId.Text, out id)) { Ui.Info("Chọn phiếu nhập cần sửa."); return; }
            if (Ui.Run(() => importService.Update(id, (int)numQuantity.Value, dtpDate.Value, txtSupplier.Text), ep, fields))
            {
                Reload(); Ui.Info("Đã cập nhật phiếu nhập.");
            }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            int id;
            if (!int.TryParse(txtReceiptId.Text, out id)) { Ui.Info("Chọn phiếu nhập cần xóa."); return; }
            if (!Ui.Confirm("Xóa phiếu nhập số " + id + " và các bản sao của phiếu?")) return;
            if (Ui.Run(() => importService.Delete(id), ep, fields)) { Reload(); ClearForm(); }
        }
    }
}
