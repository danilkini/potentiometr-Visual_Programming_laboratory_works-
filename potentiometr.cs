using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace potentiometr
{
    public class Potentiometer
    {
        private int minValue;
        private int maxValue;
        private int value;

        public Potentiometer(int minValue = 0, int maxValue = 300)
        {
            this.minValue = minValue;
            this.maxValue = maxValue;
            this.value = minValue;
        }

        [Browsable(true), Description("Минимальное значение")]
        public int MinValue
        {
            get => minValue;
            set
            {
                if (value < maxValue)
                    minValue = value;
            }
        }

        [Browsable(true), Description("Максимальное значение")]
        public int MaxValue
        {
            get => maxValue;
            set
            {
                if (value > minValue)
                    maxValue = value;
            }
        }

        [Browsable(true), Description("Текущее значение")]
        public int Value
        {
            get => value;
            set
            {
                if (value >= minValue && value <= maxValue)
                    this.value = value;
            }
        }

        public int CalculateValueFromAngle(double angle)
        {
            angle = Math.Max(0, Math.Min(300, angle)); // Ограничиваем диапазон углов
            return (int)((angle / 300.0) * (maxValue - minValue) + minValue);
        }

        public double CalculateAngleFromValue(int value)
        {
            value = Math.Max(minValue, Math.Min(maxValue, value)); // Ограничиваем значение
            return ((value - minValue) / (double)(maxValue - minValue)) * 300.0;
        }
    }
}
