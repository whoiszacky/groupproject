using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Login_Form
{
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(@"Data Source=lab000000;Initial Catalog=LoginDatabase;Integrated Security=True;Trust Server Certificate=True");

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                String querry = "SELECT * FROM Logindata WHERE user_name = '" + textBox4.Text + "'";
                SqlDataAdapter sda = new SqlDataAdapter(querry, conn);
                DataTable dtable = new DataTable();

                if (dtable.Rows.Count == 0)
                {
                    if (textBox6.Text != textBox5.Text)
                    {
                        MessageBox.Show("Please confirm password correctly");
                    }
                    else
                    {
                        string sqlQuery = "INSERT INTO Logindata (first_name, last_name, phone, adress, user_name, password) VALUES (@FirstName, @LastName, @Phone, @Address, @UserName, @Password)";
                        SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                        cmd.Parameters.AddWithValue("@FirstName", textBox1.Text);
                        cmd.Parameters.AddWithValue("@LastName", textBox2.Text);
                        cmd.Parameters.AddWithValue("@Phone", Int32.Parse(maskedTextBox1.Text)); // Assuming phone is of numeric data type
                        cmd.Parameters.AddWithValue("@Address", textBox3.Text);
                        cmd.Parameters.AddWithValue("@UserName", textBox4.Text);
                        cmd.Parameters.AddWithValue("@Password", textBox5.Text);

                        conn.Open();
                        int rowsAffected = cmd.ExecuteNonQuery();
                        conn.Close();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Account created successfully");
                            Thread.Sleep(2000);

                            Form4 form4 = new Form4();
                            form4.Show();
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("Failed to create account. Please check the details provided.");
                        }
                    }
                }
                else
                {
                    MessageBox.Show("User name taken");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("An error occurred: " + ex.Message);
            }
            finally
            {
                conn.Close();
            }
        }

        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            Junior1.Enabled = checkBox1.Checked;
            Senior1.Enabled = checkBox1.Checked;
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            Junior2.Enabled = checkBox2.Checked;
            Senior2.Enabled = checkBox2.Checked;
        }

        private void checkBox3_CheckedChanged(object sender, EventArgs e)
        {
            Junior3.Enabled = checkBox3.Checked;
            Senior3.Enabled = checkBox3.Checked;
        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void maskedTextBox1_MaskInputRejected(object sender, MaskInputRejectedEventArgs e)
        {

        }
    }
}
