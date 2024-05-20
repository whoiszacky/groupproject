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
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        SqlConnection conn = new SqlConnection(@"Data Source=lab000000;Initial Catalog=LoginDatabase;Integrated Security=True;Trust Server Certificate=True");
        int id;
        private void button2_Click(object sender, EventArgs e)
        {
            String user_name, password;

            user_name = textBox1.Text;
            password = textBox2.Text;


            try
            {
                String querry = "SELECT * FROM Logindata WHERE user_name = '" + textBox1.Text + "' AND password = '" + textBox2.Text + "'";
                SqlDataAdapter sda = new SqlDataAdapter(querry, conn);

                DataTable dtable = new DataTable();
                sda.Fill(dtable);

                if (dtable.Rows.Count > 0)
                {
                    user_name = textBox1.Text;
                    password = textBox2.Text;

                    Form4 form4 = new Form4();
                    form4.Show();
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Login details are wrong");
                    textBox1.Clear();
                    textBox2.Clear();
                }
            }
            catch
            {
                MessageBox.Show("Error");
            }
            finally
            {
                conn.Close();
            }
        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
