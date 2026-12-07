using System;
using System.Windows;

namespace Practica3SCADA
{
    public partial class Ejercicio4 : Window
    {
        public Ejercicio4()
        {
            InitializeComponent();
        }

        private void BtnAsignar_Click(object sender, RoutedEventArgs e)
        {
            int valorEscalado = (int)Math.Round((128.0 * 347.0) / 255.0); // 174
            barra_horizontal_1.slider.Value = valorEscalado;
        }
    }
}