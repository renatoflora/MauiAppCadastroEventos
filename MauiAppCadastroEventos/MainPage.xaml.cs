// MainPage.xaml.cs
using MauiAppCadastroEventos.Models;
using Microsoft.Maui.Controls;

namespace MauiAppCadastroEventos
{
    public partial class MainPage : ContentPage
    {
        private Evento evento = new Evento();

        public MainPage()
        {
            InitializeComponent();
            BindingContext = evento;
        }

        private async void OnCadastrarClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NomeEntry.Text) ||
                string.IsNullOrWhiteSpace(ParticipantesEntry.Text) ||
                string.IsNullOrWhiteSpace(LocalEntry.Text) ||
                string.IsNullOrWhiteSpace(CustoEntry.Text))
            {
                await DisplayAlert("Erro", "Preencha todos os campos.", "OK");
                return;
            }

            evento.Nome = NomeEntry.Text;
            evento.DataInicio = DataInicioPicker.Date;
            evento.DataTermino = DataTerminoPicker.Date;
            evento.NumeroParticipantes = int.Parse(ParticipantesEntry.Text);
            evento.Local = LocalEntry.Text;
            evento.CustoPorParticipante = decimal.Parse(CustoEntry.Text);

            await Navigation.PushAsync(new ResumoPage(evento));
        }
        private async void OnSobreClicked(object sender, EventArgs e)
        {
            await DisplayAlert("Sobre", "Aplicativo de Cadastro de Eventos\nDesenvolvido com .NET MAUI\nCriado por Renato Flora\nDSII\nTutor: Prof Jussimar", "OK");
        }

    }
}

