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

    public partial class FormSort : Form
    {

        public FormSort()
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

        private void ShowSortedProperties()
        {
            dataGridView1.DataSource = null;
            dataGridView1.DataSource = PropertyData.Properties;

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

        }

        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            if (PropertyData.Properties.Count == 0)
            {
                MessageBox.Show(
                    "Няма въведени имоти.",
                    "Няма данни",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            PropertyData.Properties.Sort((x, y) => x.Area.CompareTo(y.Area));

            ShowSortedProperties();

            
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (PropertyData.Properties.Count == 0)
            {
                MessageBox.Show(
                    "Няма въведени имоти.",
                    "Няма данни",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            PropertyData.Properties.Sort((x, y) => y.Area.CompareTo(x.Area));

            ShowSortedProperties();

            
        }

        private void button10_Click(object sender, EventArgs e)
        {
            if (PropertyData.Properties.Count == 0)
            {
                MessageBox.Show(
                    "Няма въведени имоти.",
                    "Няма данни",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            PropertyData.Properties.Sort((x, y) => x.Price.CompareTo(y.Price));

            ShowSortedProperties();

            
        }

        private void button11_Click(object sender, EventArgs e)
        {
            if (PropertyData.Properties.Count == 0)
            {
                MessageBox.Show(
                    "Няма въведени имоти.",
                    "Няма данни",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                return;
            }

            PropertyData.Properties.Sort((x, y) => y.Price.CompareTo(x.Price));

            ShowSortedProperties();

            
        }

        private void FormSort_Load(object sender, EventArgs e)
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
