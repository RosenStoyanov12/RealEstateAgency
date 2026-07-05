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

namespace RealEstateAgency
{
    public partial class FormPropertyDetails : Form
    {
        private readonly Property selectedProperty;
        private int currentImageIndex;
        public FormPropertyDetails(Property property)
        {
            
            InitializeComponent();

                selectedProperty = property;
                currentImageIndex = 0;

            lblReference.Text = selectedProperty.ReferenceNumber;
            lblDistrict.Text = selectedProperty.District;
            lblStreet.Text = selectedProperty.Street;
            lblArea.Text = selectedProperty.Area.ToString("0.00") + " кв. м";
            lblPrice.Text = selectedProperty.Price.ToString("0.00") + " лв.";
            lblRooms.Text = selectedProperty.Rooms.ToString();
            lblStatus.Text = selectedProperty.Status;

            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;

            ShowCurrentImage();
        }

        private void ShowCurrentImage()
        {
            if (pictureBox1.Image != null)
            {
                pictureBox1.Image.Dispose();
                pictureBox1.Image = null;
            }

            if (selectedProperty.ImagePaths == null ||
                selectedProperty.ImagePaths.Count == 0)
            {
                labelImage.Text = "Няма снимки";
                buttonPrevious.Enabled = false;
                buttonNext.Enabled = false;
                return;
            }

            if (currentImageIndex < 0)
            {
                currentImageIndex = selectedProperty.ImagePaths.Count - 1;
            }

            if (currentImageIndex >= selectedProperty.ImagePaths.Count)
            {
                currentImageIndex = 0;
            }

            string imagePath = selectedProperty.ImagePaths[currentImageIndex];

            if (File.Exists(imagePath))
            {
                using (Image sourceImage = Image.FromFile(imagePath))
                {
                    pictureBox1.Image = new Bitmap(sourceImage);
                }
            }
            else
            {
                pictureBox1.Image = null;
            }

            labelImage.Text =
                (currentImageIndex + 1) + " / " +
                selectedProperty.ImagePaths.Count;

            buttonPrevious.Enabled = selectedProperty.ImagePaths.Count > 1;
            buttonNext.Enabled = selectedProperty.ImagePaths.Count > 1;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void button2_Click(object sender, EventArgs e)
        {
            currentImageIndex++;
            ShowCurrentImage();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label12_Click(object sender, EventArgs e)
        {

        }

        private void FormPropertyDetails_Load(object sender, EventArgs e)
        {

        }

        private void buttonClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void buttonPrevious_Click(object sender, EventArgs e)
        {
            currentImageIndex--;
            ShowCurrentImage();
        }
    }
}
