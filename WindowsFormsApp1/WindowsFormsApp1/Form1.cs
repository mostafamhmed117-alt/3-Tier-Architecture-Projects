using ContactsBusinessLayer;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApp1
{
    public partial class frmListContacts : Form
    {
        public frmListContacts()
        {
            InitializeComponent();
        }

        private void _RefreshContactsList()
        {
            dgvAllContacts.DataSource = clsContact.GetAllContacts();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            _RefreshContactsList();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmAddEditContacts frm = new frmAddEditContacts(-1);
            frm.ShowDialog();
            _RefreshContactsList();
        }

        private void Edit_Click(object sender, EventArgs e)
        {
            frmAddEditContacts frm = new frmAddEditContacts((int)dgvAllContacts.CurrentRow.Cells[0].Value);
            frm.ShowDialog();
            _RefreshContactsList();
        }

        private void Delete_Click(object sender, EventArgs e)
        {
            if(MessageBox.Show("Are you sure you want to delete contact [" + dgvAllContacts.CurrentRow.Cells[0].Value + "]","Confirm Delete",MessageBoxButtons.OKCancel)== DialogResult.OK)
            {
                if (clsContact.DeleteContact((int)dgvAllContacts.CurrentRow.Cells[0].Value))
                {
                    MessageBox.Show("Contact Deleted Successfully.");
                    _RefreshContactsList();
                }
                else
                    MessageBox.Show("Contact is not deleted.");
            }
        }
    }
}
