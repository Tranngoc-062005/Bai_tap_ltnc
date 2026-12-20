using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using QuanLySinhVien.Models;
using QuanLySinhVien.Services;

namespace QuanLySinhVien
{
    /// <summary>
    /// Form chinh: Quan ly sinh vien theo lop (SchoolClass 1 - n Student).
    /// Giao dien duoc tao bang code (khong dung Designer).
    /// </summary>
    [System.ComponentModel.DesignerCategory("")]
    public class MainForm : Form
    {
        // ===== Mau sac =====
        private static readonly Color NavyColor = Color.FromArgb(28, 58, 94);
        private static readonly Color OrangeColor = Color.FromArgb(240, 128, 48);
        private static readonly Color PageColor = Color.FromArgb(240, 243, 247);
        private static readonly Color BorderColor = Color.FromArgb(220, 226, 234);
        private static readonly Color LabelColor = Color.FromArgb(52, 64, 84);
        private static readonly Color GreenColor = Color.FromArgb(46, 139, 87);
        private static readonly Color BlueColor = Color.FromArgb(45, 108, 176);
        private static readonly Color RedColor = Color.FromArgb(214, 69, 80);
        private static readonly Color GrayColor = Color.FromArgb(110, 122, 138);

        private readonly StudentService service = new StudentService();

        // ===== Dieu khien nhap lieu =====
        private TextBox txtId, txtName, txtEmail, txtPhone, txtKeyword;
        private ComboBox cboClass, cboStatus, cboFilterClass;
        private DateTimePicker dtpDob;
        private RadioButton radMale, radFemale;
        private NumericUpDown numScore, numMinScore;
        private DataGridView dgvStudents;
        private Label lblTotal;

        public MainForm()
        {
            Text = "Ứng dụng quản lý sinh viên";
            ClientSize = new Size(1312, 820);
            MinimumSize = new Size(1328, 859);
            StartPosition = FormStartPosition.CenterScreen;
            BackColor = PageColor;
            Font = new Font("Segoe UI", 9.75f);
            AutoScaleMode = AutoScaleMode.Dpi;

            BuildHeader();
            BuildInfoCard();
            BuildSearchCard();
            BuildListCard();
            BuildFooter();

            LoadClasses();
            ShowStudents(service.GetAll());
            ClearForm();
        }

