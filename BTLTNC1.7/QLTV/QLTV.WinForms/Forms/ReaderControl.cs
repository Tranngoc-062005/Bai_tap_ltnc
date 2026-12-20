using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QLTV.Business.Services;
using QLTV.DataAccess.Entities;

namespace QLTV.WinForms.Forms
{
    /// <summary>Quan ly doc gia: dang ky, sua, xoa (chi khi doc gia chua tung muon sach).</summary>
    [System.ComponentModel.DesignerCategory("")]
    public class ReaderControl : UserControl
    {
        private readonly IReaderService service;
        private readonly ErrorProvider ep = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };
        private readonly TextBox txtId = new TextBox();
        private readonly TextBox txtName = new TextBox();
        private readonly ComboBox cboType = new ComboBox { DropDownStyle = ComboBoxStyle.DropDownList };
        private readonly TextBox txtCourse = new TextBox();
        private readonly TextBox txtKeyword = new TextBox { Width = 280 };
        private readonly DataGridView grid = Ui.Grid();
        private readonly Dictionary<string, Control> fields;

        public ReaderControl(IReaderService service)
        {
            this.service = service;
            Dock = DockStyle.Fill;
            BackColor = Ui.Page;
            fields = new Dictionary<string, Control> { { "ReaderId", txtId }, { "Name", txtName }, { "Course", txtCourse } };
            cboType.Items.Add("Sinh viên");
            cboType.Items.Add("Cán bộ, giảng viên");

            TableLayoutPanel t = Ui.FieldTable(2);
            Ui.AddField(t, "Mã độc giả *", txtId, 0, 0);
            Ui.AddField(t, "Tên độc giả *", txtName, 1, 0);
            Ui.AddField(t, "Loại độc giả", cboType, 0, 1);
            Ui.AddField(t, "Khóa học", txtCourse, 1, 1);

            FlowLayoutPanel bar = Ui.ButtonBar();
            bar.Controls.Add(Ui.Button("↻ Làm mới", Ui.Gray, delegate { ClearForm(); }));
            bar.Controls.Add(Ui.Button("Xóa", Ui.Red, BtnDelete_Click));
            bar.Controls.Add(Ui.Button("✎ Sửa", Ui.Blue, BtnEdit_Click));
            bar.Controls.Add(Ui.Button("Đăng ký", Ui.Green, BtnAdd_Click));

            var search = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 44, Padding = new Padding(8, 6, 0, 0), BackColor = Ui.Page };
            search.Controls.Add(new Label { Text = "Từ khóa", AutoSize = true, Font = Ui.Bold, Margin = new Padding(3, 9, 3, 0) });
            search.Controls.Add(txtKeyword);
            txtKeyword.Margin = new Padding(3, 5, 3, 0);
            txtKeyword.TextChanged += delegate { Reload(); };

            Ui.Column(grid, "ReaderId", "Mã độc giả", 40);
            Ui.Column(grid, "Name", "Tên độc giả", 120);
            Ui.Column(grid, "ReaderType", "Loại", 60);
            Ui.Column(grid, "Course", "Khóa học", 40);
            grid.CellFormatting += (s, e) =>
            {
                if (grid.Columns[e.ColumnIndex].Name == "colReaderType" && e.Value is ReaderType)
                {
                    e.Value = (ReaderType)e.Value == ReaderType.Student ? "Sinh viên" : "Cán bộ, giảng viên";
                    e.FormattingApplied = true;
                }
            };
            grid.SelectionChanged += Grid_SelectionChanged;

            Controls.Add(grid);
            Controls.Add(search);
            Controls.Add(bar);
            Controls.Add(t);
            Controls.Add(Ui.SectionTitle("Quản lý độc giả"));

            Load += delegate { Reload(); ClearForm(); };
        }

        private void Reload()
        {
            List<Reader> list = null;
            if (!Ui.Run(() => list = service.Search(txtKeyword.Text))) list = new List<Reader>();
            grid.SelectionChanged -= Grid_SelectionChanged;
            grid.DataSource = list;
            grid.ClearSelection();
            grid.SelectionChanged += Grid_SelectionChanged;
        }

        private void ClearForm()
        {
            txtId.Text = ""; txtId.ReadOnly = false;
            txtName.Text = ""; txtCourse.Text = "";
            cboType.SelectedIndex = 0;
            ep.Clear();
            grid.ClearSelection();
        }

        private Reader ReadForm()
        {
            return new Reader
            {
                ReaderId = txtId.Text, Name = txtName.Text, Course = txtCourse.Text,
                ReaderType = cboType.SelectedIndex == 1 ? ReaderType.Lecturer : ReaderType.Student
            };
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            var r = grid.CurrentRow != null && grid.CurrentRow.Selected ? grid.CurrentRow.DataBoundItem as Reader : null;
            if (r == null) return;
            txtId.Text = r.ReaderId; txtId.ReadOnly = true;
            txtName.Text = r.Name; txtCourse.Text = r.Course;
            cboType.SelectedIndex = r.ReaderType == ReaderType.Lecturer ? 1 : 0;
            ep.Clear();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (Ui.Run(() => service.Add(ReadForm()), ep, fields)) { Reload(); ClearForm(); Ui.Info("Đã đăng ký độc giả."); }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (Ui.Run(() => service.Update(ReadForm()), ep, fields)) { Reload(); Ui.Info("Đã cập nhật độc giả."); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim().ToUpper();
            if (id.Length == 0) { ep.SetError(txtId, "Chọn độc giả cần xóa."); return; }
            if (!Ui.Confirm("Xóa độc giả " + id + "?")) return;
            if (Ui.Run(() => service.Delete(id), ep, fields)) { Reload(); ClearForm(); }
        }
    }
}
