using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace LR_3
{
    public partial class Form : System.Windows.Forms.Form
    {
        private Repository repo = new Repository();

        public Form()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is Student s)
            {
                repo.Remove(s);
                UpdateList();
            }
            else
            {
                MessageBox.Show("Виберіть студента зі списку!");
            }
        }


        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text.Trim();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("Введіть ім'я студента!");
                return;
            }

            var student = new Student
            {
                Id = repo.GetAll().Count + 1,
                Name = name
            };

            repo.Add(student);
            UpdateList();
            textBox1.Clear();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(textBox2.Text, out int id))
            {
                MessageBox.Show("Введіть коректний ID!");
                return;
            }

            var found = repo.GetById(id);

            if (found != null)
                MessageBox.Show($"Знайдено: {found.Name}");
            else
                MessageBox.Show("Студента не знайдено");
        }


        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }
        
        private void button4_Click(object sender, EventArgs e)
        {
            if (listBox1.SelectedItem is Student s)
            {
                string newName = textBox3.Text.Trim();

                if (string.IsNullOrWhiteSpace(newName))
                {
                    MessageBox.Show("Введіть нове ім'я!");
                    return;
                }

                s.Name = newName;
                UpdateList();
            }
            else
            {
                MessageBox.Show("Виберіть студента зі списку!");
            }
        }

        private void UpdateList()
        {
            listBox1.DataSource = null;
            listBox1.DataSource = repo.GetAll();
        }

        private void textBox3_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
