using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using System.Globalization;

namespace RealEstateAgency
{
    public partial class FormStart : Form
    {
        public FormStart()
        {
            InitializeComponent();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            Application.Exit();
        
        }

        private void button1_Click(object sender, EventArgs e)
        {
            
        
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
            FormSort form = new FormSort();
            form.Show();
            this.Hide();
        }

        private void FormStart_Load(object sender, EventArgs e)
        {

        }

        private void button8_Click(object sender, EventArgs e)
        {

            using (StreamWriter writer = new StreamWriter("properties.txt"))
            {
                foreach (Property property in PropertyData.Properties)
                {
                    writer.WriteLine(
                        property.ReferenceNumber + ";" +
                        property.District + ";" +
                        property.Street + ";" +
                        property.Area.ToString(CultureInfo.InvariantCulture) + ";" +
                        property.Price.ToString(CultureInfo.InvariantCulture) + ";" +
                        property.Rooms + ";" +
                        property.Status + ";" +
                        string.Join("|", property.ImagePaths));
                }
            }

            MessageBox.Show(
                "Данните бяха записани успешно.",
                "Запис",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        private void button9_Click(object sender, EventArgs e)
        {
            if (!File.Exists("properties.txt"))
            {
                MessageBox.Show(
                    "Файлът не съществува.",
                    "Грешка",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            PropertyData.Properties.Clear();

            foreach (string line in File.ReadAllLines("properties.txt"))
            {
                string[] data = line.Split(';');

                Property property = new Property();

                property.ReferenceNumber = data[0];
                property.District = data[1];
                property.Street = data[2];
                property.Area = decimal.Parse(data[3], CultureInfo.InvariantCulture);
                property.Price = decimal.Parse(data[4], CultureInfo.InvariantCulture);
                property.Rooms = int.Parse(data[5]);
                property.Status = data[6];
                if (data.Length > 7 && !string.IsNullOrWhiteSpace(data[7]))
                {
                    property.ImagePaths = data[7].Split('|').ToList();
                }
                PropertyData.Properties.Add(property);
            }

            MessageBox.Show(
                "Данните бяха заредени успешно.",
                "Зареждане",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
    }
}
