using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoOlimpAttemt1.forms
{
    public partial class RegistrationForm : Form
    {
        public RegistrationForm()
        {
            InitializeComponent();
            dateTimePicker1.MaxDate = DateTime.Today;
            dateTimePicker2.MaxDate = DateTime.Today;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (textBox1.Text != "" 
                && textBox2.Text != "" 
                && textBox3.Text != "" 
                && textBox4.Text != ""
                && textBox6.Text != "" 
                && textBox7.Text != "" 
                && textBox8.Text != ""
                && maskedTextBox1.MaskCompleted == true
                && maskedTextBox2.MaskCompleted == true
                && maskedTextBox3.MaskCompleted == true
                )
            {
                Program.context.users.Add(new models.users
                {
                    login = textBox7.Text,
                    password = textBox8.Text,
                    s_name = textBox1.Text,
                    name = textBox2.Text,
                    l_name = textBox3.Text,
                    birthday = dateTimePicker1.Value,
                    passport_number = maskedTextBox2.Text,
                    passport_seria = maskedTextBox1.Text,
                    phone_number = maskedTextBox3.Text,
                    passport_given_by = textBox4.Text,
                    address = textBox6.Text,
                    passport_given_date = dateTimePicker2.Value
                    
                });
                try
                {
                    Program.context.SaveChanges();
                    this.Close();
                }
                catch (System.Data.Entity.Validation.DbEntityValidationException ex)
                {
                    var errors = ex.EntityValidationErrors
                        .SelectMany(x => x.ValidationErrors)
                        .Select(x => $"{x.PropertyName}: {x.ErrorMessage}");

                    MessageBox.Show(string.Join("\n", errors));
                }
            }
            else
            {
                MessageBox.Show("Заполните все поля");
            }
        }
    }
}
