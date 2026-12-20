using System;
using System.Collections.Generic;
using System.Windows.Forms;
using QLTV.Business.Services;
using QLTV.DataAccess.Entities;

namespace QLTV.WinForms.Forms
{
    /// <summary>Quan ly loai sach / nganh dao tao: them, sua, xoa.</summary>
    [System.ComponentModel.DesignerCategory("")]
    public class CategoryControl : UserControl
    {
        private readonly ICategoryService service;
        private readonly ErrorProvider ep = new ErrorProvider { BlinkStyle = ErrorBlinkStyle.NeverBlink };
        private readonly TextBox txtId = new TextBox();
        private readonly TextBox txtDescription = new TextBox();
        private readonly DataGridView grid = Ui.Grid();
        private readonly Dictionary<string, Control> fields;

        // Service duoc DI truyen vao qua constructor
        public CategoryControl(ICategoryService service)
        {
            this.service = service;
            Dock = DockStyle.Fill;
            BackColor = Ui.Page;
            fields = new Dictionary<string, Control> { { "CategoryId", txtId }, { "Description", txtDescription } };

            TableLayoutPanel t = Ui.FieldTable(1);
            Ui.AddField(t, "Mã loại *", txtId, 0, 0);
            Ui.AddField(t, "Mô tả *", txtDescription, 1, 0);

            FlowLayoutPanel bar = Ui.ButtonBar();
            bar.Controls.Add(Ui.Button("↻ Làm mới", Ui.Gray, delegate { ClearForm(); }));
            bar.Controls.Add(Ui.Button("Xóa", Ui.Red, BtnDelete_Click));
            bar.Controls.Add(Ui.Button("✎ Sửa", Ui.Blue, BtnEdit_Click));
            bar.Controls.Add(Ui.Button("Thêm", Ui.Green, BtnAdd_Click));

            Ui.Column(grid, "CategoryId", "Mã loại", 30);
            Ui.Column(grid, "Description", "Mô tả", 120);
            grid.SelectionChanged += Grid_SelectionChanged;

            Controls.Add(grid);
            Controls.Add(new Panel { Dock = DockStyle.Top, Height = 8 });
            Controls.Add(bar);
            Controls.Add(t);
            Controls.Add(Ui.SectionTitle("Quản lý loại sách / ngành đào tạo"));

            Load += delegate { Reload(); ClearForm(); };
        }

        private void Reload()
        {
            List<Category> list = null;
            if (!Ui.Run(() => list = service.GetAll())) list = new List<Category>();
            grid.SelectionChanged -= Grid_SelectionChanged;
            grid.DataSource = list;
            grid.ClearSelection();
            grid.SelectionChanged += Grid_SelectionChanged;
        }

        private void ClearForm()
        {
            txtId.Text = "";
            txtId.ReadOnly = false;
            txtDescription.Text = "";
            ep.Clear();
            grid.ClearSelection();
        }

        private Category ReadForm()
        {
            return new Category { CategoryId = txtId.Text, Description = txtDescription.Text };
        }

        private void Grid_SelectionChanged(object sender, EventArgs e)
        {
            var c = grid.CurrentRow != null && grid.CurrentRow.Selected ? grid.CurrentRow.DataBoundItem as Category : null;
            if (c == null) return;
            txtId.Text = c.CategoryId;
            txtId.ReadOnly = true;
            txtDescription.Text = c.Description;
            ep.Clear();
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (Ui.Run(() => service.Add(ReadForm()), ep, fields)) { Reload(); ClearForm(); Ui.Info("Đã thêm loại sách."); }
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (Ui.Run(() => service.Update(ReadForm()), ep, fields)) { Reload(); Ui.Info("Đã cập nhật loại sách."); }
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            string id = txtId.Text.Trim();
            if (id.Length == 0) { ep.SetError(txtId, "Chọn loại sách cần xóa."); return; }
            if (!Ui.Confirm("Xóa loại sách " + id + "?")) return;
            if (Ui.Run(() => service.Delete(id.ToUpper()), ep, fields)) { Reload(); ClearForm(); }
        }
    }
}
