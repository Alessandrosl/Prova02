using System;

namespace Prova02
{
    public class ItemServico
    {
        int _id_itemServico;
        double _valorUnitario;
        int _quantidade;
        Servico _servico;
        OrdemServiço _ordemServico;

        public ItemServico(int id, double valorUnitario, int quantidade,
            Servico servico, OrdemServiço ordemServico)
        {
            _id_itemServico = id;
            _valorUnitario = valorUnitario;
            Quantidade = quantidade; 
            _servico = servico;
            _ordemServico = ordemServico;
        }

        public int Id { get => _id_itemServico; set => _id_itemServico = value; }
        public double ValorUnitário { get => _valorUnitario; set => _valorUnitario = value; }
        public Servico Servico { get => _servico; set => _servico = value; }
        public OrdemServiço OrdemServico { get => _ordemServico; set => _ordemServico = value; }

        public int Quantidade
        {
            get => _quantidade;
            set
            {
                if (value <= 0)
                {
                    throw new Exception("A quantidade deve ser maior que zero");
                }
                _quantidade = value;
            }
        }
    }
}