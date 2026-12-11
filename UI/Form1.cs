using Business;
using LibraryApp.Entities;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace UI
{
    public partial class Form1 : Form
    {
        private readonly LoanService _loanService = new LoanService();

        public Form1()
        {
            InitializeComponent();
        }

        private void LoadMembers()
        {
            cmbMembers.DataSource = _loanService.GetAllMembers();
            cmbMembers.DisplayMember = "FullName";
            cmbMembers.ValueMember = "MemberId";
        }

        private void LoadBooks()
        {
            dvgBooks.DataSource = null;
            dvgBooks.DataSource = _loanService.GetAllBooks();

            if (dvgBooks.Columns["AuthorId"] != null)
                dvgBooks.Columns["AuthorId"].Visible = false;
            if (dvgBooks.Columns["ActiveLoanId"] != null)
                dvgBooks.Columns["ActiveLoanId"].Visible = false;
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            LoadMembers();
            LoadBooks();
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            if (dvgBooks.CurrentRow == null || cmbMembers.SelectedValue == null)
            {
                MessageBox.Show("Zəhmət olmasa kitab və üzv seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedBook = (Book)dvgBooks.CurrentRow.DataBoundItem;
            int memberId = (int)cmbMembers.SelectedValue;

            try
            {
                _loanService.BorrowBook(selectedBook.BookId, memberId);
                MessageBox.Show("Kitab uğurla icarəyə verildi.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            if (dvgBooks.CurrentRow == null)
            {
                MessageBox.Show("Zəhmət olmasa qaytarılacaq kitabı seçin.", "Xəbərdarlıq", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var selectedBook = (Book)dvgBooks.CurrentRow.DataBoundItem;

            try
            {
                _loanService.ReturnBook(selectedBook.BookId);
                MessageBox.Show("Kitab uğurla qaytarıldı.", "Məlumat", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadBooks();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Xəta", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
