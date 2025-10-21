using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace WindowsFormsApp5
{
    public partial class Form1 : Form
    {
        private ImageList imageList = new ImageList();
        private string[] filePaths;
        private int currentIndex = 0;

        public Form1()
        {
            InitializeComponent();
            imageList.ImageSize = new Size(320, 100);
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Выберите изображения";
                dialog.Filter = "Изображения|*.jpg;*.jpeg;*.png;*.bmp;*.gif";
                dialog.Multiselect = true;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    filePaths = dialog.FileNames;
                    foreach (string path in filePaths)
                    {
                        imageList.Images.Add(Image.FromFile(path));
                    }

                    ShowImage(0);
                }
                else
                {
                    MessageBox.Show("Файл не выбран!");
                    Close();
                }
            }
        }

        private void ShowImage(int index)
        {
            if (filePaths == null || filePaths.Length == 0) return;
            pictureBox1.Image = imageList.Images[index];
            lblFileName.Text = Path.GetFileName(filePaths[index]);
            UpdateButtons();
        }

        private void btnNext_Click(object sender, EventArgs e)
        {
            if (currentIndex < imageList.Images.Count - 1)
            {
                currentIndex++;
                ShowImage(currentIndex);
            }
        }

        private void btnPrev_Click(object sender, EventArgs e)
        {
            if (currentIndex > 0)
            {
                currentIndex--;
                ShowImage(currentIndex);
            }
        }

        private void UpdateButtons()
        {
            btnPrev.Enabled = currentIndex > 0;
            btnNext.Enabled = currentIndex < imageList.Images.Count - 1;
        }
    }
}
