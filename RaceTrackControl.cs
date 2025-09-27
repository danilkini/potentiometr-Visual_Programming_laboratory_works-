using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace potentiometr
{
    public partial class RaceTrackControl : UserControl
    {
        public double[] CarAngles; // Углы положения машинок
        private Timer timer = new Timer();
        private float[] speeds = { 1, 1, 1 }; // Скорости машинок
        private int[] laps = { 0, 0, 0 }; // Количество кругов для каждой машинки
        private BufferedGraphicsContext context;
        private BufferedGraphics buffer;
        public TextBox[] LapCounters { get; set; } // Привязанные текстовые поля для счёта кругов
        private int[] lapsCompleted; // Массив для хранения количества кругов
        private PointF finishLineStart; // Начало финишной линии
        private PointF finishLineEnd; // Конец финишной линии



        public float[] Speeds
        {
            get => speeds;
            set
            {
                if (value != null && value.Length == speeds.Length)
                {
                    speeds = value;
                }
            }
        }

        public RaceTrackControl()
        {
            InitializeComponent();
            Speeds = new float[3]; // Скорости машинок
            CarAngles = new double[3]; // Начальные углы машинок
            lapsCompleted = new int[CarAngles.Length]; // Инициализация массива кругов

            context = BufferedGraphicsManager.Current;

            // Создаем и запускаем таймер
            timer = new Timer { Interval = 16 }; // Интервал обновления (60 FPS)
            timer.Tick += (s, e) => UpdateCarPositions();
            timer.Start();

            // Настройка двойной буферизации
            context = BufferedGraphicsManager.Current;
            buffer = context.Allocate(this.CreateGraphics(), this.DisplayRectangle);
        }
        private void DrawFinishLine(Graphics g)
        {
            var center = new PointF(Width / 2, Height / 2);
            var outerRadius = Math.Min(Width, Height) / 2 - 20;
            var innerRadius = outerRadius - 40;

            // Задаём координаты финишной линии
            finishLineStart = PointOnCircle(center, innerRadius, 0);
            finishLineEnd = PointOnCircle(center, outerRadius, 0);

            // Рисуем финишную линию
            g.DrawLine(new Pen(Color.Red, 4), finishLineStart, finishLineEnd);
        }
        private bool IsCrossingFinishLine(PointF carPosition, double angle, int carIndex)
        {
            // Проверяем пересечение финишной линии на основе угла машинки
            if (angle >= 0 && angle < 1) // Машинка пересекла нулевой градус
            {
                lapsCompleted[carIndex]++;
                UpdateLapCounters(carIndex);
                return true;
            }
            return false;
        }

        private void UpdateLapCounters(int carIndex)
        {
            if (LapCounters != null && carIndex < LapCounters.Length)
            {
                LapCounters[carIndex].Text = $"Car {carIndex + 1}: {lapsCompleted[carIndex]}";
            }
        }

        private PointF PointOnCircle(PointF center, double radius, double angleDegrees)
        {
            double angleRadians = angleDegrees * Math.PI / 180.0;
            return new PointF(
                center.X + (float)(radius * Math.Cos(angleRadians)),
                center.Y + (float)(radius * Math.Sin(angleRadians))
            );
        }

        private void DrawTrack(Graphics g)
        {
            var center = new PointF(Width / 2, Height / 2);
            var outerRadius = Math.Min(Width, Height) / 2 - 20;
            var innerRadius = outerRadius - 40;

            // Рисуем внешнюю и внутреннюю окружности трассы
            g.DrawEllipse(new Pen(Color.Black, 4),
                center.X - outerRadius, center.Y - outerRadius,
                outerRadius * 2, outerRadius * 2);

            g.DrawEllipse(new Pen(Color.Gray, 4),
                center.X - innerRadius, center.Y - innerRadius,
                innerRadius * 2, innerRadius * 2);

            // Рисуем финишную линию
            using (var pen = new Pen(Color.Red, 4))
            {
                var start = PointOnCircle(center, innerRadius, 0);
                var end = PointOnCircle(center, outerRadius, 0);
                g.DrawLine(pen, start, end);
            }

            // Рисуем линии разделения полос
            for (int i = 0; i < 360; i += 10)
            {
                var start = PointOnCircle(center, (outerRadius + innerRadius) / 2, i);
                var end = PointOnCircle(center, (outerRadius + innerRadius) / 2, i + 5);
                g.DrawLine(new Pen(Color.White, 2), start, end);
            }
        }

        private void DrawCars(Graphics g)
        {
            var center = new PointF(Width / 2, Height / 2);
            var outerRadius = Math.Min(Width, Height) / 2 - 40; // Радиус для движения машинок

            Bitmap[] carImages =
            {
                new Bitmap(@"C:\Users\sifu\Desktop\VP_KD_PROGS\potentiometr\Images\first_auto.png"),
                new Bitmap(@"C:\Users\sifu\Desktop\VP_KD_PROGS\potentiometr\Images\Second_auto.png"),
                new Bitmap(@"C:\Users\sifu\Desktop\VP_KD_PROGS\potentiometr\Images\Third_auto.png")
            };

            for (int i = 0; i < Speeds.Length; i++)
            {
                double angle = CarAngles[i];
                var carCenter = PointOnCircle(center, outerRadius, angle);

                var rotationMatrix = new System.Drawing.Drawing2D.Matrix();
                rotationMatrix.RotateAt((float)angle - 90, carCenter);

                g.Transform = rotationMatrix;

                Bitmap carImage = carImages[i % carImages.Length];
                float carWidth = 50;
                float carHeight = carWidth * carImage.Height / carImage.Width;

                g.DrawImage(carImage, carCenter.X - carWidth / 2, carCenter.Y - carHeight / 2, carWidth, carHeight);
                g.ResetTransform();
            }

            foreach (var carImage in carImages)
            {
                carImage.Dispose();
            }
        }

        private void UpdateCarPositions()
        {
            var center = new PointF(Width / 2, Height / 2);
            var outerRadius = Math.Min(Width, Height) / 2 - 40;

            for (int i = 0; i < Speeds.Length; i++)
            {
                CarAngles[i] += Speeds[i] * (timer.Interval / 1000.0) * 20; ; // Увеличиваем угол в зависимости от скорости
                if (CarAngles[i] >= 360) CarAngles[i] -= 360;

                // Вычисляем позицию машинки
                var carPosition = PointOnCircle(center, outerRadius, CarAngles[i]);

                // Проверяем пересечение финишной линии
                IsCrossingFinishLine(carPosition, CarAngles[i], i);
            }

            // Перерисовка
            Graphics g = buffer.Graphics;
            g.Clear(Color.White);

            DrawTrack(g);
            DrawFinishLine(g);
            DrawCars(g);

            buffer.Render(this.CreateGraphics());
        }



        protected override void OnPaint(PaintEventArgs e)
        {
            if (buffer != null)
            {
                Graphics g = buffer.Graphics;
                g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
                g.Clear(Color.White);

                DrawTrack(g);
                DrawFinishLine(g);
                DrawCars(g);

                buffer.Render(e.Graphics);
            }
            else
            {
                base.OnPaint(e);
            }
        }

        protected override void OnResize(EventArgs e)
        {
            buffer?.Dispose();
            if (context != null)
            {
                buffer = context.Allocate(this.CreateGraphics(), this.DisplayRectangle);
            }

            base.OnResize(e);
        }

        private void RaceTrack_Load(object sender, EventArgs e) { }
    }
}



