using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace billot
{
    public partial class Renter : Form
    {
        string usename;
        
        public Renter(string user)
        {
            InitializeComponent();
            usename = user;
            label3.Text = "Welcome Back, " + usename + "!";
        }

        private void Tenant_Load(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {
      
            
        }

        private void button1_Click(object sender, EventArgs e)
        {
            this.Hide();
            s userLogout = new s();
            userLogout.Show();
         
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void groupBox3_Enter(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void pictureBox3_Click(object sender, EventArgs e)
        {

        }
    }
   
    
}
