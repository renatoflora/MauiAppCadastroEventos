// ResumoPage.xaml.cs
using MauiAppCadastroEventos.Models;
using Microsoft.Maui.Controls;

namespace MauiAppCadastroEventos
{
    public partial class ResumoPage : ContentPage
    {
        public ResumoPage(Evento evento)
        {
            InitializeComponent();
            ResumoLabel.Text = evento.Resumo();
        }

        private async void OnVoltarClicked(object sender, EventArgs e)
        {
            await Navigation.PopAsync();
        }
    }
}