using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;

namespace WindowsFormsApp4
{
    public partial class Form1 : Form
    {
        //Pkas public variable
        SqlConnection cnn = new SqlConnection();
        public Form1()
        {
            InitializeComponent();
        }
        

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {

        }

        private void txtsearch_TextChanged(object sender, EventArgs e)
        {
            
        }

        private void button5_Click(object sender, EventArgs e)
        {

        }

        private void btsearch_Click(object sender, EventArgs e)
        {
            String queryString = "select * from rental_info where rent_id like '"+txtsearch.Text+"' or  cus_name like '%"+txtsearch.Text+"%' or car_model like '"+txtsearch.Text+"%' or phone_number like '"+txtsearch.Text+"%'";
            //copy data
            SqlDataAdapter adapter = new SqlDataAdapter(queryString, cnn);
            //pkert table
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            //dak data jol grid
            dataGridView1.DataSource = dt;
            HeadText();
        }

        private void btsave_Click(object sender, EventArgs e)
        {
            try
            {
                string queruyString = "insert into rental_info values(" + txtid.Text + ", '" + txtname.Text + "', '" + txtmodel.Text + "', '" + txtrentdate.Text + "', '" + txtreturndate.Text + "', '" + txtphonenum.Text + "')";
                SqlDataAdapter adapter = new SqlDataAdapter(queruyString, cnn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
                MessageBox.Show("Insert successful");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
         
            LoadData();
            HeadText();
        }

        private void txtname_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtmodel_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtrentdate_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtid_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtreturndate_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label8_Click(object sender, EventArgs e)
        {

        }

        private void Form1_Load(object sender, EventArgs e)
        {
            try
            {
                //ta ng kleng connect tv DB
                cnn.ConnectionString = "data source = Malvo-LapTop\\SQLEXPRESS; initial catalog = car_rentaldb; integrated security = true";
                cnn.Open();
                MessageBox.Show("Database Connected");
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
            LoadData();
            HeadText();

        }
        public void LoadData()
        {
            string QueryString = "select * from rental_info";
            //copy pe db mk vs
            SqlDataAdapter adapter = new SqlDataAdapter(QueryString, cnn);
            //pkert memory table
            DataTable dt = new DataTable();
            //dak data jol table
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
        }
        public void HeadText()
        {
            dataGridView1.Columns[0].HeaderText = "ID";
            dataGridView1.Columns[1].HeaderText = "Name";
            dataGridView1.Columns[2].HeaderText = "Model";
            dataGridView1.Columns[3].HeaderText = "RentDate";
            dataGridView1.Columns[4].HeaderText = "ReturnDate";
            dataGridView1.Columns[5].HeaderText = "Phone Number";
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btupdate_Click(object sender, EventArgs e)
        {
            string queruyString = "update rental_info set ";

            //pkert list muy tuk yk ah query ng + pjol knea
            List<string> columnToUpdate = new List<string>();

            //yg dak if mkkkk derm3 check rk txtbox na del mean value ban vea update, ah ot mean vea ot update oy te
            if (!string.IsNullOrWhiteSpace(txtname.Text))
            {
                columnToUpdate.Add("cus_name = '"+txtname.Text+"'");
            }
            if (!string.IsNullOrWhiteSpace(txtmodel.Text))
            {
                columnToUpdate.Add("car_model = '" + txtmodel.Text + "'");
            }
            if (!string.IsNullOrWhiteSpace(txtrentdate.Text))
            {
                columnToUpdate.Add("rent_date = '" + txtrentdate.Text + "'");
            }
            if (!string.IsNullOrWhiteSpace(txtreturndate.Text))
            {
                columnToUpdate.Add("return_date = '" + txtreturndate.Text + "'");
            }
            if (!string.IsNullOrWhiteSpace(txtphonenum.Text))
            {
                columnToUpdate.Add("phone_number = '" + txtphonenum.Text + "'");
            }
            //trong ng dak oy vea brb yg tha dak data phg ban update ban
            if (columnToUpdate.Count == 0)
            {
                MessageBox.Show("Please Enter data to update");
                return;
            }
            if (columnToUpdate.Count >= 1)
            {
                MessageBox.Show("Updated successfully");
            }

            //alov yg + yk query tmey moaa
            queruyString += string.Join(", ", columnToUpdate)+ " where rent_id = "+txtid.Text+"";


            SqlDataAdapter adapter = new SqlDataAdapter(queruyString, cnn);
            DataTable dt = new DataTable();
            adapter.Fill(dt);
            dataGridView1.DataSource = dt;
            LoadData();
            HeadText();
        }

        private void btdelete_Click(object sender, EventArgs e)
        {
            try
            {
                string queruyString = "DELETE FROM rental_info WHERE rent_id = " + txtid.Text + "";
                SqlDataAdapter adapter = new SqlDataAdapter(queruyString, cnn);
                DataTable dt = new DataTable();
                adapter.Fill(dt);
                dataGridView1.DataSource = dt;
                MessageBox.Show("Row Deleted");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
                throw;
            }
            LoadData();
            HeadText() ;
        }

        private void btclear_Click(object sender, EventArgs e)
        {
            txtid.Text = "";
            txtname.Text = "";
            txtmodel.Text = "";
            txtrentdate.Text = "";
            txtreturndate.Text = "";
            txtphonenum.Text = "";
            txtsearch.Text = "";
            txtid.Enabled = true;
            LoadData();
            HeadText();
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int index = e.RowIndex;
            DataGridViewRow row = dataGridView1.Rows[index];
            txtid.Text= row.Cells[0].Value.ToString();
            txtname.Text = row.Cells[1].Value.ToString();
            txtmodel.Text = row.Cells[2].Value.ToString();
            txtrentdate.Text = row.Cells[3].Value.ToString();
            txtreturndate.Text = row.Cells[4].Value.ToString();
            txtphonenum.Text = row.Cells[5].Value.ToString();
            txtid.Enabled = false;
        }
    }
}
