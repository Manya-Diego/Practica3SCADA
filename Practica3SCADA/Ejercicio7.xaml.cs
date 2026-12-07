using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;

namespace Practica3SCADA
{
    public partial class Ejercicio7 : Window
    {
        private DispatcherTimer timer_aleatorio = new DispatcherTimer();
        private Random rnd = new Random();

        public Ejercicio7()
        {
            InitializeComponent();

            // Ajustar etiquetas de la barra al rango 0 - 100
            barra_horizontal_1.min.Content = 0;
            barra_horizontal_1.mid.Content = 50;
            barra_horizontal_1.max.Content = 100;

            timer_aleatorio.Interval = new TimeSpan(0, 0, 0, 1, 0);
            timer_aleatorio.Tick += TimerAleatorio_Tick;
        }

        private void BtnIniciar_Click(object sender, RoutedEventArgs e)
        {
            timer_aleatorio.Start();
            btn_iniciar.IsEnabled = false;
            btn_detener.IsEnabled = true;
            lbl_estado.Text = "Ejecutando...";
            lbl_estado.Foreground = (Brush)new BrushConverter().ConvertFrom("#1DB954");
        }

        private void BtnDetener_Click(object sender, RoutedEventArgs e)
        {
            timer_aleatorio.Stop();
            btn_iniciar.IsEnabled = true;
            btn_detener.IsEnabled = false;
            lbl_estado.Text = "Detenido";
            lbl_estado.Foreground = (Brush)new BrushConverter().ConvertFrom("#B3B3B3");
        }

        private void TimerAleatorio_Tick(object sender, EventArgs e)
        {
            // Next(0, 101) genera enteros entre 0 y 100 incluidos
            int valorAleatorio = rnd.Next(0, 101);

            barra_horizontal_1.slider.Value = Math.Round((valorAleatorio * 347.0) / 100.0);
            lbl_valor.Text = $"Valor generado: {valorAleatorio}";
        }
    }
}