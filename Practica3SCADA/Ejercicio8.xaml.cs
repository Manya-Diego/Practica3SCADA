using System;
using System.Windows;
using System.Windows.Media;

namespace Practica3SCADA
{
    public partial class Ejercicio8 : Window
    {
        public Ejercicio8()
        {
            InitializeComponent();
        }

        private void BtnActualizar_Click(object sender, RoutedEventArgs e)
        {
            bool barraValida = double.TryParse(txt_barra.Text, out double valorBarra);
            bool cosphiValido = double.TryParse(txt_cosphi.Text, out double anguloCosphi);

            if (!barraValida || valorBarra < 0 || valorBarra > 255 ||
                !cosphiValido || anguloCosphi < 0 || anguloCosphi > 90)
            {
                lbl_estado.Text = "Rango inválido (Barra: 0–255 | Cosphi: 0–90°)";
                lbl_estado.Foreground = Brushes.Tomato;
                return;
            }

            
            barra_horizontal_1.slider.Value = Math.Round((valorBarra * 347.0) / 255.0);

            // Asignar ángulo directamente a la aguja de Cosphi
            cosphi_1.arrow_angle.Angle = anguloCosphi;

            lbl_estado.Text = $"Aplicado: Barra = {valorBarra} | Cosphi = {anguloCosphi}°";
            lbl_estado.Foreground = (Brush)new BrushConverter().ConvertFrom("#1DB954");
        }
    }
}