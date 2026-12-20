using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;
using QLTV.Business.Services;
using QLTV.DataAccess.Entities;

namespace QLTV.WinForms.Forms
{
    /// <summary>Quan ly dau sach va xem / cap nhat tinh trang cac ban sao.</summary>
    [System.ComponentModel.DesignerCategory("")]
    public class BookControl : UserControl
    {
        private readonly IBookService bookService;
        private readonly ICategoryService categoryService;
        private readonly ErrorProvider ep = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };

        private readonly TextBox txtId = new TextBox();
        private readonly TextBox txtTitle = new TextBox();
        private readonly TextBox txtAuthor = new TextBox();
        private readonly TextBox txtPublisher = new TextBox();
        private readonly ComboBox cboCategory = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox txtQuantity = new TextBox { ReadOnly = true };
        private readonly TextBox txtKeyword = new TextBox { Width = 260 };
        private readonly ComboBox cboFilter = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList, Width = 220 };
        private readonly DataGridView grid = Ui.Grid();
        private readonly DataGridView gridCopies = Ui.Grid();
        private readonly Dictionary<string, Control> fields;

        public BookControl(IBookService bookService, ICategoryService categoryService)
        {
            this.bookService = bookService;
            this.categoryService = categoryService;
            Dock = DockStyle.Fill;
            BackColor = Ui.Page;
            fields = new Dictionary<string, Control>
            {
                { "BookId", txtId }, { "Title", txtTitle }, { "Author", txtAuthor }, { "CategoryId", cboCategory }
            };

            TableLayoutPanel t = Ui.FieldTable(3);
            Ui.AddField(t, "Mã đầu sách *", txtId, 0, 0);
            Ui.AddField(t, "Tiêu đề *", txtTitle, 1, 0);
            Ui.AddField(t, "Tác giả *", txtAuthor, 0, 1);
            Ui.AddField(t, "Nhà xuất bản", txtPublisher, 1, 1);
            Ui.AddField(t, "Loại sách *", cboCategory, 0, 2);
            Ui.AddField(t, "Số lượng", txtQuantity, 1, 2);

            FlowLayoutPanel bar = Ui.ButtonBar();
            bar.Controls.Add(Ui.Button("↻ Làm mới", Ui.Gray, delegate { ClearForm(); }));
            bar.Controls.Add(Ui.Button("Xóa", Ui.Red, BtnDelete_Click));
            bar.Controls.Add(Ui.Button("✎ Sửa", Ui.Blue, BtnEdit_Click));
            bar.Controls.Add(Ui.Button("Thêm", Ui.Green, BtnAdd_Click));

            // Thanh tim kiem
            var search = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 6, 0, 0), BackColor = Ui.Page };
            search.Controls.Add(new Label { Text = "Từ khóa", AutoSize = true, Font = Ui.Bold, Margin = new Padding(3, 9, 3, 0) });
            search.Controls.Add(txtKeyword);
            search.Controls.Add(new Label { Text = "Loại", AutoSize = true, Font = Ui.Bold, Margin = new Padding(16, 9, 3, 0) });
            search.Controls.Add(cboFilter);
            search.Controls.Add(Ui.Button("Tìm kiếm", Ui.Blue, delegate { Reload(); }, 100));
            txtKeyword.Margin = new Padding(3, 5, 3, 0);
            cboFilter.Margin = new Padding(3, 5, 3, 0);
            cboFilter.SelectedIndexChanged += delegate { Reload(); };

            Ui.Column(grid, "BookId", "Mã", 50);
            Ui.Column(grid, "Title", "Tiêu đề", 150);
            Ui.Column(grid, "Author", "Tác giả", 90);
            Ui.Column(grid, "Publisher", "Nhà xuất bản", 90);
            Ui.Column(grid, "CategoryId", "Loại", 50);
            Ui.Column(grid, "Quantity", "Số lượng", 50);
            grid.SelectionChanged += Grid_SelectionChanged;

            // Danh sach ban sao cua dau sach dang chon
            Ui.Column(gridCopies, "CopyId", "Mã bản sao", 60);
            Ui.Column(gridCopies, "Status", "Tình trạng", 60);
            Ui.Column(gridCopies, "ImportReceiptId", "Phiếu nhập", 40);
            gridCopies.CellFormatting += GridCopies_CellFormatting;
            var copyBar = new FlowLayoutPanel { Dock = DockStyle.Bottom, Height = 44, FlowDirection = FlowDirection.RightToLeft, BackColor = Color() };
            copyBar.Controls.Add(Ui.Button("Đánh dấu còn", Ui.Green, delegate { SetCopyStatus(CopyStatus.Available); }, 130));
            copyBar.Controls.Add(Ui.Button("Đánh dấu hỏng", Ui.Red, delegate { SetCopyStatus(CopyStatus.Damaged); }, 130));

            var split = new SplitContainer { Dock = DockStyle.Fill, SplitterDistance = 700, BackColor = Ui.Page };
            split.Panel1.Controls.Add(grid);
            split.Panel2.Controls.Add(gridCopies);
            split.Panel2.Controls.Add(copyBar);
            split.Panel2.Controls.Add(new Label { Text = "Bản sao của đầu sách", Dock = DockStyle.Top, Height = 28, Font = Ui.Bold, ForeColor = Ui.Navy, Padding = new Padding(6, 6, 0, 0) });

            Controls.Add(split);
            Controls.Add(search);
            Controls.Add(bar);
            Controls.Add(t);
            Controls.Add(Ui.SectionTitle("Quản lý đầu sách"));

            Load += delegate { LoadCategories(); ClearForm(); Reload(); split.SplitterDistance = Math.Max(300, Width * 65 / 100); };
            VisibleChanged += delegate { if (Visible) LoadCategories(); };
        }

        private static System.Drawing.Color Color() { return System.Drawing.Color.White; }

        private void LoadCategories()
        {
            List<Category> cats = null;
            if (!Ui.Run(() => cats = categoryService.GetAll())) cats = new List<Category>();

            object selected = cboFilter.SelectedItem;
            cboCategory.Items.Clear();
            cboFilter.Items.Clear();
            cboFilter.Items.Add(new ComboItem(null, "Tất cả loại"));
            foreach (Category c in cats)
            {
                cboCategory.Items.Add(new ComboItem(c.CategoryId, c.CategoryId + " - " + c.Description));
                cboFilter.Items.Add(new ComboItem(c.CategoryId, c.CategoryId + " - " + c.Description));
            }
            cboFilter.SelectedIndex = 0;
        }

        private void Reload()
        {
            var filter = cboFilter.SelectedItem as ComboItem;
            List<Book> list = null;
            if (!Ui.Run(() => list = bookService.Search(txtKeyword.Text, filter == null ? null : filter.Value))) list = new List<Book>();
            grid.SelectionChanged -= Grid_SelectionChanged;
            grid.DataSource = list;
            grid.ClearSelection();
            grid.SelectionChanged += Grid_SelectionChanged;
            gridCopies.DataSource = null;
        }

        private void ClearForm()
        {
            txtId.Text = ""; txtId.ReadOnly = false;
            txtTitle.Text = ""; txtAuthor.Text = ""; txtPublisher.Text = ""; txtQuantity.Text = "0";
            cboCategory.SelectedIndex = -1;
            ep.Clear();
            grid.ClearSelection();
            gridCopies.DataSource = null;
        }

        private Book ReadForm()
        {
            var cat = cboCategory.SelectedItem as ComboItem;
            return new Book
            {
                BookId = txtId.Text, Title = txtTitle.Text, Author = txtAuthor.Text, Publisher = txtPublisher.Text,
                CategoryId = cat == null ? null : cat.Value
            };
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            var b = grid.CurrentRow != null && grid.CurrentRow.Selected ? grid.CurrentRow.DataBoundItem as Book : null;
            if (b == null) return;
            txtId.Text = b.BookId; txtId.ReadOnly = true;
            txtTitle.Text = b.Title; txtAuthor.Text = b.Author; txtPublisher.Text = b.Publisher;
            txtQuantity.Text = b.Quantity.ToString();
            cboCategory.SelectedItem = cboCategory.Items.Cast<ComboItem>().FirstOrDefault(i => i.Value == b.CategoryId);
            ep.Clear();
            LoadCopies(b.BookId);
        }

        private void LoadCopies(string bookId)
        {
            List<BookCopy> copies = null;
            if (Ui.Run(() => copies = bookService.GetCopies(bookId))) gridCopies.DataSource = copies;
        }

        private void GridCopies_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (gridCopies.Columns[e.ColumnIndex].Name == "colStatus" && e.Value is CopyStatus)
            {
                CopyStatus s = (CopyStatus)e.Value;
                e.Value = s == CopyStatus.Available ? "Còn trong thư viện" : s == CopyStatus.Borrowed ? "Đã cho mượn" : "Hỏng";
                e.FormattingApplied = true;
            }
        }

        private void SetCopyStatus(CopyStatus status)
        {
            var copy = gridCopies.CurrentRow == null ? null : gridCopies.CurrentRow.DataBoundItem as BookCopy;
            if (copy == null) { Ui.Info("Chọn một bản sao trong danh sách bên phải."); return; }
            string bookId = copy.BookId;
            if (Ui.Run(() => bookService.SetCopyStatus(copy.CopyId, status))) LoadCopies(bookId);
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            Book b = ReadForm();
            if (Ui.Run(() => bookService.Add(b), ep, fields)) { Reload(); ClearForm(); Ui.Info("Đã thêm đầu sách. Hãy lập phiếu nhập để nhập sách về."); }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (Ui.Run(() => bookService.Update(ReadForm()), ep, fields)) { Reload(); Ui.Info("Đã cập nhật đầu sách."); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim().ToUpper();
            if (id.Length == 0) { ep.SetError(txtId, "Chọn đầu sách cần xóa."); return; }
            if (!Ui.Confirm("Xóa đầu sách " + id + "?")) return;
            if (Ui.Run(() => bookService.Delete(id), ep, fields)) { Reload(); ClearForm(); }
        }
    }
}
