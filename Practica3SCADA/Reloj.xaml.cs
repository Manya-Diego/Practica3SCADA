using System;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Practica3SCADA
{
    public partial class Reloj : UserControl
    {
        private DispatcherTimer timer_reloj = new DispatcherTimer();

        public Reloj()
        {
            InitializeComponent();
            ActualizarHora();

            timer_reloj.Interval = TimeSpan.FromSeconds(1);
            timer_reloj.Tick += (s, e) => ActualizarHora();
            timer_reloj.Start();
        }

        private void ActualizarHora()
        {
            DateTime ahora = DateTime.Now;
            lbl_hora.Text = ahora.ToString("HH:mm:ss");
            lbl_fecha.Text = ahora.ToString("dd/MM/yyyy");
        }
    }
}