        // =====================================================================
        //  TAO GIAO DIEN
        // =====================================================================
        private void BuildHeader()
        {
            var header = new Panel { Location = new Point(0, 0), Size = new Size(1312, 46), BackColor = NavyColor, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            var badge = new Label
            {
                Text = "S", Location = new Point(22, 11), Size = new Size(24, 24), BackColor = OrangeColor,
                ForeColor = Color.White, Font = new Font("Segoe UI", 10f, FontStyle.Bold), TextAlign = ContentAlignment.MiddleCenter
            };
            var title = new Label
            {
                Text = "Ứng dụng quản lý sinh viên", Location = new Point(56, 10), AutoSize = true,
                ForeColor = Color.White, Font = new Font("Segoe UI", 13f, FontStyle.Bold)
            };
            header.Controls.Add(badge);
            header.Controls.Add(title);
            Controls.Add(header);

            Controls.Add(new Label
            {
                Text = "QUẢN LÝ SINH VIÊN", Location = new Point(24, 60), AutoSize = true,
                ForeColor = NavyColor, Font = new Font("Segoe UI", 19f, FontStyle.Bold)
            });
            Controls.Add(new Label
            {
                Text = "Bài tập Windows Forms • Quan hệ SchoolClass 1 — n Student", AutoSize = false,
                Location = new Point(780, 74), Size = new Size(508, 20), TextAlign = ContentAlignment.MiddleRight,
                ForeColor = LabelColor, Font = new Font("Segoe UI", 9f), Anchor = AnchorStyles.Top | AnchorStyles.Right
            });
        }

        private void BuildInfoCard()
        {
            Panel card = CreateCard(new Point(25, 105), new Size(1262, 228));
            card.Controls.Add(new Panel { Location = new Point(16, 18), Size = new Size(4, 20), BackColor = OrangeColor });
            card.Controls.Add(new Label
            {
                Text = "Thông tin sinh viên", Location = new Point(26, 16), AutoSize = true,
                ForeColor = NavyColor, Font = new Font("Segoe UI", 11.5f, FontStyle.Bold)
            });

            // ----- Hang 1 -----
            AddFieldLabel(card, "Mã sinh viên *", 10, 56);
            txtId = AddTextBox(card, 133, 52);
            AddFieldLabel(card, "Họ và tên *", 365, 56);
            txtName = AddTextBox(card, 481, 52);
            AddFieldLabel(card, "Lớp học *", 715, 56);
            cboClass = AddComboBox(card, 830, 52);

            // ----- Hang 2 -----
            AddFieldLabel(card, "Ngày sinh", 10, 100);
            dtpDob = new DateTimePicker
            {
                Location = new Point(133, 96), Size = new Size(226, 30), Format = DateTimePickerFormat.Custom,
                CustomFormat = "dd/MM/yyyy", MaxDate = DateTime.Today
            };
            card.Controls.Add(dtpDob);

            AddFieldLabel(card, "Giới tính", 365, 100);
            radMale = new RadioButton { Text = "Nam", Location = new Point(489, 98), Size = new Size(70, 24), Checked = true };
            radFemale = new RadioButton { Text = "Nữ", Location = new Point(565, 98), Size = new Size(70, 24) };
            card.Controls.Add(radMale);
            card.Controls.Add(radFemale);

            AddFieldLabel(card, "Điểm *", 715, 100);
            numScore = new NumericUpDown
            {
                Location = new Point(830, 96), Size = new Size(228, 30), Minimum = 0, Maximum = 10,
                DecimalPlaces = 1, Increment = 0.1m
            };
            card.Controls.Add(numScore);

            // ----- Hang 3 -----
            AddFieldLabel(card, "Email *", 10, 144);
            txtEmail = AddTextBox(card, 133, 140);
            AddFieldLabel(card, "Điện thoại *", 365, 144);
            txtPhone = AddTextBox(card, 481, 140);
            AddFieldLabel(card, "Trạng thái", 715, 144);
            cboStatus = AddComboBox(card, 830, 140);
            cboStatus.Items.AddRange(StudentService.Statuses);

            // Duong ke ngang
            card.Controls.Add(new Panel { Location = new Point(16, 185), Size = new Size(1230, 1), BackColor = BorderColor });

            // ----- Nut chuc nang -----
            Button btnAdd = AddButton(card, "Thêm", 815, 193, 92, GreenColor, Color.White);
            Button btnEdit = AddButton(card, "✎ Sửa", 917, 193, 92, BlueColor, Color.White);
            Button btnDelete = AddButton(card, "Xóa", 1018, 193, 92, RedColor, Color.White);
            Button btnReset = AddButton(card, "↻ Làm mới", 1120, 193, 108, GrayColor, Color.White);

            btnAdd.Click += BtnAdd_Click;
            btnEdit.Click += BtnEdit_Click;
            btnDelete.Click += BtnDelete_Click;
            btnReset.Click += delegate { ClearForm(); };
        }

        private void BuildSearchCard()
        {
            Panel card = CreateCard(new Point(25, 346), new Size(1262, 60));

            card.Controls.Add(new Label { Text = "Từ khóa", Location = new Point(16, 21), AutoSize = true, ForeColor = LabelColor, Font = new Font("Segoe UI", 9.75f, FontStyle.Bold) });
            txtKeyword = AddTextBox(card, 85, 14);
            txtKeyword.Width = 308;
            SetPlaceholder(txtKeyword, "Mã, họ tên, email hoặc điện thoại");
            txtKeyword.KeyDown += (s, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; DoSearch(); } };

            card.Controls.Add(new Label { Text = "Lớp", Location = new Point(424, 21), AutoSize = true, ForeColor = LabelColor, Font = new Font("Segoe UI", 9.75f, FontStyle.Bold) });
            cboFilterClass = AddComboBox(card, 461, 14);
            cboFilterClass.Width = 222;

            card.Controls.Add(new Label { Text = "Điểm từ", Location = new Point(706, 21), AutoSize = true, ForeColor = LabelColor, Font = new Font("Segoe UI", 9.75f, FontStyle.Bold) });
            numMinScore = new NumericUpDown
            {
                Location = new Point(774, 14), Size = new Size(90, 30), Minimum = 0, Maximum = 10,
                DecimalPlaces = 1, Increment = 0.5m
            };
            card.Controls.Add(numMinScore);

            Button btnSearch = AddButton(card, "⌕ Tìm kiếm", 882, 13, 110, BlueColor, Color.White);
            Button btnShowAll = AddButton(card, "Hiển thị tất cả", 1002, 13, 136, Color.FromArgb(244, 247, 251), NavyColor);
            btnShowAll.FlatAppearance.BorderSize = 1;
            btnShowAll.FlatAppearance.BorderColor = Color.FromArgb(160, 180, 205);

            btnSearch.Click += delegate { DoSearch(); };
            btnShowAll.Click += delegate
            {
                txtKeyword.Text = "";
                cboFilterClass.SelectedIndex = 0;
                numMinScore.Value = 0;
                ShowStudents(service.GetAll());
            };
        }

