using System.Windows;

namespace Practica3SCADA
{
    public partial class Ejercicio3 : Window
    {
        public Ejercicio3()
        {
            InitializeComponent();
        }

        private void BtnAsignar_Click(object sender, RoutedEventArgs e)
        {
            barra_horizontal_1.slider.Value = 128;
        }
    }
}