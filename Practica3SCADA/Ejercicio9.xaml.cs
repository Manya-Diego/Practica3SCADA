using System;
using System.Windows;

namespace Practica3SCADA
{
    public partial class Ejercicio9 : Window
    {
        private Random rnd = new Random();

        public Ejercicio9()
        {
            InitializeComponent();
        }

        private void BtnAleatorio_Click(object sender, RoutedEventArgs e)
        {
            int valor = rnd.Next(20, 31);
            speedometer_1.arrow_angle.Angle = valor;
            lbl_valor.Text = $"Valor generado: {valor}";
        }
    }
}