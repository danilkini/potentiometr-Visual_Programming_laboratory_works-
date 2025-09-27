namespace potentiometr
{
    partial class Form1
    {
        /// <summary>
        /// Обязательная переменная конструктора.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Освободить все используемые ресурсы.
        /// </summary>
        /// <param name="disposing">истинно, если управляемый ресурс должен быть удален; иначе ложно.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Код, автоматически созданный конструктором форм Windows

        /// <summary>
        /// Требуемый метод для поддержки конструктора — не изменяйте 
        /// содержимое этого метода с помощью редактора кода.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.raceTrackControl1 = new potentiometr.RaceTrackControl();
            this.potentiometerControl3 = new potentiometr.PotentiometerControl();
            this.potentiometerControl2 = new potentiometr.PotentiometerControl();
            this.potentiometerControl1 = new potentiometr.PotentiometerControl();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(64, 319);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(183, 16);
            this.label1.TabIndex = 3;
            this.label1.Text = "Скорость Первой Машинки";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(381, 319);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(178, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "Скорость второй машинки";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(693, 319);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(184, 16);
            this.label3.TabIndex = 5;
            this.label3.Text = "Скорость третьей машинки";
            // 
            // raceTrackControl1
            // 
            this.raceTrackControl1.LapCounters = null;
            this.raceTrackControl1.Location = new System.Drawing.Point(194, 40);
            this.raceTrackControl1.Name = "raceTrackControl1";
            this.raceTrackControl1.Size = new System.Drawing.Size(570, 268);
            this.raceTrackControl1.Speeds = new float[] {
        0F,
        0F,
        0F};
            this.raceTrackControl1.TabIndex = 0;
            this.raceTrackControl1.Load += new System.EventHandler(this.raceTrackControl1_Load_1);
            // 
            // potentiometerControl3
            // 
            this.potentiometerControl3.Location = new System.Drawing.Point(647, 338);
            this.potentiometerControl3.MaxValue = 400;
            this.potentiometerControl3.MinValue = 20;
            this.potentiometerControl3.Name = "potentiometerControl3";
            this.potentiometerControl3.Size = new System.Drawing.Size(279, 190);
            this.potentiometerControl3.TabIndex = 2;
            this.potentiometerControl3.Value = 0;
            this.potentiometerControl3.Load += new System.EventHandler(this.potentiometerControl3_Load);
            // 
            // potentiometerControl2
            // 
            this.potentiometerControl2.Location = new System.Drawing.Point(362, 338);
            this.potentiometerControl2.MaxValue = 300;
            this.potentiometerControl2.MinValue = 0;
            this.potentiometerControl2.Name = "potentiometerControl2";
            this.potentiometerControl2.Size = new System.Drawing.Size(220, 189);
            this.potentiometerControl2.TabIndex = 1;
            this.potentiometerControl2.Value = 0;
            this.potentiometerControl2.Load += new System.EventHandler(this.potentiometerControl2_Load);
            // 
            // potentiometerControl1
            // 
            this.potentiometerControl1.Location = new System.Drawing.Point(43, 338);
            this.potentiometerControl1.MaxValue = 300;
            this.potentiometerControl1.MinValue = 0;
            this.potentiometerControl1.Name = "potentiometerControl1";
            this.potentiometerControl1.Size = new System.Drawing.Size(242, 189);
            this.potentiometerControl1.TabIndex = 0;
            this.potentiometerControl1.Value = 0;
            this.potentiometerControl1.Load += new System.EventHandler(this.potentiometerControl1_Load_1);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(938, 528);
            this.Controls.Add(this.raceTrackControl1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.potentiometerControl3);
            this.Controls.Add(this.potentiometerControl2);
            this.Controls.Add(this.potentiometerControl1);
            this.Name = "Form1";
            this.Text = "Form1";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private PotentiometerControl potentiometerControl1;
        private PotentiometerControl potentiometerControl2;
        private PotentiometerControl potentiometerControl3;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private RaceTrackControl raceTrackControl1;
    }
}

