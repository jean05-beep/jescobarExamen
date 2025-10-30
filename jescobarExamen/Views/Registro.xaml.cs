using Microsoft.Maui.Controls;
using System;

namespace jescobarExamen.Views
{
    public partial class Registro : ContentPage
    {
        private string usuarioConectado;
        private const double costoCurso = 1500;

        public Registro(string usuario)
        {
            InitializeComponent();
            usuarioConectado = usuario;
            lblUsuario.Text = $"Usuario conectado: {usuarioConectado}";
        }

        private async void btnPago_Clicked(object sender, EventArgs e)
        {
            if (!double.TryParse(entryMontoInicial.Text, out double montoInicial))
            {
                await DisplayAlert("Error", "Monto inicial inválido", "Aceptar");
                return;
            }

            if (montoInicial > costoCurso)
            {
                await DisplayAlert("Error", "El monto inicial no puede ser mayor al costo del curso ($1500)", "Aceptar");
                entryPagoMensual.Text = string.Empty;
                return;
            }

            double montoRestante = costoCurso - montoInicial;
            double cuotaBase = montoRestante / 4;
            double pagoMensual = cuotaBase + (cuotaBase * 0.04);
            entryPagoMensual.Text = pagoMensual.ToString("F2");
        }

        private async void Resumen_Clicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(entryNombre.Text) ||
                string.IsNullOrWhiteSpace(entryApellido.Text) ||
                string.IsNullOrWhiteSpace(entryEdad.Text) ||
                string.IsNullOrWhiteSpace(entryMontoInicial.Text))
            {
                await DisplayAlert("Error", "Debe completar todos los campos", "Aceptar");
                return;
            }

            if (!double.TryParse(entryMontoInicial.Text, out double montoInicial))
            {
                await DisplayAlert("Error", "Monto inicial inválido", "Aceptar");
                return;
            }

            if (montoInicial > costoCurso)
            {
                await DisplayAlert("Error", "El monto inicial no puede ser mayor al costo del curso ($1500)", "Aceptar");
                return;
            }

            double montoRestante = costoCurso - montoInicial;
            double cuotaBase = montoRestante / 4;
            double interes = cuotaBase * 0.04;
            double pagoMensual = cuotaBase + interes;
            double pagoTotal = montoInicial + (pagoMensual * 4);

            entryPagoMensual.Text = pagoMensual.ToString("F2");

            await Navigation.PushAsync(new Resumen(
                usuarioConectado,
                entryNombre.Text,
                entryApellido.Text,
                entryEdad.Text,
                dpFecha.Date.ToString("dd/MM/yyyy"),
                pkPais.SelectedItem?.ToString(),
                pkCiudad.SelectedItem?.ToString(),
                montoInicial,
                pagoMensual,
                pagoTotal
            ));
        }
    }
}


