using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using Timer = System.Windows.Forms.Timer;

namespace AcademicoDiplom.views.noRole
{
    public partial class noRoleMainForm : Form
    {
        private Bitmap originalImage;
        private Bitmap grayImage;
        private Bitmap originalImage2;
        private Bitmap grayImage2;
        private float opacity = 0f;
        private bool isMouseOver = false;
        private Timer timer1 = new Timer();
        private Timer timer2 = new Timer();

        private Label loginLabel = new Label();
        public noRoleMainForm()
        {
            InitializeComponent();

            originalImage = new Bitmap(pictureBox1.Image);
            grayImage = MakeGrayscale(originalImage);
            originalImage2 = new Bitmap(pictureBox2.Image);
            grayImage2 = MakeGrayscale(originalImage2);

            pictureBox1.Image = BlendImages(originalImage, grayImage, opacity);
            pictureBox2.Image = BlendImages(originalImage2, grayImage2, opacity);

            timer1.Interval = 30; // интервал таймера в миллисекундах
            timer1.Tick += Timer1_Tick;
            timer2.Interval = 30; // интервал таймера в миллисекундах
            timer2.Tick += Timer2_Tick;
            pictureBox1.Image = grayImage;
            pictureBox2.Image = grayImage2;
        }
        public string TextBoxValue
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }
        public string TextBoxValue1
        {
            get { return loginLabel.Text; }
            set { loginLabel.Text = value; }
        }


        private void panel1_Click(object sender, EventArgs e)
        {
            //iam teacher!

            imTeacher a = new imTeacher();
            a.TextBoxValueTeacher = loginLabel.Text;
            a.Show();
            this.Hide();
        }

        private void panel2_Click(object sender, EventArgs e)
        {
            //iam student!

            imStudent a = new imStudent();
            a.TextBoxValueStudent = loginLabel.Text; // Передача значения из textBox1 на Form1 в textBox2 на Form2
            a.Show();
            this.Hide();
        }

        private void noRoleMainForm_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }
        private void Timer1_Tick(object sender, EventArgs e)
        {
            if (isMouseOver && opacity < 1f)
            {
                opacity += 0.05f; // увеличиваем прозрачность
            }
            else if (!isMouseOver && opacity > 0f)
            {
                opacity -= 0.05f; // уменьшаем прозрачность
            }
            else
            {
                timer1.Stop();
            }

            pictureBox1.Image = BlendImages(originalImage, grayImage, opacity);
        }

        private void Timer2_Tick(object sender, EventArgs e)
        {
            if (isMouseOver && opacity < 1f)
            {
                opacity += 0.05f; // увеличиваем прозрачность
            }
            else if (!isMouseOver && opacity > 0f)
            {
                opacity -= 0.05f; // уменьшаем прозрачность
            }
            else
            {
                timer2.Stop();
            }

            pictureBox2.Image = BlendImages(originalImage2, grayImage2, opacity);
        }
        private Bitmap MakeGrayscale(Bitmap original)
        {
            Bitmap newBitmap = new Bitmap(original.Width, original.Height);
            for (int y = 0; y < original.Height; y++)
            {
                for (int x = 0; x < original.Width; x++)
                {
                    Color originalColor = original.GetPixel(x, y);
                    int grayScale = (int)((originalColor.R * 0.3) + (originalColor.G * 0.59) + (originalColor.B * 0.11));
                    Color grayColor = Color.FromArgb(grayScale, grayScale, grayScale);
                    newBitmap.SetPixel(x, y, grayColor);
                }
            }
            return newBitmap;
        }

        private Bitmap BlendImages(Bitmap colorImage, Bitmap grayImage, float opacity)
        {
            Bitmap blendedImage = new Bitmap(colorImage.Width, colorImage.Height);
            using (Graphics g = Graphics.FromImage(blendedImage))
            {
                ColorMatrix colorMatrix = new ColorMatrix();
                colorMatrix.Matrix33 = opacity; // прозрачность цветного изображения

                ImageAttributes attributes = new ImageAttributes();
                attributes.SetColorMatrix(colorMatrix, ColorMatrixFlag.Default, ColorAdjustType.Bitmap);

                g.DrawImage(grayImage, new Rectangle(0, 0, blendedImage.Width, blendedImage.Height));

                g.DrawImage(colorImage, new Rectangle(0, 0, blendedImage.Width, blendedImage.Height), 0, 0, colorImage.Width, colorImage.Height, GraphicsUnit.Pixel, attributes);
            }
            return blendedImage;
        }
        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            isMouseOver = true;
            timer1.Start();
        }

        private void pictureBox1_MouseLeave(object sender, EventArgs e)
        {

            isMouseOver = false;
            timer1.Start();
        }

        private void pictureBox2_MouseEnter(object sender, EventArgs e)
        {
            isMouseOver = true;
            timer2.Start();
        }

        private void pictureBox2_MouseLeave(object sender, EventArgs e)
        {
            isMouseOver = false;
            timer2.Start();
        }
    }
}
