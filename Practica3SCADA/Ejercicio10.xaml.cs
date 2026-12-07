using System.Windows;
using System.Windows.Media;

namespace Practica3SCADA
{
    public partial class Ejercicio10 : Window
    {
        public Ejercicio10()
        {
            InitializeComponent();
        }

        private void BtnPropiedades_Click(object sender, RoutedEventArgs e)
        {
            // Propiedades de Speedometer
            speedometer_1.value1.Content = "50";
            speedometer_1.value2.Content = "60";
            speedometer_1.value3.Content = "70";
            speedometer_1.value4.Content = "80";
            speedometer_1.arrow_angle.Angle = 45;

            // Propiedades de IndicatingInstrument
            indicating_1.Headline.Text = "Temp.";
            indicating_1.Units.Text = "CELSIUS";
            indicating_1.value1.Content = "0";
            indicating_1.value2.Content = "25";
            indicating_1.value3.Content = "50";
            indicating_1.value4.Content = "75";
            indicating_1.value5.Content = "100";
            indicating_1.indicator_angle.Angle = 30;

            lbl_estado.Text = "Propiedades actualizadas";
            lbl_estado.Foreground = (Brush)new BrushConverter().ConvertFrom("#1DB954");
        }
    }
}