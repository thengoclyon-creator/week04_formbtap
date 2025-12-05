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
    public partial class Form2 : Form
    {
        public string Mode = "ADD";   // ADD hoặc EDIT
        public int Index = -1;        // Index dòng sửa

        // Delegate
        public delegate void AddEmp(string msnv, string ten, string luong);
        public AddEmp SenderAdd;

        public delegate void UpdateEmp(int index, string msnv, string ten, string luong);
        public UpdateEmp SenderUpdate;

        public Form2()
        {
            InitializeComponent();
        }


        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnDongY_Click_1(object sender, EventArgs e)
        {
            string ms = txtMSNV.Text;
            string ten = txtTenNV.Text;
            string luong = txtLuong.Text;

            if (Mode == "ADD")
            {
                SenderAdd?.Invoke(ms, ten, luong);
            }
            else if (Mode == "EDIT")
            {
                SenderUpdate?.Invoke(Index, ms, ten, luong);
            }

            this.Close();
        }

        private void btnBoQua_Click_1(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
