using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RealEstateAgency
{
    public partial class FormAdd : Form
    {
        public FormAdd()
        {
            InitializeComponent();

            numericUpDown1.DecimalPlaces = 2;
            numericUpDown1.Minimum = 0;
            numericUpDown1.Maximum = 10000;

            numericUpDown2.DecimalPlaces = 2;
            numericUpDown2.Minimum = 0;
            numericUpDown2.Maximum = 10000000;
            numericUpDown2.ThousandsSeparator = true;

            numericUpDown3.Minimum = 0;
            numericUpDown3.Maximum = 20;

            if (comboBox1.Items.Count > 0)
            {
                comboBox1.SelectedIndex = 0;
            }

            if (comboBox2.Items.Count > 0)
            {
                comboBox2.SelectedIndex = 0;
            }
        }

        private void FormAdd_Load(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormStart form = new FormStart();
            form.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormAll form = new FormAll();
            form.Show();
            this.Hide();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            FormSearch form = new FormSearch();
            form.Show();
            this.Hide();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            FormLowest form = new FormLowest();
            form.Show();
            this.Hide();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            FormSort form = new FormSort();
            form.Show();
            this.Hide();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            string referenceNumber = textBox1.Text.Trim().ToUpper();
            string street = textBox2.Text.Trim();

            if (PropertyData.Properties.Count >= 50)
            {
                MessageBox.Show(
                    "Достигнат е максималният брой от 50 имота.",
                    "Няма свободно място",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (referenceNumber.Length != 6 ||
                !referenceNumber.All(char.IsLetterOrDigit))
            {
                MessageBox.Show(
                    "Референтният номер трябва да съдържа точно 6 букви или цифри.",
                    "Невалиден референтен номер",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBox1.Focus();
                return;
            }

            if (PropertyData.Properties.Any(
    item => item.ReferenceNumber.Equals(
                    referenceNumber,
                    StringComparison.OrdinalIgnoreCase)))
            {
                MessageBox.Show(
                    "Вече съществува имот с този референтен номер.",
                    "Дублиран референтен номер",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBox1.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(street))
            {
                MessageBox.Show(
                    "Въведете улица.",
                    "Липсваща улица",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBox2.Focus();
                return;
            }

            if (numericUpDown1.Value <= 0)
            {
                MessageBox.Show(
                    "Площта трябва да бъде по-голяма от 0.",
                    "Невалидна площ",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                numericUpDown1.Focus();
                return;
            }

            if (numericUpDown2.Value <= 0)
            {
                MessageBox.Show(
                    "Цената трябва да бъде по-голяма от 0.",
                    "Невалидна цена",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                numericUpDown2.Focus();
                return;
            }

            if (numericUpDown3.Value <= 0)
            {
                MessageBox.Show(
                    "Броят стаи трябва да бъде по-голям от 0.",
                    "Невалиден брой стаи",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                numericUpDown3.Focus();
                return;
            }

            Property newProperty = new Property
            {
                ReferenceNumber = referenceNumber,
                District = comboBox1.Text,
                Street = street,
                Area = numericUpDown1.Value,
                Price = numericUpDown2.Value,
                Rooms = (int)numericUpDown3.Value,
                Status = comboBox2.Text
            };

            PropertyData.Properties.Add(newProperty);

            MessageBox.Show(
                "Имотът беше добавен успешно.",
                "Успешно добавяне",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            ClearFields();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            ClearFields();
        }

        private void ClearFields()
        {
            textBox1.Clear();
            textBox2.Clear();

            comboBox1.SelectedIndex = 0;
            comboBox2.SelectedIndex = 0;

            numericUpDown1.Value = 0;
            numericUpDown2.Value = 0;
            numericUpDown3.Value = 0;

            textBox1.Focus();
        }
    }
}
