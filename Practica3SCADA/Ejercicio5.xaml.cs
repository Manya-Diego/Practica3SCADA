using System;
using System.Windows;

namespace Practica3SCADA
{
    public partial class Ejercicio5 : Window
    {
        private int valorActual = 128;

        public Ejercicio5()
        {
            InitializeComponent();
            ActualizarBarra();
        }

        private void BtnSumar_Click(object sender, RoutedEventArgs e)
        {
            valorActual = Math.Min(255, valorActual + 10);
            ActualizarBarra();
        }

        private void ActualizarBarra()
        {
            barra_horizontal_1.slider.Value = Math.Round((valorActual * 347.0) / 255.0);
            lbl_valor.Text = $"Valor actual: {valorActual}";
        }
    }
}