        private void BuildListCard()
        {
            Panel card = CreateCard(new Point(25, 420), new Size(1262, 330));
            card.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            card.Controls.Add(new Label
            {
                Text = "Danh sách sinh viên", Location = new Point(16, 12), AutoSize = true,
                ForeColor = NavyColor, Font = new Font("Segoe UI", 11.5f, FontStyle.Bold)
            });
            lblTotal = new Label
            {
                Location = new Point(1086, 12), Size = new Size(160, 24), TextAlign = ContentAlignment.MiddleCenter,
                BackColor = Color.FromArgb(228, 244, 234), ForeColor = Color.FromArgb(30, 60, 40),
                Font = new Font("Segoe UI", 9f, FontStyle.Bold), Anchor = AnchorStyles.Top | AnchorStyles.Right
            };
            card.Controls.Add(lblTotal);

            dgvStudents = new DataGridView
            {
                Location = new Point(1, 45), Size = new Size(1260, 245),
                Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
                AutoGenerateColumns = false, ReadOnly = true, AllowUserToAddRows = false,
                AllowUserToDeleteRows = false, AllowUserToResizeRows = false, MultiSelect = false,
                SelectionMode = DataGridViewSelectionMode.FullRowSelect, RowHeadersVisible = false,
                BackgroundColor = Color.White, BorderStyle = BorderStyle.None,
                CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal, GridColor = Color.FromArgb(232, 236, 241),
                EnableHeadersVisualStyles = false, ColumnHeadersHeight = 38,
                ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing
            };
            dgvStudents.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgvStudents.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(226, 236, 246);
            dgvStudents.ColumnHeadersDefaultCellStyle.ForeColor = NavyColor;
            dgvStudents.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.75f, FontStyle.Bold);
            dgvStudents.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgvStudents.DefaultCellStyle.Padding = new Padding(10, 0, 0, 0);
            dgvStudents.DefaultCellStyle.ForeColor = LabelColor;
            dgvStudents.DefaultCellStyle.SelectionBackColor = Color.FromArgb(222, 236, 248);
            dgvStudents.DefaultCellStyle.SelectionForeColor = LabelColor;
            dgvStudents.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 250, 252);
            dgvStudents.RowTemplate.Height = 42;

