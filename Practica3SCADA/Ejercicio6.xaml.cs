using System;
using System.Windows;
using System.Windows.Threading;

namespace Practica3SCADA
{
    public partial class Ejercicio6 : Window
    {
        private DispatcherTimer mi_timer = new DispatcherTimer();
        private int valorActual = 30;

        public Ejercicio6()
        {
            InitializeComponent();

            mi_timer.Interval = new TimeSpan(0, 0, 0, 1, 0);
            mi_timer.Tick += EjecutarCadaTick;

            ActualizarInterfaz();
        }

        private void BtnIniciar_Click(object sender, RoutedEventArgs e)
        {
            if (valorActual < 128)
            {
                mi_timer.Start();
                btn_iniciar.IsEnabled = false;
                lbl_estado.Text = "Incrementando...";
            }
        }

        private void EjecutarCadaTick(object sender, EventArgs e)
        {
            valorActual++;
            ActualizarInterfaz();

            if (valorActual >= 128)
            {
                mi_timer.Stop();
                lbl_estado.Text = "Objetivo alcanzado";
            }
        }

        private void BtnReiniciar_Click(object sender, RoutedEventArgs e)
        {
            mi_timer.Stop();
            valorActual = 30;
            btn_iniciar.IsEnabled = true;
            lbl_estado.Text = "En espera";
            ActualizarInterfaz();
        }

        private void ActualizarInterfaz()
        {
            barra_horizontal_1.slider.Value = Math.Round((valorActual * 347.0) / 255.0);
            lbl_valor.Text = $"Valor actual: {valorActual} / 128";
        }
    }
}