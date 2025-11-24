using System;
using System.Collections.Generic;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AcademicoDiplom.views.student
{
    public class PerformancePanel : Panel
    {
        private double score;

        public double Score
        {
            get { return score; }
            set { score = value; Invalidate(); } // Обновление при изменении оценки
        }

        public PerformancePanel()
        {
            this.DoubleBuffered = true; // Включение двойной буферизации для предотвращения мерцания
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            DrawPerformanceCircle(e.Graphics, score);
        }

        private void DrawPerformanceCircle(Graphics g, double score)
        {
            int diameter = Math.Min(this.ClientSize.Width, this.ClientSize.Height) - 20;
            int x = (this.ClientSize.Width - diameter) / 2;
            int y = (this.ClientSize.Height - diameter) / 2;

            // Draw the background circle
            g.DrawEllipse(new Pen(Color.Gray, 10), x, y, diameter, diameter);

            // Calculate the sweep angle based on the score
            float sweepAngle = (float)(360 * (score / 100));

            // Determine the color based on the score
            Color fillColor;
            if (score >= 90)
            {
                fillColor = Color.DarkCyan;
            }
            else if (score >= 70)
            {
                fillColor = Color.Green;
            }
            else if (score >= 50)
            {
                fillColor = Color.Yellow;
            }
            else
            {
                fillColor = Color.Red;
            }

            // Draw the filled arc (outline)
            using (Pen pen = new Pen(fillColor, 10))
            {
                g.DrawArc(pen, x, y, diameter, diameter, -90, sweepAngle);
            }

            // Draw the score text in the center
            string scoreText = $"{score:F1}";
            Font font = new Font("Segoe UI", 22, FontStyle.Regular);
            SizeF textSize = g.MeasureString(scoreText, font);
            PointF textLocation = new PointF(
                x + (diameter - textSize.Width) / 2,
                y + (diameter - textSize.Height) / 2);
            g.DrawString(scoreText, font, Brushes.Black, textLocation);
        }

    }
}
