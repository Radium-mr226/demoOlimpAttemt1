using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using demoOlimpAttemt1.userClasses;

namespace demoOlimpAttemt1.forms
{
    public partial class CompareForm : Form
    {
        public CompareForm()
        {
            InitializeComponent();
            FillFields();
        }

        private void FillFields()
        {
            HideFields();
            if (compareStorage.Items.Count > 0)
            {
                compareTarif item1 = compareStorage.Items[0];
                textBox1.Text = item1.tarifName.ToString();
                textBox2.Text = item1.totalMin.ToString();
                textBox3.Text = item1.totalSMS.ToString();
                textBox4.Text = item1.totalGb.ToString();
                textBox5.Text = item1.totalCost.ToString();

                if (compareStorage.Items.Count > 1)
                {
                    compareTarif item2 = compareStorage.Items[1];
                    textBox6.Text = item2.tarifName.ToString();
                    textBox7.Text = item2.totalMin.ToString();
                    textBox8.Text = item2.totalSMS.ToString();
                    textBox9.Text = item2.totalGb.ToString();
                    textBox10.Text = item2.totalCost.ToString();
                    if (compareStorage.Items.Count > 2)
                    {
                        compareTarif item3 = compareStorage.Items[2];
                        textBox11.Text = item3.tarifName.ToString();
                        textBox12.Text = item3.totalMin.ToString();
                        textBox13.Text = item3.totalSMS.ToString();
                        textBox14.Text = item3.totalGb.ToString();
                        textBox15.Text = item3.totalCost.ToString();
                    }
                }
            }
        }

        private void HideFields()
        {
            textBox1.Visible = false;
            textBox2.Visible = false;
            textBox3.Visible = false;
            textBox4.Visible = false;
            textBox5.Visible = false;
            button2.Visible = false;
            button3.Visible = false;
            textBox6.Visible = false;
            textBox7.Visible = false;
            textBox8.Visible = false;
            textBox9.Visible = false;
            textBox10.Visible = false;
            button4.Visible = false;
            button5.Visible = false;
            textBox11.Visible = false;
            textBox12.Visible = false;
            textBox13.Visible = false;
            textBox14.Visible = false;
            textBox15.Visible = false;
            button6.Visible = false;
            button7.Visible = false;

            if (compareStorage.Items.Count > 0)
            {
                textBox1.Visible = true;
                textBox2.Visible = true;
                textBox3.Visible = true;
                textBox4.Visible = true;
                textBox5.Visible = true;
                button2.Visible = true;
                button3.Visible = true;
                if (compareStorage.Items.Count > 1)
                {
                    textBox6.Visible = true;
                    textBox7.Visible = true;
                    textBox8.Visible = true;
                    textBox9.Visible = true;
                    textBox10.Visible = true;
                    button4.Visible = true;
                    button5.Visible = true;
                    if (compareStorage.Items.Count > 2)
                    {
                        textBox11.Visible = true;
                        textBox12.Visible = true;
                        textBox13.Visible = true;
                        textBox14.Visible = true;
                        textBox15.Visible = true;
                        button6.Visible = true;
                        button7.Visible = true;
                    }
                }
            }
        }

        private void button8_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            var item = compareStorage.Items[0];
            AuthorizationForm authForm = new AuthorizationForm(0);
            DialogResult result = authForm.ShowDialog();
            if (result == DialogResult.OK)
            {
                this.Close();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            compareStorage.Items.RemoveAt(0);
            FillFields();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            compareStorage.Items.RemoveAt(1);
            FillFields();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            compareStorage.Items.RemoveAt(2);
            FillFields();
        }
    }
}
