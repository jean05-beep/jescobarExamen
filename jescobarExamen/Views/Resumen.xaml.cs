using Microsoft.Maui.Controls;
using System;

namespace jescobarExamen.Views
{
    public partial class Resumen : ContentPage
    {
        public Resumen(string usuario, string nombre, string apellido, string edad, string fecha,
                       string pais, string ciudad, double montoInicial, double pagoMensual, double pagoTotal)
        {
            InitializeComponent();

            // Asignar los valores recibidos
            lblUsuario.Text = $"Usuario conectado: {usuario}";
            lblNombre.Text = nombre;
            lblApellido.Text = apellido;
            lblEdad.Text = edad;
            lblFecha.Text = fecha;
            lblPais.Text = pais;
            lblCiudad.Text = ciudad;
            lblMontoInicial.Text = $"${montoInicial:F2}";
            lblPagoMensual.Text = $"${pagoMensual:F2}";
            lblPagoTotal.Text = $"${pagoTotal:F2}";
        }
    }
}
