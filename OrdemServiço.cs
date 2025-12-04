using System;
using System.Collections.Generic;

namespace Prova02
{
    public class OrdemServiço
    {
        int _id_ordemServico;
        DateTime _dataInicio; 
        List<ItemServico> _itensServico;
        Boolean _status;
        double _desconto;
        double _valorFinal; 
        Cliente _cliente;
        Veiculo _veiculo;

        public OrdemServiço(int id, DateTime dataInicio, Boolean status,
            double desconto, Cliente cliente, Veiculo veiculo)
        {
            _id_ordemServico = id;
            _dataInicio = dataInicio;
            _status = status;
            _desconto = desconto;
            _cliente = cliente;
            _veiculo = veiculo;
            _itensServico = new List<ItemServico>();
        public int Id { get => _id_ordemServico; set => _id_ordemServico = value; }
        public DateTime DataInicio { get => _dataInicio; set => _dataInicio = value; }
        public List<ItemServico> ItensServico { get => _itensServico; } 
        public Boolean Status { get => _status; set => _status = value; }
        public double Desconto { get => _desconto; set => _desconto = value; }
        public double ValorFinal { get => _valorFinal; private set => _valorFinal = value; }
        public Cliente Cliente { get => _cliente; set => _cliente = value; }
        public Veiculo Veiculo { get => _veiculo; set => _veiculo = value; }


        public double CalcularValorFinal()
        {
            double subTotal = 0;

            foreach (var item in _itensServico)
            {
                subTotal += item.ValorUnitário * item.Quantidade;
            }

            double valorAposDescontoGeral = subTotal * (1 - _desconto);

            double descontoEspecial = _cliente.DescontoEspecial(valorAposDescontoGeral);

            _valorFinal = valorAposDescontoGeral - descontoEspecial;

            return _valorFinal; 
        }
    }
}