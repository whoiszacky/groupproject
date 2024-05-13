using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Configuration;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Login_Form
{
    public partial class Form4 : Form
    {

        public Form4()
        {
            InitializeComponent();
        }
        SqlConnection conn = new SqlConnection(@"Data Source=lab000000;Initial Catalog=LoginDatabase; Integrated Security=True;Trust Server Certificate=True");
        private void InitializeComponent()
        {
            create_btn = new System.Windows.Forms.Button();
            title_input = new System.Windows.Forms.TextBox();
            roleInput = new System.Windows.Forms.ComboBox();
            groupBox1 = new GroupBox();
            role = new Label();
            description = new Label();
            Project_title = new Label();
            description_input = new RichTextBox();
            flowLayoutPanel1 = new FlowLayoutPanel();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // create_btn
            // 
            create_btn.BackColor = SystemColors.ActiveCaption;
            create_btn.Font = new Font("Nirmala UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            create_btn.Location = new Point(22, 382);
            create_btn.Name = "create_btn";
            create_btn.Size = new Size(222, 33);
            create_btn.TabIndex = 0;
            create_btn.Text = "Create";
            create_btn.UseVisualStyleBackColor = false;
            create_btn.Click += Create_btn_Click_1;
            // 
            // title_input
            // 
            title_input.Location = new Point(22, 64);
            title_input.Name = "title_input";
            title_input.Size = new Size(222, 29);
            title_input.TabIndex = 2;
            // 
            // roleInput
            // 
            roleInput.FormattingEnabled = true;
            roleInput.Location = new Point(22, 348);
            roleInput.Name = "roleInput";
            roleInput.Size = new Size(222, 29);
            roleInput.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.BackColor = SystemColors.Control;
            groupBox1.Controls.Add(role);
            groupBox1.Controls.Add(description);
            groupBox1.Controls.Add(create_btn);
            groupBox1.Controls.Add(roleInput);
            groupBox1.Controls.Add(Project_title);
            groupBox1.Controls.Add(description_input);
            groupBox1.Controls.Add(title_input);
            groupBox1.Font = new Font("Nirmala UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            groupBox1.Location = new Point(12, 38);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(392, 421);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Create new project";
            // 
            // role
            // 
            role.AutoSize = true;
            role.Font = new Font("Nirmala UI Semilight", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            role.Location = new Point(27, 322);
            role.Name = "role";
            role.Size = new Size(33, 17);
            role.TabIndex = 9;
            role.Text = "Role";
            // 
            // description
            // 
            description.AutoSize = true;
            description.Font = new Font("Nirmala UI Semilight", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            description.Location = new Point(22, 103);
            description.Name = "description";
            description.Size = new Size(70, 17);
            description.TabIndex = 8;
            description.Text = "Description";
            // 
            // Project_title
            // 
            Project_title.AutoSize = true;
            Project_title.Font = new Font("Nirmala UI Semilight", 9.75F, FontStyle.Italic, GraphicsUnit.Point, 0);
            Project_title.Location = new Point(22, 39);
            Project_title.Name = "Project_title";
            Project_title.Size = new Size(74, 17);
            Project_title.TabIndex = 8;
            Project_title.Text = "Project Title";
            // 
            // description_input
            // 
            description_input.Location = new Point(22, 132);
            description_input.Name = "description_input";
            description_input.Size = new Size(222, 177);
            description_input.TabIndex = 8;
            description_input.Text = "";
            // 
            // flowLayoutPanel1
            // 
            flowLayoutPanel1.AutoScroll = true;
            flowLayoutPanel1.Location = new Point(419, 38);
            flowLayoutPanel1.Name = "flowLayoutPanel1";
            flowLayoutPanel1.Size = new Size(474, 421);
            flowLayoutPanel1.TabIndex = 7;
            // 
            // Form4
            // 
            BackColor = SystemColors.ButtonHighlight;
            ClientSize = new Size(927, 521);
            Controls.Add(flowLayoutPanel1);
            Controls.Add(groupBox1);
            Name = "Form4";
            Load += Form4_Load;
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        private GroupBox groupBox1;
        private System.Windows.Forms.Button create_btn;
        private System.Windows.Forms.TextBox title_input;
        private System.Windows.Forms.ComboBox roleInput;
        private Label role;
        private Label description;
        private Label Project_title;
        private RichTextBox description_input;

        private void Form4_Load(object sender, EventArgs e)
        {
            String querry = "SELECT * FROM Requirements";
            SqlDataAdapter sda = new SqlDataAdapter(querry, conn);

            DataTable dtable = new DataTable();
            sda.Fill(dtable);

            for (int i = 0; i < dtable.Rows.Count; i++)
            {
                string a = dtable.Rows[i]["title"].ToString();
                string b = dtable.Rows[i]["description"].ToString();
                string c = dtable.Rows[i]["role"].ToString();
                int tester = a.Length;

                // Create a panel for the new project card
                Random rand = new Random();
                int red = rand.Next(50, 256); // Generate values between 50 and 255
                int green = rand.Next(50, 256); // Generate values between 50 and 255
                int blue = rand.Next(50, 256); // Generate values between 50 and 255

                // Create a panel for the new project card with a random background color
                Panel cardPanel = new Panel();
                cardPanel.BackColor = Color.FromArgb(red, green, blue);
                cardPanel.Size = new Size(200, 150); // Adjust size as needed
                cardPanel.Location = new Point(460, 200); // Adjust position as needed

                // Title label
                Label projectTitle = new Label();
                projectTitle.Text = a;
                projectTitle.Location = new Point(10, 10);
                cardPanel.Controls.Add(projectTitle);

                // Description label
                Label projectDescription = new Label();
                projectDescription.Text = b;
                projectDescription.Location = new Point(10, 30);
                projectDescription.AutoSize = false;
                projectDescription.AutoEllipsis = true;
                projectDescription.Width = 180; // Set the desired width for the label
                projectDescription.Height = TextRenderer.MeasureText(projectDescription.Text, projectDescription.Font, new Size(projectDescription.Width, 0), TextFormatFlags.WordBreak).Height; // Calculate height based on text and width for text wrapping
                cardPanel.Controls.Add(projectDescription);

                // Assigned role label
                Label assignedRole = new Label();
                assignedRole.Text = "Role: " + c;
                assignedRole.Location = new Point(10, TextRenderer.MeasureText(projectDescription.Text, projectDescription.Font, new Size(projectDescription.Width, 0), TextFormatFlags.WordBreak).Height + 40);
                cardPanel.Controls.Add(assignedRole);

                // Edit button
                System.Windows.Forms.Button editButton = new System.Windows.Forms.Button();
                editButton.Text = "Edit";
                editButton.Location = new Point(10, TextRenderer.MeasureText(projectDescription.Text, projectDescription.Font, new Size(projectDescription.Width, 0), TextFormatFlags.WordBreak).Height + 70);
                editButton.Click += (editSender, editEvent) =>
                {
                    // Add edit functionality here
                    Form5 editForm = new Form5(projectTitle.Text, projectDescription.Text);

                    editForm.ShowDialog();

                    projectTitle.Text = editForm.NewProjectTitle;
                    projectDescription.Text = editForm.NewProjectDescription;
                };
                cardPanel.Controls.Add(editButton);

                // Delete button
                System.Windows.Forms.Button deleteButton = new System.Windows.Forms.Button();
                deleteButton.Text = "Delete";
                deleteButton.Location = new Point(100, TextRenderer.MeasureText(projectDescription.Text, projectDescription.Font, new Size(projectDescription.Width, 0), TextFormatFlags.WordBreak).Height + 70);
                deleteButton.Click += (deleteSender, deleteEvent) =>
                {
                    string del = projectTitle.Text;
                    Delete_button(del);
                    cardPanel.Dispose(); // Remove the card panel from the form
                };
                cardPanel.Controls.Add(deleteButton);

                // Add the card panel to the form
                flowLayoutPanel1.Controls.Add(cardPanel);
            }
        }

        private void Create_btn_Click_1(object sender, EventArgs e)
        {
            if (title_input.Text != "" && description_input.Text != "" && roleInput.Text != "")
            {
                // Create a panel for the new project card
                Random rand = new Random();
                int red = rand.Next(50, 256); // Generate values between 50 and 255
                int green = rand.Next(50, 256); // Generate values between 50 and 255
                int blue = rand.Next(50, 256); // Generate values between 50 and 255

                // Create a panel for the new project card with a random background color
                Panel cardPanel = new Panel();
                cardPanel.BackColor = Color.FromArgb(red, green, blue);
                cardPanel.Size = new Size(200, 150); // Adjust size as needed
                cardPanel.Location = new Point(460, 200); // Adjust position as needed

                // Title label
                Label projectTitle = new Label();
                projectTitle.Text = title_input.Text;
                projectTitle.Location = new Point(10, 10);
                cardPanel.Controls.Add(projectTitle);

                // Description label
                Label projectDescription = new Label();
                projectDescription.Text = description_input.Text;
                projectDescription.Location = new Point(10, 30);
                projectDescription.AutoSize = false;
                projectDescription.AutoEllipsis = true;
                projectDescription.Width = 200; // Set the desired width for the label
                projectDescription.Height = TextRenderer.MeasureText(projectDescription.Text, projectDescription.Font, new Size(projectDescription.Width, 0), TextFormatFlags.WordBreak).Height; // Calculate height based on text and width for text wrapping
                cardPanel.Controls.Add(projectDescription);

                // Assigned role label
                Label assignedRole = new Label();
                assignedRole.Text = roleInput.Text;
                assignedRole.Location = new Point(10, TextRenderer.MeasureText(projectDescription.Text, projectDescription.Font, new Size(projectDescription.Width, 0), TextFormatFlags.WordBreak).Height + 40);
                cardPanel.Controls.Add(assignedRole);

                // Edit button
                System.Windows.Forms.Button editButton = new System.Windows.Forms.Button();
                editButton.Text = "Edit";
                editButton.Location = new Point(10, TextRenderer.MeasureText(projectDescription.Text, projectDescription.Font, new Size(projectDescription.Width, 0), TextFormatFlags.WordBreak).Height + 70);
                editButton.Click += (editSender, editEvent) =>
                {
                    // Add edit functionality here
                    Form5 editForm = new Form5(projectTitle.Text, projectDescription.Text);

                    editForm.ShowDialog();

                    projectTitle.Text = editForm.NewProjectTitle;
                    projectDescription.Text = editForm.NewProjectDescription;
                };
                cardPanel.Controls.Add(editButton);

                // Delete button
                System.Windows.Forms.Button deleteButton = new System.Windows.Forms.Button();
                deleteButton.Text = "Delete";
                deleteButton.Location = new Point(100, TextRenderer.MeasureText(projectDescription.Text, projectDescription.Font, new Size(projectDescription.Width, 0), TextFormatFlags.WordBreak).Height + 70);
                deleteButton.Click += (deleteSender, deleteEvent) =>
                {
                    string del = projectTitle.Text;
                    Delete_button(del);
                    cardPanel.Dispose(); // Remove the card panel from the form
                };
                cardPanel.Controls.Add(deleteButton);

                // Add the card panel to the form
                flowLayoutPanel1.Controls.Add(cardPanel);

                try
                {
                    string sqlQuery = "INSERT INTO Requirements (title, description, role) VALUES (@Tile, @Til, @Ti)";
                    SqlCommand cmd = new SqlCommand(sqlQuery, conn);
                    cmd.Parameters.AddWithValue("@Tile", title_input.Text);
                    cmd.Parameters.AddWithValue("@Til", description_input.Text);
                    cmd.Parameters.AddWithValue("@Ti", roleInput.Text);

                    conn.Open();
                    int rowsAffected = cmd.ExecuteNonQuery();
                    conn.Close();
                }
                catch (Exception ex)
                {
                    MessageBox.Show("An error occurred: " + ex.Message);
                }
            }
            else
            {
                MessageBox.Show("Pleas input information");
            }
        }

        private void Delete_button(string se)
        {
            string del = "DELETE FROM Requirements WHERE title='" + se + "'";

            SqlDataAdapter sda = new SqlDataAdapter(del, conn);

            DataTable dtable = new DataTable();
            sda.Fill(dtable);
        }

        private FlowLayoutPanel flowLayoutPanel1;
    }
}
