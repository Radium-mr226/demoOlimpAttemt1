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
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            FillFields();
        }

        private void FillFields()
        {
            var t1 = Program.context.tarif.First(p => p.id_tarif == 1);
            var t2 = Program.context.tarif.First(p => p.id_tarif == 2);
            var t3 = Program.context.tarif.First(p => p.id_tarif == 3);

            textBox1.Text = t1.min_quan.ToString();
            textBox2.Text = t1.sms_quan.ToString();
            textBox3.Text = t1.gb_quan.ToString();
            textBox4.Text = Program.context.additional_min.First(p => p.id_add_min == t1.add_min_id).add_min_cost.ToString();
            textBox5.Text = Program.context.additional_sms.First(p => p.id_add_sms == t1.add_sms_id).add_sms_cost.ToString();
            textBox6.Text = Program.context.additional_gb.First(p => p.id_add_gb == t1.add_gb_id).add_gb_cost.ToString();
            textBox7.Text = t1.cost.ToString();

            textBox8.Text = t2.min_quan.ToString();
            textBox9.Text = t2.sms_quan.ToString();
            textBox10.Text = t2.gb_quan.ToString();
            textBox11.Text = Program.context.additional_min.First(p => p.id_add_min == t2.add_min_id).add_min_cost.ToString();
            textBox12.Text = Program.context.additional_sms.First(p=> p.id_add_sms == t2.add_sms_id).add_sms_cost.ToString() ;
            textBox13.Text = Program.context.additional_gb.First(p => p.id_add_gb == t2.add_gb_id).add_gb_cost.ToString();
            textBox14.Text = t2.cost.ToString();

            textBox15.Text = t3.min_quan.ToString() ;
            textBox16.Text = t3.sms_quan.ToString();
            textBox17.Text = t3.gb_quan.ToString();
            textBox18.Text = Program.context.additional_min.First(p => p.id_add_min == t3.add_min_id).add_min_cost.ToString();
            textBox19.Text = Program.context.additional_sms.First(p => p.id_add_sms == t3.add_sms_id).add_sms_cost.ToString();
            textBox20.Text = Program.context.additional_gb.First(p => p.id_add_gb == t3.add_gb_id).add_gb_cost.ToString();
            textBox21.Text = t3.cost.ToString();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            CalcForm calcForm = new CalcForm();
            calcForm.ShowDialog();
        }
    }
}
