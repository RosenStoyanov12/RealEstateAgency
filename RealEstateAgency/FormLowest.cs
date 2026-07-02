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
    public partial class FormLowest : Form
    {
        public FormLowest()
        {
            InitializeComponent();

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowHeadersVisible = false;
        }
        private void ShowProperty(Property property)
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = new List<Property> { property };

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dataGridView1.Columns.Count > 0)
            {
                dataGridView1.Columns["ReferenceNumber"].HeaderText = "Референтен номер";
                dataGridView1.Columns["District"].HeaderText = "Квартал";
                dataGridView1.Columns["Street"].HeaderText = "Улица";
                dataGridView1.Columns["Area"].HeaderText = "Площ";
                dataGridView1.Columns["Price"].HeaderText = "Цена";
                dataGridView1.Columns["Rooms"].HeaderText = "Брой стаи";
                dataGridView1.Columns["Status"].HeaderText = "Статус";
                dataGridView1.Columns["PricePerSquareMeter"].HeaderText = "Цена на кв. м";

                dataGridView1.Columns["Area"].DefaultCellStyle.Format = "0.00";
                dataGridView1.Columns["Price"].DefaultCellStyle.Format = "0.00";
                dataGridView1.Columns["PricePerSquareMeter"].DefaultCellStyle.Format = "0.00";
                if (dataGridView1.Columns["ImagePaths"] != null)
                {
                    dataGridView1.Columns["ImagePaths"].Visible = false;
                }
            }
        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormStart form = new FormStart();
            form.Show();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            FormAdd form = new FormAdd();
            form.Show();
            Hide();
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

        private void button8_Click(object sender, EventArgs e)
        {
            string referenceNumber = textBox1.Text.Trim().ToUpper();

            if (referenceNumber.Length != 6 ||
                !referenceNumber.All(char.IsLetterOrDigit))
            {
                MessageBox.Show(
                    "Референтният номер трябва да съдържа точно 6 букви или цифри.",
                    "Невалиден номер",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBox1.Focus();
                return;
            }

            Property foundProperty = PropertyData.Properties.FirstOrDefault(
                property => property.ReferenceNumber.Equals(
                    referenceNumber,
                    StringComparison.OrdinalIgnoreCase));

            if (foundProperty == null)
            {
                dataGridView1.DataSource = null;

                MessageBox.Show(
                    "Няма намерен имот с този референтен номер.",
                    "Няма резултат",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            ShowProperty(foundProperty);

        }

        private void FormLowest_Load(object sender, EventArgs e)
        {
            
        }

        private void label1_Click(object sender, EventArgs e)
        {
            
        }

        private void button9_Click(object sender, EventArgs e)
        {
            string referenceNumber = textBox1.Text.Trim().ToUpper();

            if (referenceNumber.Length != 6 ||
                !referenceNumber.All(char.IsLetterOrDigit))
            {
                MessageBox.Show(
                    "Референтният номер трябва да съдържа точно 6 букви или цифри.",
                    "Невалиден номер",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                textBox1.Focus();
                return;
            }

            Property foundProperty = PropertyData.Properties.FirstOrDefault(
                property => property.ReferenceNumber.Equals(
                    referenceNumber,
                    StringComparison.OrdinalIgnoreCase));

            if (foundProperty == null)
            {
                MessageBox.Show(
                    "Няма намерен имот с този референтен номер.",
                    "Няма резултат",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Сигурни ли сте, че искате да премахнете имот " +
                foundProperty.ReferenceNumber + "?",
                "Потвърждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result != DialogResult.Yes)
            {
                return;
            }

            PropertyData.Properties.Remove(foundProperty);

            dataGridView1.DataSource = null;
            textBox1.Clear();
            textBox1.Focus();

            MessageBox.Show(
                "Имотът беше премахнат успешно.",
                "Премахване",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void dataGridView1_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
            {
                return;
            }

            Property selectedProperty =
                dataGridView1.Rows[e.RowIndex].DataBoundItem as Property;

            if (selectedProperty == null)
            {
                return;
            }

            FormPropertyDetails form =
                new FormPropertyDetails(selectedProperty);

            form.ShowDialog();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
