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
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Login_Form
{
    public partial class Form5 : Form
    {
        String memory1, memory2, som;
        public string NewProjectTitle { get; set; }
        public string NewProjectDescription { get; set; }
        public Form5(string currentTitle, string currentDescription)
        {
            InitializeComponent();

            textBox1.Text = currentTitle;
            memory1 = currentTitle;
            richTextBox1.Text = currentDescription;
            memory2 = currentDescription;
        }
        SqlConnection conn = new SqlConnection(@"Data Source=lab000000;Initial Catalog=LoginDatabase;Integrated Security=True;Trust Server Certificate=True");

        private void button2_Click(object sender, EventArgs e)
        {
            
            try
            {
                String querry = "UPDATE Requirements SET title='" + textBox1.Text + "', description='" + richTextBox1.Text + "' WHERE title='" + memory1 + "'"; // AND descript='" + richTextBox1.Text + "'  AND descript = '" + memory2 + "'
                SqlDataAdapter sda = new SqlDataAdapter(querry, conn);

                DataTable dtable = new DataTable();
                sda.Fill(dtable);
            }
            catch(Exception ex) 
            {
                MessageBox.Show(ex.Message);
            }
            finally
            {
                conn.Close();
            }
            

            NewProjectTitle = textBox1.Text;
            NewProjectDescription = richTextBox1.Text;

            Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
