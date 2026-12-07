using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace Practica3SCADA
{
    public partial class Ejercicio13 : Window
    {
        private DispatcherTimer timer_scada = new DispatcherTimer();
        private Random rnd = new Random();
        private DateTime horaArranque;

        private bool enMarcha = false;
        private double rpm = 0;
        private double temperatura = 24.0;
        private double corriente = 0;
        private double anguloCosphi = 0;

        public Ejercicio13()
        {
            InitializeComponent();
            ConfigurarEscalas();

            timer_scada.Interval = TimeSpan.FromMilliseconds(500);
            timer_scada.Tick += TimerScada_Tick;
            timer_scada.Start();
        }

        private void ConfigurarEscalas()
        {
            speedometer_1.value1.Content = "0";
            speedometer_1.value2.Content = "500";
            speedometer_1.value3.Content = "1000";
            speedometer_1.value4.Content = "1500";

            indicating_1.Headline.Text = "Temp.";
            indicating_1.Units.Text = "CELSIUS";
            indicating_1.value1.Content = "0";
            indicating_1.value2.Content = "25";
            indicating_1.value3.Content = "50";
            indicating_1.value4.Content = "75";
            indicating_1.value5.Content = "100";

            barra_corriente.min.Content = 0;
            barra_corriente.mid.Content = 10;
            barra_corriente.max.Content = 20;
        }

        private void BtnArrancar_Click(object sender, RoutedEventArgs e)
        {
            enMarcha = true;
            horaArranque = DateTime.Now;
            btn_arrancar.IsEnabled = false;
            btn_detener.IsEnabled = true;

            lbl_estado.Text = "EN MARCHA";
            led_estado.Fill = (Brush)new BrushConverter().ConvertFrom("#1DB954");
        }

        private void BtnDetener_Click(object sender, RoutedEventArgs e)
        {
            enMarcha = false;
            btn_arrancar.IsEnabled = true;
            btn_detener.IsEnabled = false;

            lbl_estado.Text = "DETENIDO";
            led_estado.Fill = (Brush)new BrushConverter().ConvertFrom("#E53935");
        }

        private void TimerScada_Tick(object sender, EventArgs e)
        {
            if (enMarcha)
            {
                TimeSpan activo = DateTime.Now - horaArranque;
                lbl_tiempo.Text = $"Tiempo activo: {activo:hh\\:mm\\:ss}";

                rpm = Math.Min(1450, rpm + 220) + rnd.Next(-12, 13);
                if (rpm < 0) rpm = 0;

                temperatura = Math.Min(68.0, temperatura + 0.6);
                corriente = 12.4 + (rnd.NextDouble() - 0.5) * 0.6;
                anguloCosphi = 38 + rnd.Next(-2, 3);
            }
            else
            {
                rpm = Math.Max(0, rpm - 260);
                temperatura = Math.Max(24.0, temperatura - 0.4);
                corriente = Math.Max(0, corriente - 2.5);
                anguloCosphi = Math.Max(0, anguloCosphi - 8);
            }

            ActualizarInstrumentos();
        }

        private void ActualizarInstrumentos()
        {
            speedometer_1.arrow_angle.Angle = (rpm / 1500.0) * 90.0;
            lbl_rpm.Text = $"{(int)rpm} RPM";

            indicating_1.indicator_angle.Angle = (temperatura / 100.0) * 45.0;
            lbl_temp.Text = $"{temperatura:F1} °C";

            cosphi_1.arrow_angle.Angle = anguloCosphi;
            double fp = rpm > 0 ? Math.Round(0.85 + (anguloCosphi - 35) * 0.01, 2) : 0.00;
            lbl_cosphi.Text = $"{fp:F2}";

            barra_corriente.slider.Value = Math.Round((corriente * 347.0) / 20.0);
            lbl_corriente.Text = $"{corriente:F1} A";
        }
    }
}