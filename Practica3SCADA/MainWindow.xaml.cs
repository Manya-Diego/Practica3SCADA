using System;
using System.Windows;
using System.Windows.Controls;

namespace Practica3SCADA
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void AbrirEjercicio_Click(object sender, RoutedEventArgs e)
        {
            string nombreVentana = ((Button)sender).Tag.ToString();
            Type tipoVentana = Type.GetType($"Practica3SCADA.{nombreVentana}");

            if (tipoVentana != null)
            {
                Window ventana = (Window)Activator.CreateInstance(tipoVentana);
                ventana.Show();
            }
            else
            {
                MessageBox.Show($"La ventana {nombreVentana}.xaml aún no ha sido creada.",
                                "Ejercicio pendiente", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }
    }
}