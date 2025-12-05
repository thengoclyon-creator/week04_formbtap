using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace week04_formbtap
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        // Delegate để nhận dữ liệu từ Form2
        public void AddEmployee(string msnv, string ten, string luong)
        {
            dgvNhanVien.Rows.Add(msnv, ten, luong);
        }

        public void UpdateEmployee(int index, string msnv, string ten, string luong)
        {
            dgvNhanVien.Rows[index].Cells[0].Value = msnv;
            dgvNhanVien.Rows[index].Cells[1].Value = ten;
            dgvNhanVien.Rows[index].Cells[2].Value = luong;
        }


        private void btnThem_Click_1(object sender, EventArgs e)
        {
            Form2 f = new Form2();
            f.Mode = "ADD";
            f.SenderAdd = AddEmployee;
            f.ShowDialog();
        }

        private void btnSua_Click_1(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow == null) return;

            int index = dgvNhanVien.CurrentRow.Index;

            Form2 f = new Form2();
            f.Mode = "EDIT";
            f.Index = index;

            f.txtMSNV.Text = dgvNhanVien.Rows[index].Cells[0].Value.ToString();
            f.txtTenNV.Text = dgvNhanVien.Rows[index].Cells[1].Value.ToString();
            f.txtLuong.Text = dgvNhanVien.Rows[index].Cells[2].Value.ToString();

            f.SenderUpdate = UpdateEmployee;

            f.ShowDialog();
        }

        private void btnXoa_Click_1(object sender, EventArgs e)
        {
            if (dgvNhanVien.CurrentRow != null)
            {
                dgvNhanVien.Rows.Remove(dgvNhanVien.CurrentRow);
            }
        }

        private void btnDong_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
