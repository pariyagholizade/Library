using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Library
{
    public partial class mainfrm : Form
    {
        public mainfrm()
        {
            InitializeComponent();
        }

        private void BynBooks_Click(object sender, EventArgs e)
        {
            booksfrm booksfrm = new booksfrm();
            booksfrm.ShowDialog();
        }

        private void btnOrders_Click(object sender, EventArgs e)
        {
            orderfrm orderfrm = new orderfrm();
            orderfrm.ShowDialog();
        }

        private void mainfrm_Load(object sender, EventArgs e)
        {

        }
    }
}
