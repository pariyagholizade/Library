using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Library.Service;

namespace Library
{
    public partial class orderfrm : Form
    {

        Order order = new Order();
        private List<int> numbers = new List<int>();
        public orderfrm()
        {
            InitializeComponent();
        }



        private void BtnAdd_Click(object sender, EventArgs e)
        {
            if (string .IsNullOrWhiteSpace (txtPrice .Text))
            {
                MessageBox.Show("لطفا یک عدد را وارد کنید");
                return;
            }
            try
            {
                int value = int.Parse(txtPrice.Text);
                numbers.Add(value);
                MessageBox.Show("عدد مورد نظر اضافه شد");

                txtPrice.Clear();
                txtPrice.Focus();
            }
            catch (Exception)
            {
                MessageBox.Show("ورودی حتما باید عدد باشد!");
            }
        }

        private void BtnCalculate_Click(object sender, EventArgs e)
        {
            float sum = 0;
            foreach (int num in numbers)
            {
                  sum += num;
            }
            if (sum > 500000)
            {
                float s = sum * 20 / 100;
                MessageBox.Show($"مبلغ پرداختی {sum } می باشد ");
            }
            else
            {
                MessageBox.Show($"مبلغ پرداختی {sum} می باشد");
            }

        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            dgvBook.DataSource = order.GetBooksByFilter(txtSearch .Text );
        }

        private void txtPrice_TextChanged(object sender, EventArgs e)
        {

        }

        private void dgvBook_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (dgvBook.CurrentRow != null)
            {
                txtPrice .Text  = dgvBook.CurrentRow.Cells[2].Value.ToString();
            }
        }
    }
}
