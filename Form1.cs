using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics.Tracing;
using System.Drawing;
using System.Linq;
using System.Reflection.Emit;
using System.Runtime.ConstrainedExecution;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml;

namespace billot
{
    public partial class s : Form
    {
        public s()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
       
        }

        private void button2_Click(object sender, EventArgs e)
        {
            //Insert into TblInfo Values('jeendy@gmail.com', '1234');
            string sql = "Insert into TblInfo Values('" + emailTxt.Text + "', '" + passTxt.Text + "')";
            Database db = new Database();
            if (db.cudCMD(sql) > 0 )
            {
                try
                {
                    MessageBox.Show("Account created sucessfully", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch
                {
                    MessageBox.Show("An error has been occured", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }




            string creatUser = emailTxt.Text;
            string createpass = passTxt.Text;
          
            if (creatUser == "" || createpass == "")
            {
                MessageBox.Show("PLease fill all fields");
                return;
            }
            else
            {
                MessageBox.Show("Account Created Successfully!","Succcessful",MessageBoxButtons.OK,MessageBoxIcon.Information);
                return;
            }
        }
      
        private void button1_Click(object sender, EventArgs e)
        {
            string user = emailTxt.Text;
            string pass =passTxt.Text;
            string welcome = emailTxt.Text;

            if (user == "admin" && pass == "1234")
            {
                MessageBox.Show("login Successful", "success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                Form2 dashboard = new Form2();
                dashboard.Show();
                this.Hide();
            }
            else if (user == emailTxt.Text && pass == passTxt.Text&& user != "admin" && pass != "1234"&& user !=""||pass != "")
            {

              
               
             
                MessageBox.Show("login Successful", "success", MessageBoxButtons.OK, MessageBoxIcon.Information);
           
                Renter Name = new Renter(welcome);
                Name.Show();
                this.Hide();
             
            }

            else {
                MessageBox.Show("Invalid Username of Password", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }

         
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                Database db = new Database();
                toolStripStatusLabel1.ForeColor = Color.Green;
            }
            catch
            {
                toolStripStatusLabel1.ForeColor = Color.Red;
            }
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void backgroundWorker2_DoWork(object sender, DoWorkEventArgs e)
        {

        }

        private void aBOUTToolStripMenuItem_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Developer"
                +Environment.NewLine+"Winzel Kaye Aceveda"
                + Environment.NewLine+"Jeendy Ann Anonuevo"
                +Environment.NewLine+"John Paul Songco"
                +Environment.NewLine+"Rochelle Afable");  
        }

        private void dASHBOARDToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Hide();
            Form2 dashboard = new Form2();
            dashboard.Show();
        }

        private void forgotLbl_Click(object sender, EventArgs e)
        {

        }

        private void toolStripStatusLabel1_Click(object sender, EventArgs e)
        {

        }
    }
}
