using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Goldgym
{
    public partial class frmMemberDetails : Form
    {
        SqlConnection con = new SqlConnection("Data Source=.;Initial Catalog=goldgym;Integrated Security=True");
        public frmMemberDetails()
        {
            InitializeComponent();
        }

        private void frmMemberDetails_Load(object sender, EventArgs e)
        {
            
            LoadGyms();
            LoadMembers();
            LoadGenderOptions();
        }
        private void LoadGyms()
        {
            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM goldgyms", con);
            DataTable dt = new DataTable();
            da.Fill(dt);

            cmbGyms.DataSource = dt;
            cmbGyms.DisplayMember = "goldgymlocation";
            cmbGyms.ValueMember = "id";
        }
        private void LoadMembers()
        {
            if (cmbGyms.SelectedValue == null) return;

            SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM memberinfo WHERE id = @id", con);
            da.SelectCommand.Parameters.AddWithValue("@id", cmbGyms.SelectedValue);
            DataTable dt = new DataTable();
            da.Fill(dt);
            dgvMembers.DataSource = dt;
        }
        private void LoadGenderOptions()
        {
            cmbGender.Items.Clear();
            cmbGender.Items.Add("Male");
            cmbGender.Items.Add("Female");
            cmbGender.Items.Add("Other");
            cmbGender.SelectedIndex = 0; 
        }
        private void cmbGyms_SelectionChangeCommitted(object sender, EventArgs e)
        {
            LoadMembers();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] imgData = null;
                if (!string.IsNullOrEmpty(txtPicture.Text))
                {
                    Image img = Image.FromFile(txtPicture.Text);
                    MemoryStream ms = new MemoryStream();
                    img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    imgData = ms.ToArray();
                }

                SqlCommand cmd = new SqlCommand(@"INSERT INTO memberinfo
                (MemberId, Membername, age, gender, [address], contact, picture, id)
                VALUES (@MemberId, @Membername, @age, @gender, @address, @contact, @picture, @id)", con);

                cmd.Parameters.AddWithValue("@MemberId", txtMemberId.Text);
                cmd.Parameters.AddWithValue("@Membername", txtName.Text);
                cmd.Parameters.AddWithValue("@age", txtAge.Text);
                cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@id", cmbGyms.SelectedValue);
                cmd.Parameters.Add("@picture", SqlDbType.VarBinary).Value = (object)imgData ?? DBNull.Value;

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Member added successfully!");
                LoadMembers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Insert failed: " + ex.Message);
                con.Close();
            }
        }

        private void dgvMembers_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                txtMemberId.Text = dgvMembers.Rows[e.RowIndex].Cells["MemberId"].Value.ToString();
                txtName.Text = dgvMembers.Rows[e.RowIndex].Cells["Membername"].Value.ToString();
                txtAge.Text = dgvMembers.Rows[e.RowIndex].Cells["age"].Value.ToString();
                cmbGender.SelectedItem = dgvMembers.Rows[e.RowIndex].Cells["gender"].Value.ToString();
                txtAddress.Text = dgvMembers.Rows[e.RowIndex].Cells["address"].Value.ToString();
                txtContact.Text = dgvMembers.Rows[e.RowIndex].Cells["contact"].Value.ToString();

                if (dgvMembers.Rows[e.RowIndex].Cells["picture"].Value != DBNull.Value)
                {
                    byte[] imgData = (byte[])dgvMembers.Rows[e.RowIndex].Cells["picture"].Value;
                    MemoryStream ms = new MemoryStream(imgData);
                    pictureBox1.Image = Image.FromStream(ms);
                }
                else
                {
                    pictureBox1.Image = null;
                }
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                byte[] imgData = null;
                if (!string.IsNullOrEmpty(txtPicture.Text))
                {
                    Image img = Image.FromFile(txtPicture.Text);
                    MemoryStream ms = new MemoryStream();
                    img.Save(ms, System.Drawing.Imaging.ImageFormat.Png);
                    imgData = ms.ToArray();
                }

                SqlCommand cmd = new SqlCommand(@"UPDATE memberinfo SET 
                    Membername=@Membername, age=@age, gender=@gender, 
                    address=@address, contact=@contact, picture=@picture, id=@id 
                    WHERE MemberId=@MemberId", con);

                cmd.Parameters.AddWithValue("@MemberId", txtMemberId.Text);
                cmd.Parameters.AddWithValue("@Membername", txtName.Text);
                cmd.Parameters.AddWithValue("@age", txtAge.Text);
                cmd.Parameters.AddWithValue("@gender", cmbGender.SelectedItem.ToString());
                cmd.Parameters.AddWithValue("@address", txtAddress.Text);
                cmd.Parameters.AddWithValue("@contact", txtContact.Text);
                cmd.Parameters.AddWithValue("@id", cmbGyms.SelectedValue);
                cmd.Parameters.Add("@picture", SqlDbType.VarBinary).Value = (object)imgData ?? DBNull.Value;

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Updated successfully!");
                LoadMembers();
                ClearFields();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Update failed: " + ex.Message);
                con.Close();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Are you sure?", "Delete", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                SqlCommand cmd = new SqlCommand("DELETE FROM memberinfo WHERE MemberId=@MemberId", con);
                cmd.Parameters.AddWithValue("@MemberId", txtMemberId.Text);

                con.Open();
                cmd.ExecuteNonQuery();
                con.Close();

                MessageBox.Show("Deleted successfully!");
                LoadMembers();
                ClearFields();
            }
        }

        private void btnPicture_Click(object sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                txtPicture.Text = openFileDialog1.FileName;
                pictureBox1.Image = Image.FromFile(openFileDialog1.FileName);
            }
        }
        private void ClearFields()
        {
            txtMemberId.Clear();
            txtName.Clear();
            txtAge.Clear();
            txtAddress.Clear();
            txtContact.Clear();
            txtPicture.Clear();
            pictureBox1.Image = null;
            cmbGender.SelectedIndex = -1;
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearFields();
        }
    }
}
