using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace potentiometr
{
    public partial class PotentiometerControl : UserControl
    {
        public event EventHandler ValueChanged;

        private Potentiometer potentiometer;
        private double currentAngle = 0;
        private Label valueLabel;

        public PotentiometerControl()
        {
            InitializeComponent();
            potentiometer = new Potentiometer();
            this.DoubleBuffered = true;

            // Создаем и настраиваем метку для отображения значения
            valueLabel = new Label
            {
                Location = new Point(Width / 2 - 25, Height - 30),
                Size = new Size(50, 20),
                TextAlign = ContentAlignment.MiddleCenter,
                Font = new Font("Arial", 10, FontStyle.Bold),
                ForeColor = Color.Black
            };
            Controls.Add(valueLabel);
            UpdateValueLabel();
        }

        [Browsable(true), Description("Минимальное значение")]
        public int MinValue
        {
            get => potentiometer.MinValue;
            set
            {
                potentiometer.MinValue = value;
                Invalidate();
            }
        }

        [Browsable(true), Description("Максимальное значение")]
        public int MaxValue
        {
            get => potentiometer.MaxValue;
            set
            {
                potentiometer.MaxValue = value;
                Invalidate();
            }
        }

        [Browsable(true), Description("Текущее значение")]
        public int Value
        {
            get => potentiometer.Value;
            set
            {
                if (potentiometer.Value != value) // Проверяем, изменилось ли значение
                {
                    potentiometer.Value = value;
                    currentAngle = potentiometer.CalculateAngleFromValue(value);
                    Invalidate();
                    UpdateValueLabel();

                    // Вызываем событие ValueChanged
                    ValueChanged?.Invoke(this, EventArgs.Empty);
                }
            }
        }

        private void UpdateValueLabel()
        {
            valueLabel.Text = potentiometer.Value.ToString();
            valueLabel.Location = new Point(
                (Width - valueLabel.Width) / 2,
                Height / 2 // Слегка смещаем вверх от центра круга
            );
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            Graphics g = e.Graphics;
            g.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

            // Рисуем шкалу с угловыми значениями
            DrawScale(g);

            // Рисуем ручку
            DrawKnob(g);

            UpdateValueLabel();
        }

        private void DrawScale(Graphics g)
        {
            var center = new PointF(Width / 2, Height / 2);
            var radius = Math.Min(Width, Height) / 2 - 25;
            int numTicks = 10; // Количество черточек

            // Расчёт углового шага
            double angleStep = 300.0 / numTicks; // 300 градусов - полный диапазон поворота

            // Расчёт шага значений
            double valueStep = (potentiometer.MaxValue - potentiometer.MinValue) / (double)numTicks;

            for (int i = 0; i <= numTicks; i++)
            {
                // Угол текущей черточки
                double angle = -150 + i * angleStep;

                // Начало и конец линии черточки
                var start = PointOnCircle(center, radius - 10, angle);
                var end = PointOnCircle(center, radius, angle);
                g.DrawLine(Pens.Black, start, end);

                // Значение для текущей черточки
                double valueAtTick = potentiometer.MinValue + i * valueStep;
                string valueText = valueAtTick.ToString("F0");

                // Расположение текста
                var textPoint = PointOnCircle(center, radius + 15, angle);
                g.DrawString(valueText, Font, Brushes.Black, textPoint.X - 10, textPoint.Y - 5);
            }
        }

        private void DrawKnob(Graphics g)
        {
            var center = new PointF(Width / 2, Height / 2);
            var radius = Math.Min(Width, Height) / 3;
            g.FillEllipse(Brushes.Gray, center.X - radius, center.Y - radius, radius * 2, radius * 2);

            // Рисуем указатель
            var pointerEnd = PointOnCircle(center, radius - 5, -150 + currentAngle);
            g.DrawLine(new Pen(Color.Red, 2), center, pointerEnd);
        }

        private PointF PointOnCircle(PointF center, double radius, double angleDegrees)
        {
            double angleRadians = angleDegrees * Math.PI / 180.0;
            return new PointF(
                center.X + (float)(radius * Math.Cos(angleRadians)),
                center.Y + (float)(radius * Math.Sin(angleRadians))
            );
        }
        private bool IsPointInsideCircle(Point point)
        {
            var center = new PointF(Width / 2, Height / 2);
            var radius = Math.Min(Width, Height) / 2 - 25;
            double distance = Math.Sqrt(Math.Pow(point.X - center.X, 2) + Math.Pow(point.Y - center.Y, 2));
            return distance <= radius;
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && IsPointInsideCircle(e.Location))
            {
                UpdateAngle(e.Location);
            }
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);
            if (e.Button == MouseButtons.Left && IsPointInsideCircle(e.Location))
            {
                UpdateAngle(e.Location);
            }
        }

        private void UpdateAngle(Point location)
        {
            var center = new PointF(Width / 2, Height / 2);
            var dx = location.X - center.X;
            var dy = location.Y - center.Y;
            var angle = Math.Atan2(dy, dx) * 180.0 / Math.PI + 150; // Приводим к диапазону 0-300
            currentAngle = Math.Max(0, Math.Min(300, angle));
            Value = potentiometer.CalculateValueFromAngle(currentAngle);
            Invalidate();
        }
        private void PotentiometerControl_Load(object sender, EventArgs e)
            {

            }
        }
    }
