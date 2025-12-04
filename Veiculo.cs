using System;

namespace Prova02
{
    public class Veiculo
    {
        string _placa;
        string _modelo;
        string _marca;
        int _anoFabricacao;
        Cliente _cliente; 

        public Veiculo(string placa, string modelo, string marca,
            int anoFabricacao, Cliente cliente)
        {
            _placa = placa;
            _modelo = modelo;
            _marca = marca;
            _anoFabricacao = anoFabricacao;
            _cliente = cliente;
        }

        public string Placa { get => _placa; set => _placa = value; }
        public string Modelo { get => _modelo; set => _modelo = value; }
        public string Marca { get => _marca; set => _marca = value; }
        public int AnoFabricacao { get => _anoFabricacao; set => _anoFabricacao = value; }
        public Cliente Cliente { get => _cliente; set => _cliente = value; }
    }
}