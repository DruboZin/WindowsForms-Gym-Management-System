using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Goldgym
{
    public partial class goldgyminsert : Form
    {
        SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=goldgym;Integrated Security=True");
        public goldgyminsert()
        {
            InitializeComponent();
        }

        private void goldgyminsert_Load(object sender, EventArgs e)
        {
            
            this.goldgymsTableAdapter.Fill(this.goldgymDataSet2.goldgyms);

        }

        private void btnsave_Click(object sender, EventArgs e)
        {
            con.Open();
            SqlCommand cmd = new SqlCommand("INSERT INTO goldgyms(goldgymlocation) Values (@location)", con);
            cmd.Parameters.AddWithValue("@location", txtlocation.Text);
            cmd.ExecuteNonQuery();
            RefreshBGTable();

            MessageBox.Show("Data Insertion successfully");
            txtlocation.Text = " ";
            con.Close();
        }
        private void RefreshBGTable()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM goldgyms", con);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dataGridView1.DataSource = dt;
        }
    }
}
