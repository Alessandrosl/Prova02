using System;

namespace Prova02
{
    public class Servico
    {
        int _id_servico;
        string _descricao;
        DateTime _tempoEstimado;
        double _valorSugerido;

        public Servico(int id, string descricao, DateTime tempoEstimado,
            double valorSugerido)
        {
            _id_servico = id;
            _descricao = descricao;
            _tempoEstimado = tempoEstimado;
            _valorSugerido = valorSugerido;
        }

        public int Id { get => _id_servico; set => _id_servico = value; }
        public string Descricao { get => _descricao; set => _descricao = value; }
        public DateTime TempoEstimado { get => _tempoEstimado; set => _tempoEstimado = value; }
        public double ValorSugerido { get => _valorSugerido; set => _valorSugerido = value; }
    }
}