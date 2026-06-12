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
using Library.Repository;
using Library.Service;

namespace Library
{

    public partial class booksfrm : Form
    {
        LibraryEntities db = new LibraryEntities();
        Book book = new Book();

        public object Title { get; private set; }

        public booksfrm()
        {
            InitializeComponent();
        }

        private void Clear()
        {
            txtSearch.Text = "";
            txtBook.Text = "";
            txtAuthor.Text = "";
            txtPrice.Text = "";
            txtStockQuantity.Text = "";
        }
        private void textBox1_TextChanged(object sender, EventArgs e)
        {

            dgvbooks.DataSource = book.GetBooksByFilter(txtSearch.Text);
        }

        private void booksfrm_Load(object sender, EventArgs e)
        {
            dgvbooks.AutoGenerateColumns = false;
            dgvbooks.DataSource = book.GetAllBooks();
            
            

        }

        private void BtnAdd_Click(object sender, EventArgs e)
        {
            Books books = new Books()
            {
                Title=txtBook.Text ,
                Author=txtAuthor.Text ,
                Price=txtPrice.Text ,
                StockQuantity=int.Parse (txtStockQuantity .Text)  ,

            };
            book.InsertBook(books);
            book.Save();
            
            

 
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            dgvbooks .DataSource = book.GetBooksByFilter(txtSearch .Text);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //دکمه بروز رسانی

            dgvbooks.DataSource = book.GetAllBooks();
            Clear();

        }

        private void BtnDelete_Click(object sender, EventArgs e)
        {
            if (dgvbooks .CurrentRow!=null)
            {
                string name = dgvbooks.CurrentRow.Cells[1].Value.ToString();
                var id = dgvbooks.CurrentRow.Cells[0].Value;
                int idd = Convert.ToInt32(id);
                if (MessageBox .Show ("آیا مطمئن هستید؟","توجه",MessageBoxButtons.YesNo,MessageBoxIcon.Question)== DialogResult.Yes)
                {
                    book.DeleteBook(idd);
                    book.Save();
                    dgvbooks.DataSource = book.GetAllBooks();
                }
            }
        }
    }
}
