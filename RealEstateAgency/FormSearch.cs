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
    public partial class FormSearch : Form
    {
        public FormSearch()
        {
            InitializeComponent();

            comboBox1.SelectedIndex = 0;

            dataGridView1.ReadOnly = true;
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToDeleteRows = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.MultiSelect = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.RowHeadersVisible = false;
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
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormAll form = new FormAll();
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

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {
            string selectedDistrict = comboBox1.Text;

            var results = PropertyData.Properties
                .Where(property => property.District == selectedDistrict)
                .ToList();

            dataGridView1.DataSource = null;
            dataGridView1.DataSource = results;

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

            if (results.Count == 0)
            {
                MessageBox.Show(
                    "Няма намерени имоти в избрания квартал.",
                    "Няма резултати",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        private void FormSearch_Load(object sender, EventArgs e)
        {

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
