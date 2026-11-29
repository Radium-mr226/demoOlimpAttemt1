using demoOlimpAttemt1.models;
using demoOlimpAttemt1.userClasses;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace demoOlimpAttemt1.forms
{
    public partial class AuthorizationForm : Form
    {
        private int ItemId { get; set; }
        public AuthorizationForm(int itemId)
        {
            InitializeComponent();
            ItemId = itemId;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            RegistrationForm registrationForm = new RegistrationForm();
            registrationForm.ShowDialog();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (textBox1 != null && textBox2 != null)
            {
                MessageBox.Show($"Вы успешно оформили контракт на тариф {compareStorage.Items[ItemId].tarifName} с суммой {compareStorage.Items[ItemId].totalCost}");
                var user = Program.context.users.FirstOrDefault(p=> p.login == textBox1.Text && p.password == textBox2.Text);
                if (user != null)
                {
                    var item = compareStorage.Items[ItemId];
                    var order =new contracts
                    {
                        user_id = item.idTarif,
                        tarif_id = user.id_user,
                        phone_number = user.phone_number,
                        contract_date = DateTime.Today,
                        total_cost = item.totalCost,
                        extra_min = item.extraMin,
                        extra_gb = item.extraGb,
                        extra_sms = item.extraSMS
                    };
                    Program.context.contracts.Add(order);
                    Program.context.SaveChanges();

                    var values = new Dictionary<string, string>
                    {
                        ["contract_id"] = order.id_contract.ToString(),
                        ["contract_date"] = order.contract_date.ToString("dd.mm.yyyy"),
                        ["s_name"] = user.s_name,
                        ["name"] = user.name,
                        ["l_name"] = user.l_name,
                        ["birthday"] = user.birthday.ToString("dd.mm.yyyy"),
                        ["pas_given_by"] = user.passport_given_by,
                        ["pas_given_date"] = user.passport_given_date.ToString("dd.mm.yyyy"),
                        ["address"] = user.address,
                        ["pas_seria"] = user.passport_seria,
                        ["pas_num"] = user.passport_number,
                        ["phone_number"] = user.phone_number,
                        ["tarif_name"] = item.tarifName,
                        ["tarif_min"] = item.totalMin.ToString(),
                        ["tarif_sms"] = item.totalSMS.ToString(),
                        ["tarif_gb"] = item.totalGb.ToString(),
                        ["total_cost"] = item.totalCost.ToString(),
                        ["extra_min"] = item.extraMin.ToString(),
                        ["extra_sms"] = item.extraSMS.ToString(),
                        ["extra_gb"] = item.extraGb.ToString()
                    };

                    using (var dlg = new SaveFileDialog { Filter = "Документ Word|*.docx", FileName = $"Договор_{order.id_contract}.doxc"})
                    {
                        if ( dlg.ShowDialog() == DialogResult.OK)
                        {
                            string template = Path.Combine(Application.StartupPath, "contractTemplate.docx");
                            ContractGenerator.Create(template, dlg.FileName, values);
                            MessageBox.Show($"Договор успешно создан по пути {dlg.FileName}");  
                        }
                    }

                    DialogResult = DialogResult.OK;
                    this.Close();
                }
                else
                {
                    MessageBox.Show("Неверный логин или пароль");
                }

            }
            else
            {
                MessageBox.Show("Введите логин и пароль");
            }
        }
    }
}
