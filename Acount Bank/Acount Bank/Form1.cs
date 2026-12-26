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

namespace Acount_Bank
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        SqlConnection con = new SqlConnection(
            @"Data Source=localhost\SQLEXPRESS;Initial Catalog=Banks;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;");

        private void btnsave_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "INSERT INTO Accounts (FullName, Deposit, DateOfCreateAccount) VALUES (@FullName, @Deposit, ISNULL(CONVERT(DATE, NULLIF(@Date, '')), GETDATE()))";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@FullName", txtacountname.Text);
                cmd.Parameters.AddWithValue("@Deposit", decimal.Parse(txtdeposit.Text));
                cmd.Parameters.AddWithValue("@Date", txtdatecreated.Text.Trim());

                cmd.ExecuteNonQuery();

                MessageBox.Show("Data Saved Successfully!");
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnupdate_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "UPDATE Accounts SET FullName=@FullName, Deposit=@Deposit, DateOfCreateAccount=ISNULL(CONVERT(DATE, NULLIF(@Date, '')), GETDATE()) WHERE AccountID=@Id";

                SqlCommand cmd = new SqlCommand(query, con);

                cmd.Parameters.AddWithValue("@Id", int.Parse(txtacountid.Text));
                cmd.Parameters.AddWithValue("@FullName", txtacountname.Text);
                cmd.Parameters.AddWithValue("@Deposit", decimal.Parse(txtdeposit.Text));
                cmd.Parameters.AddWithValue("@Date", txtdatecreated.Text.Trim());

                int rows = cmd.ExecuteNonQuery();

                if (rows > 0)
                {
                    MessageBox.Show("The Data Was Updated Successfully!");
                }
                else
                {
                    MessageBox.Show("Data Wasn't Found!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btndelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (MessageBox.Show(
                    "Do You Want To Delete This Record?",
                    "Confirm",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    con.Open();

                    string query = "DELETE FROM Accounts WHERE AccountID=@Id";

                    SqlCommand cmd = new SqlCommand(query, con);

                    cmd.Parameters.AddWithValue("@Id", int.Parse(txtacountid.Text));

                    int rows = cmd.ExecuteNonQuery();

                    if (rows > 0)
                    {
                        MessageBox.Show("The Data Was Deleted Successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Datatada lama Helin!");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btnclear_Click(object sender, EventArgs e)
        {
            txtacountid.Clear();
            txtacountname.Clear();
            txtdeposit.Clear();
            txtdatecreated.Clear();

            txtacountname.Focus();
        }

        private void btnRead_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "SELECT * FROM Accounts";

                SqlDataAdapter da = new SqlDataAdapter(query, con);

                DataSet ds = new DataSet();

                da.Fill(ds);

                dataGridView1.DataSource = ds.Tables[0];
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void btntotalcount_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "SELECT COUNT(*) FROM Accounts";

                SqlCommand cmd = new SqlCommand(query, con);

                int total = (int)cmd.ExecuteScalar();

                MessageBox.Show("Total People: " + total);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        private void lbltotal_Click(object sender, EventArgs e)
        {

        }

        private void lbldisplay_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "SELECT COUNT(*) FROM Accounts";

                SqlCommand cmd = new SqlCommand(query, con);

                int total = (int)cmd.ExecuteScalar();

                lbldisplay.Text = total.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }

        
             // Display so bandhig
        private void lblTotalCount_Click(object sender, EventArgs e)
        {
            try
            {
                con.Open();

                string query = "SELECT COUNT(*) FROM Accounts";

                SqlCommand cmd = new SqlCommand(query, con);

                int total = (int)cmd.ExecuteScalar();

                lbldisplay.Text = total.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                con.Close();
            }
        }
    }
    }




