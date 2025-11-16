// Models/Evento.cs
using System;

namespace MauiAppCadastroEventos.Models
{
    public class Evento
    {
        public string Nome { get; set; }
        public DateTime DataInicio { get; set; }
        public DateTime DataTermino { get; set; }
        public int NumeroParticipantes { get; set; }
        public string Local { get; set; }
        public decimal CustoPorParticipante { get; set; }

        public int DuracaoEmDias => (DataTermino - DataInicio).Days + 1;

        public decimal CustoTotal => CustoPorParticipante * NumeroParticipantes;

        public string Resumo()
        {
            return $@"Nome: {Nome}
Data de Início: {DataInicio:dd/MM/yyyy}
Data de Término: {DataTermino:dd/MM/yyyy}
Duração: {DuracaoEmDias} dias
Local: {Local}
Número de Participantes: {NumeroParticipantes}
Custo por Participante: R$ {CustoPorParticipante:F2}
Custo Total: R$ {CustoTotal:F2}";
        }
    }
}