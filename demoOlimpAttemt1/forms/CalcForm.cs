using demoOlimpAttemt1.models;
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
    public partial class CalcForm : Form
    {
        private decimal _sum = 0;
        public CalcForm()
        {
            InitializeComponent();
            var tarifList = Program.context.tarif.ToList();
            tarifList.Insert(0, new models.tarif { id_tarif = 0, tarif_name = "Выберите тариф" });

            comboBox1.DisplayMember = "tarif_name";
            comboBox1.ValueMember = "id_tarif";
            comboBox1.DataSource = tarifList;
            comboBox1.SelectedIndex = 0;

            
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
            numericUpDown3.Value = 0;
            _sum = 0;
            if (comboBox1.SelectedIndex != 0)
            {
                int i = (int)comboBox1.SelectedValue;
                var tarif = Program.context.tarif.First(p => p.id_tarif == (int)comboBox1.SelectedValue);

                textBox1.Text = tarif.min_quan.ToString();
                textBox2.Text = tarif.sms_quan.ToString();
                textBox3.Text = tarif.gb_quan.ToString();

                textBox4.Text = CalcSum().ToString();
            }
        }

        private decimal CalcSum()
        {
            _sum = 0;
           
            var t = Program.context.tarif.First(p => p.id_tarif == (int)comboBox1.SelectedValue);
            var minCost = Program.context.additional_min.First(p => p.id_add_min == t.add_min_id).add_min_cost;
            var smsCost = Program.context.additional_sms.First(p => p.id_add_sms == t.add_sms_id).add_sms_cost;
            var gbCost  = Program.context.additional_gb.First(p => p.id_add_gb == t.add_gb_id).add_gb_cost;

            if (numericUpDown1.Value > 0)
                _sum += minCost * numericUpDown1.Value;
            if (numericUpDown2.Value > 0)
                _sum += smsCost * numericUpDown2.Value;
            if (numericUpDown3.Value > 0)
                _sum += gbCost * numericUpDown3.Value;
            
            return _sum+ t.cost;
        }

        private void numericUpDown3_ValueChanged(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex != 0)
            {
                _sum = 0;
                textBox4.Text = CalcSum().ToString();
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBox1.SelectedIndex != 0)
            {
                compareStorage.Items.RemoveAll(p => p.idTarif == (int)comboBox1.SelectedValue);
                compareStorage.Items.Add(BuildItem());
            }
        }

        private compareTarif BuildItem()
        {
            var t = Program.context.tarif.First(p => p.id_tarif == (int)comboBox1.SelectedValue);
            var eMin = Program.context.additional_min.First(p => p.id_add_min == t.add_min_id).add_min_quan;
            var eSms = Program.context.additional_sms.First(p => p.id_add_sms == t.add_sms_id).add_sms_quan;
            var eGb = Program.context.additional_gb.First(p => p.id_add_gb == t.add_gb_id).add_gb_quan;
            var totalCost = CalcSum();
            var totalMin = eMin + t.min_quan;
            var totalSms = eSms + t.sms_quan;
            var totalGb = eGb + t.gb_quan;

            return new compareTarif
            {
                idTarif = t.id_tarif,
                tarifName = t.tarif_name,
                extraMin = eMin,
                extraSMS = eSms,
                extraGb = eGb,
                totalCost = totalCost,
                totalMin = totalMin,
                totalSMS = totalSms,
                totalGb = totalGb
            };
        }

        private void button2_Click(object sender, EventArgs e)
        {
            CompareForm compareForm = new CompareForm();
            compareForm.ShowDialog();
        }
    }
}