            AddColumn("StudentId", "Mã SV", 100, null);
            AddColumn("FullName", "Họ và tên", 172, null);
            AddColumn("DateOfBirth", "Ngày sinh", 104, "dd/MM/yyyy");
            AddColumn("Gender", "Giới tính", 72, null);
            AddColumn("Email", "Email", 190, null);
            AddColumn("Phone", "Điện thoại", 118, null);
            AddColumn("Score", "Điểm", 68, "0.0");
            AddColumn("ClassName", "Lớp", 218, null);
            DataGridViewTextBoxColumn colStatus = AddColumn("Status", "Trạng thái", 120, null);
            colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvStudents.SelectionChanged += DgvStudents_SelectionChanged;
            dgvStudents.CellPainting += DgvStudents_CellPainting;
            card.Controls.Add(dgvStudents);

            card.Controls.Add(new Label
            {
                Text = "Chọn một dòng để xem, sửa hoặc xóa thông tin sinh viên.", Location = new Point(16, 298), AutoSize = true,
                ForeColor = LabelColor, Font = new Font("Segoe UI", 9f), Anchor = AnchorStyles.Bottom | AnchorStyles.Left
            });
            card.Controls.Add(new Label
            {
                Text = "Các trường có dấu * là bắt buộc.", Location = new Point(1000, 298), Size = new Size(246, 20),
                TextAlign = ContentAlignment.MiddleRight, ForeColor = LabelColor, Font = new Font("Segoe UI", 9f),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Right
            });
        }

        private void BuildFooter()
        {
            var footer = new Panel
            {
                Location = new Point(0, 786), Size = new Size(1312, 34), BackColor = Color.FromArgb(228, 233, 240),
                Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right
            };
            footer.Controls.Add(new Label { Text = "Bài tập: xây dựng Windows Forms quản lý sinh viên theo lớp", Location = new Point(24, 9), AutoSize = true, ForeColor = LabelColor, Font = new Font("Segoe UI", 8.5f) });
            footer.Controls.Add(new Label
            {
                Text = "Thêm • Sửa • Xóa • Tìm kiếm • Lọc theo lớp", Location = new Point(900, 9), Size = new Size(388, 18),
                TextAlign = ContentAlignment.MiddleRight, ForeColor = LabelColor, Font = new Font("Segoe UI", 8.5f),
                Anchor = AnchorStyles.Top | AnchorStyles.Right
            });
            Controls.Add(footer);
        }

        // =====================================================================
        //  HAM HO TRO TAO DIEU KHIEN
        // =====================================================================
        private Panel CreateCard(Point location, Size size)
        {
            var card = new Panel { Location = location, Size = size, BackColor = Color.White, Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
            card.Paint += (s, e) =>
            {
                using (var pen = new Pen(BorderColor))
                    e.Graphics.DrawRectangle(pen, 0, 0, card.Width - 1, card.Height - 1);
            };
            Controls.Add(card);
            return card;
        }

        private void AddFieldLabel(Control parent, string text, int x, int y)
        {
            parent.Controls.Add(new Label
            {
                Text = text, Location = new Point(x, y), Size = new Size(108, 22), TextAlign = ContentAlignment.MiddleRight,
                ForeColor = LabelColor, Font = new Font("Segoe UI", 9.75f, FontStyle.Bold)
            });
        }

        private TextBox AddTextBox(Control parent, int x, int y)
        {
            var txt = new TextBox { Location = new Point(x, y), Size = new Size(226, 30) };
            parent.Controls.Add(txt);
            return txt;
        }

        private ComboBox AddComboBox(Control parent, int x, int y)
        {
            var cbo = new ComboBox { Location = new Point(x, y), Size = new Size(228, 30), DropDownStyle = ComboBoxStyle.DropDownList };
            parent.Controls.Add(cbo);
            return cbo;
        }

        private Button AddButton(Control parent, string text, int x, int y, int width, Color back, Color fore)
        {
            var btn = new Button
            {
                Text = text, Location = new Point(x, y), Size = new Size(width, 33), BackColor = back, ForeColor = fore,
                FlatStyle = FlatStyle.Flat, Font = new Font("Segoe UI", 9.75f, FontStyle.Bold), Cursor = Cursors.Hand
            };
            btn.FlatAppearance.BorderSize = 0;
            parent.Controls.Add(btn);
            return btn;
        }

        private DataGridViewTextBoxColumn AddColumn(string property, string header, int width, string format)
        {
            var col = new DataGridViewTextBoxColumn
            {
                DataPropertyName = property, HeaderText = header, Width = width, Name = "col" + property,
                SortMode = DataGridViewColumnSortMode.NotSortable
            };
            if (format != null) col.DefaultCellStyle.Format = format;
            dgvStudents.Columns.Add(col);
            return col;
        }

        /// <summary>Goi y chu mo trong o nhap (chi co tu .NET Core 3.0 tro len).</summary>
        private static void SetPlaceholder(TextBox txt, string text)
        {
            var prop = typeof(TextBox).GetProperty("PlaceholderText");
            if (prop != null) prop.SetValue(txt, text, null);
        }

        // =====================================================================
        //  NAP DU LIEU
        // =====================================================================
        private void LoadClasses()
        {
            List<SchoolClass> classes = service.GetClasses();
            cboClass.Items.Clear();
            cboClass.Items.AddRange(classes.ToArray());

            cboFilterClass.Items.Clear();
            cboFilterClass.Items.Add("Tất cả lớp");
            cboFilterClass.Items.AddRange(classes.ToArray());
            cboFilterClass.SelectedIndex = 0;
        }

        private void ShowStudents(List<Student> list)
        {
            dgvStudents.SelectionChanged -= DgvStudents_SelectionChanged;
            dgvStudents.DataSource = null;
            dgvStudents.DataSource = list;
            dgvStudents.ClearSelection();
            dgvStudents.SelectionChanged += DgvStudents_SelectionChanged;
            lblTotal.Text = "Tổng số: " + list.Count + " sinh viên";
        }

        private void DoSearch()
        {
            SchoolClass filter = cboFilterClass.SelectedItem as SchoolClass; // null = tat ca lop
            ShowStudents(service.Search(txtKeyword.Text, filter, (double)numMinScore.Value));
        }

        private void ClearForm()
        {
            txtId.Text = "";
            txtId.ReadOnly = false;
            txtName.Text = "";
            txtEmail.Text = "";
            txtPhone.Text = "";
            cboClass.SelectedIndex = cboClass.Items.Count > 0 ? 0 : -1;
            cboStatus.SelectedIndex = 0;
            dtpDob.Value = new DateTime(2006, 1, 1);
            radMale.Checked = true;
            numScore.Value = 0;
            dgvStudents.ClearSelection();
            txtId.Focus();
        }

        /// <summary>Doc du lieu tu cac o nhap thanh doi tuong Student.</summary>
        private Student ReadForm()
        {
            return new Student
            {
                StudentId = txtId.Text.Trim().ToUpper(),
                FullName = txtName.Text.Trim(),
                DateOfBirth = dtpDob.Value.Date,
                Gender = radMale.Checked ? "Nam" : "Nữ",
                Email = txtEmail.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Score = (double)numScore.Value,
                Status = cboStatus.SelectedItem as string,
                SchoolClass = cboClass.SelectedItem as SchoolClass
            };
        }

        private Student SelectedStudent()
        {
            if (dgvStudents.CurrentRow == null || !dgvStudents.CurrentRow.Selected) return null;
            return dgvStudents.CurrentRow.DataBoundItem as Student;
        }

        private void SelectRow(string studentId)
        {
            foreach (DataGridViewRow row in dgvStudents.Rows)
            {
                var s = row.DataBoundItem as Student;
                if (s != null && s.StudentId == studentId)
                {
                    row.Selected = true;
                    dgvStudents.CurrentCell = row.Cells[0];
                    return;
                }
            }
        }

        // =====================================================================
        //  XU LY SU KIEN
        // =====================================================================
        private void DgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            Student s = SelectedStudent();
            if (s == null) return;

            txtId.Text = s.StudentId;
            txtId.ReadOnly = true; // khong cho sua ma SV
            txtName.Text = s.FullName;
            dtpDob.Value = s.DateOfBirth;
            radMale.Checked = s.Gender == "Nam";
            radFemale.Checked = s.Gender != "Nam";
            txtEmail.Text = s.Email;
            txtPhone.Text = s.Phone;
            numScore.Value = (decimal)s.Score;
            cboClass.SelectedItem = s.SchoolClass;
            cboStatus.SelectedItem = s.Status;
        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (txtId.ReadOnly)
            {
                ShowWarning("Bạn đang xem một sinh viên có sẵn. Bấm \"Làm mới\" để nhập sinh viên mới.");
                return;
            }
            Student s = ReadForm();
            string error = service.Add(s);
            if (error != null) { ShowWarning(error); return; }

            DoSearch();
            SelectRow(s.StudentId);
            MessageBox.Show("Thêm sinh viên thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnEdit_Click(object sender, EventArgs e)
        {
            if (!txtId.ReadOnly)
            {
                ShowWarning("Vui lòng chọn sinh viên cần sửa trong danh sách.");
                return;
            }
            Student s = ReadForm();
            string error = service.Update(s);
            if (error != null) { ShowWarning(error); return; }

            DoSearch();
            SelectRow(s.StudentId);
            MessageBox.Show("Cập nhật thông tin thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (!txtId.ReadOnly)
            {
                ShowWarning("Vui lòng chọn sinh viên cần xóa trong danh sách.");
                return;
            }
            string id = txtId.Text;
            DialogResult answer = MessageBox.Show("Bạn có chắc muốn xóa sinh viên " + id + " - " + txtName.Text + "?",
                "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (answer != DialogResult.Yes) return;

            service.Delete(id);
            DoSearch();
            ClearForm();
        }

        private static void ShowWarning(string message)
        {
            MessageBox.Show(message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        /// <summary>Ve cot Trang thai dang "nhan" bo tron mau xanh.</summary>
        private void DgvStudents_CellPainting(object sender, DataGridViewCellPaintingEventArgs e)
        {
            if (e.RowIndex < 0 || dgvStudents.Columns[e.ColumnIndex].Name != "colStatus" || e.Value == null) return;

            e.PaintBackground(e.CellBounds, true);
            string text = e.Value.ToString();
            Color back = text == "Đang học" ? Color.FromArgb(226, 244, 233)
                       : text == "Bảo lưu" ? Color.FromArgb(255, 243, 214)
                       : text == "Thôi học" ? Color.FromArgb(252, 228, 228)
                       : Color.FromArgb(226, 236, 250);

            using (var font = new Font("Segoe UI", 8.75f, FontStyle.Bold))
            {
                Size textSize = TextRenderer.MeasureText(text, font);
                var pill = new Rectangle(e.CellBounds.X + 8, e.CellBounds.Y + (e.CellBounds.Height - 22) / 2, textSize.Width + 12, 22);
                using (GraphicsPath path = RoundedRect(pill, 10))
                using (var brush = new SolidBrush(back))
                {
                    e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
                    e.Graphics.FillPath(brush, path);
                }
                TextRenderer.DrawText(e.Graphics, text, font, pill, Color.FromArgb(40, 52, 66),
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            }
            e.Handled = true;
        }

        private static GraphicsPath RoundedRect(Rectangle r, int radius)
        {
            int d = radius * 2;
            var path = new GraphicsPath();
            path.AddArc(r.X, r.Y, d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y, d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90);
            path.AddArc(r.X, r.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }
    }
}
