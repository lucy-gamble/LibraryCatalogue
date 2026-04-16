using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BookCatalogue
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }
        FileManager fm = new FileManager();

        List<Book> books = new List<Book>();

        private void btnLoad_Click(object sender, EventArgs e)
        {
            books = fm.LoadBooks();
            ReloadBooks(books);
        }

        private void ReloadBooks(List<Book> books)
        {
            dgvBooks.Rows.Clear();
            dgvBooks.DataSource = null;
            dgvBooks.DataSource = books;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            dgvBooks.AutoGenerateColumns = true;
        }
    }
}
