using System;
using System.Windows;
using System.Windows.Threading;

namespace Practica3SCADA
{
    public partial class Ejercicio12 : Window
    {
        private DispatcherTimer timer_span = new DispatcherTimer();
        private DateTime horaInicio;

        public Ejercicio12()
        {
            InitializeComponent();
            timer_span.Interval = TimeSpan.FromMilliseconds(500);
            timer_span.Tick += TimerSpan_Tick;
        }

        private void BtnIniciar_Click(object sender, RoutedEventArgs e)
        {
            horaInicio = DateTime.Now;
            lbl_inicio.Text = $"Hora de inicio: {horaInicio:HH:mm:ss}";
            btn_iniciar.IsEnabled = false;
            timer_span.Start();
        }

        private void TimerSpan_Tick(object sender, EventArgs e)
        {
            TimeSpan diferencia = DateTime.Now - horaInicio;
            lbl_transcurrido.Text = diferencia.ToString(@"hh\:mm\:ss");
        }

        private void BtnReiniciar_Click(object sender, RoutedEventArgs e)
        {
            timer_span.Stop();
            btn_iniciar.IsEnabled = true;
            lbl_transcurrido.Text = "00:00:00";
            lbl_inicio.Text = "Hora de inicio: --:--:--";
        }
    }
}