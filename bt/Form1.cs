using bt;
using System;
using System.Data.Entity;
using System.Linq;
using System.Windows.Forms;

namespace bt
{
    public partial class Form1 : Form
    {
        SchoolContext db = new SchoolContext();
        BindingSource bs = new BindingSource();
        private bool isAdding;

        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            cboMajor.Items.AddRange(new string[]
            {
                "Công nghệ thông tin",
                "Kinh tế",
                "Ngôn ngữ Anh"
            });

            LoadData();
            BindControls();
            

        }

        void LoadData()
        {
            db.Students.Load();
            bs.DataSource = db.Students.Local.ToBindingList();
            dgvStudents.DataSource = bs;
        }

        void BindControls()
        {
            txtFullName.DataBindings.Clear();
            txtAge.DataBindings.Clear();
            cboMajor.DataBindings.Clear();

            txtFullName.DataBindings.Add("Text", bs, "FullName");
            txtAge.DataBindings.Add("Text", bs, "Age");
            cboMajor.DataBindings.Add("Text", bs, "Major");
        }
        private void txtFullName_Enter(object sender, EventArgs e)
        {
            // Ngắt binding
            txtFullName.DataBindings.Clear();
            txtAge.DataBindings.Clear();
            cboMajor.DataBindings.Clear();

            // Clear dữ liệu để nhập mới
            txtFullName.Clear();
            txtAge.Clear();
            cboMajor.SelectedIndex = -1;
        }

        // ➕ THÊM
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!isAdding)
            {
                // Chuyển sang chế độ thêm
                isAdding = true;

                txtFullName.DataBindings.Clear();
                txtAge.DataBindings.Clear();
                cboMajor.DataBindings.Clear();

                txtFullName.Clear();
                txtAge.Clear();
                cboMajor.SelectedIndex = -1;
                txtFullName.Focus();
                return;
            }

            // ==== THỰC SỰ THÊM DỮ LIỆU ====
            Student s = new Student
            {
                FullName = txtFullName.Text,
                Age = int.Parse(txtAge.Text),
                Major = cboMajor.Text
            };

            db.Students.Add(s);
            db.SaveChanges();

            // Quay lại chế độ xem
            isAdding = false;
            BindControls();
            bs.MoveLast();
        }


        private void dgvStudents_SelectionChanged(object sender, EventArgs e)
        {
            if (isAdding) return;
        }


        // ❌ XÓA
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (bs.Current is Student s)
            {
                db.Students.Remove(s);
                db.SaveChanges();
                LoadData();
            }
        }

        // ✏️ SỬA
        private void btnEdit_Click(object sender, EventArgs e)
        {
            db.SaveChanges();
            LoadData();
        }

        // ▶️ NEXT
        private void btnNext_Click(object sender, EventArgs e)
        {
            if (bs.Position < bs.Count - 1)
                bs.Position++;
        }

        // ◀️ PREVIOUS
        private void btnPrevious_Click(object sender, EventArgs e)
        {
            if (bs.Position > 0)
                bs.Position--;
        }
    }
}
