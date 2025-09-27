using System;
using System.Windows.Forms;

namespace potentiometr
{
    public partial class Form1 : Form
    {
        private RaceTrackControl raceTrackControl;


        public Form1()
        {
            InitializeComponent();
            raceTrackControl = new RaceTrackControl
            {
                Dock = DockStyle.Fill
            };
            potentiometerControl1.ValueChanged += (s, ev) =>
            {
                raceTrackControl1.Speeds[0] = potentiometerControl1.Value / 10f;
            };

            potentiometerControl2.ValueChanged += (s, ev) =>
            {
                raceTrackControl1.Speeds[1] = potentiometerControl2.Value / 10f;
            };

            potentiometerControl3.ValueChanged += (s, ev) =>
            {
                raceTrackControl1.Speeds[2] = potentiometerControl3.Value / 10f;
            };
  
        }

        private void potentiometerControl1_Load(object sender, EventArgs e)
        {

        }

        private void potentiometerControl2_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
        private void potentiometerControl1_ValueChanged(object sender, EventArgs e)
        {
            raceTrackControl1.Speeds[0] = potentiometerControl1.Value; // Скорость первой машинки
        }

        private void potentiometerControl2_ValueChanged(object sender, EventArgs e)
        {
            raceTrackControl1.Speeds[1] = potentiometerControl2.Value; // Скорость второй машинки
        }

        private void potentiometerControl3_ValueChanged(object sender, EventArgs e)
        {
            raceTrackControl1.Speeds[2] = potentiometerControl3.Value; // Скорость третьей машинки
        }

        private void potentiometerControl1_Load_1(object sender, EventArgs e)
        {

        }

        private void raceTrackControl1_Load(object sender, EventArgs e)
        {

        }

        private void raceTrackControl1_Load_1(object sender, EventArgs e)
        {

        }

        private void potentiometerControl3_Load(object sender, EventArgs e)
        {

        }
    }
}
