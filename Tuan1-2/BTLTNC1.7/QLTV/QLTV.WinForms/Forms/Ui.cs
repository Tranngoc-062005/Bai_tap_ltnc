using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using QLTV.Business;
using QLTV.DataAccess.Repositories;

namespace QLTV.WinForms.Forms
{
    /// <summary>Mau sac, font va ham tao dieu khien dung chung cho moi man hinh.</summary>
    public static class Ui
    {
        public static readonly Color Navy = Color.FromArgb(28, 58, 94);
        public static readonly Color Orange = Color.FromArgb(240, 128, 48);
        public static readonly Color Page = Color.FromArgb(240, 243, 247);
        public static readonly Color Text = Color.FromArgb(52, 64, 84);
        public static readonly Color Green = Color.FromArgb(46, 139, 87);
        public static readonly Color Blue = Color.FromArgb(45, 108, 176);
        public static readonly Color Red = Color.FromArgb(214, 69, 80);
        public static readonly Color Gray = Color.FromArgb(110, 122, 138);

        public static readonly Font Normal = new Font("Segoe UI", 9.75f);
        public static readonly Font Bold = new Font("Segoe UI", 9.75f, FontStyle.Bold);
        public static readonly Font Title = new Font("Segoe UI", 12f, FontStyle.Bold);

        public static Button Button(string text, Color back, EventHandler onClick, int width = 110)
        {
            var b = new Button
            {
                Text = text, BackColor = back, ForeColor = back == Color.White ? Navy : Color.White,
                FlatStyle = FlatStyle.Flat, Font = Bold, Size = new Size(width, 34), Margin = new Padding(6, 4, 0, 4),
                Cursor = Cursors.Hand
            };
            b.FlatAppearance.BorderSize = back == Color.White ? 1 : 0;
            b.Click += onClick;
            return b;
        }

        public static Label Label(string text)
        {
            return new Label
            {
                Text = text, AutoSize = false, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleRight,
                Font = Bold, ForeColor = Text, Margin = new Padding(3, 6, 6, 6)
            };
        }

        public static DataGridView Grid()
        {
            var g = new DataGridView
            {
                Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, AllowUserToDeleteRows = false,
                AllowUserToResizeRows = false, MultiSelect = false, SelectionMode = DataGridViewSelectionMode.FullRowSelect,
                RowHeadersVisible = false, BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, EnableHeadersVisualStyles = false,
                ColumnHeadersHeight = 34, ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, GridColor = Color.FromArgb(232, 236, 241),
                AutoGenerateColumns = false
            };
            g.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 236, 246);
            g.ColumnHeadersDefaultCellStyle.ForeColor = Navy;
            g.ColumnHeadersDefaultCellStyle.Font = Bold;
            g.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 236, 248);
            g.DefaultCellStyle.SelectionForeColor = Text;
            g.DefaultCellStyle.ForeColor = Text;
            g.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            g.RowTemplate.Height = 30;
            return g;
        }

        public static void Column(DataGridView g, string property, string header, int weight = 100, string format = null)
        {
            var c = new DataGridViewTextBoxColumn
            {
                DataPropertyName = property, HeaderText = header, Name = "col" + property, FillWeight = weight,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            if (format != null) c.DefaultCellStyle.Format = format;
            g.Columns.Add(c);
        }

        /// <summary>Bang nhap lieu 4 cot: nhan | o nhap | nhan | o nhap.</summary>
        public static TableLayoutPanel FieldTable(int rows)
        {
            var t = new TableLayoutPanel
            {
                Dock = DockStyle.Top, ColumnCount = 4, RowCount = rows, Height = rows * 38 + 12,
                Padding = new Padding(8, 6, 8, 0), BackColor = Color.White
            };
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120));
            t.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
            for (int i = 0; i < rows; i++) t.RowStyles.Add(new RowStyle(SizeType.Absolute, 38));
            return t;
        }

        public static void AddField(TableLayoutPanel t, string label, Control input, int col, int row)
        {
            input.Dock = DockStyle.Fill;
            input.Margin = new Padding(3, 5, 24, 5); // chua cho icon ErrorProvider
            t.Controls.Add(Label(label), col * 2, row);
            t.Controls.Add(input, col * 2 + 1, row);
        }

        public static FlowLayoutPanel ButtonBar()
        {
            return new FlowLayoutPanel
            {
                Dock = DockStyle.Top, Height = 46, FlowDirection = FlowDirection.RightToLeft,
                Padding = new Padding(0, 2, 12, 0), BackColor = Color.White
            };
        }

        public static Label SectionTitle(string text)
        {
            return new Label
            {
                Text = text, Dock = DockStyle.Top, Height = 34, Font = Title, ForeColor = Navy,
                Padding = new Padding(10, 8, 0, 0), BackColor = Color.White
            };
        }

        /// <summary>
        /// Chay thao tac goi xuong tang Business va xu ly ngoai le:
        /// loi nghiep vu -> ErrorProvider tai o tuong ung (hoac hop thoai); loi CSDL -> hop thoai loi.
        /// </summary>
        public static bool Run(Action action, ErrorProvider ep = null, Dictionary<string, Control> fields = null)
        {
            if (ep != null) ep.Clear();
            try
            {
                action();
                return true;
            }
            catch (BusinessException ex)
            {
                Control c;
                if (ep != null && fields != null && ex.Field != null && fields.TryGetValue(ex.Field, out c))
                {
                    ep.SetError(c, ex.Message);
                    c.Focus();
                }
                else
                {
                    MessageBox.Show(ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (DataAccessException ex)
            {
                MessageBox.Show(ex.Message, "Lỗi cơ sở dữ liệu", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            return false;
        }

        public static bool Confirm(string message)
        {
            return MessageBox.Show(message, "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        public static void Info(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    /// <summary>Muc chon trong ComboBox: hien Text, luu Value.</summary>
    public class ComboItem
    {
        public string Value { get; set; }
        public string Text { get; set; }
        public ComboItem(string value, string text) { Value = value; Text = text; }
        public override string ToString() { return Text; }
    }
}
