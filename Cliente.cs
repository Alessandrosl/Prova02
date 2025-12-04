using System;

namespace Prova02
{
    public abstract class Cliente
    {
        // atributos:
        protected int _id_cliente; 
        protected string _telefone;
        protected string _email;
        protected DateTime _data_cadastro;

        public Cliente(int id, string telefone, string email, DateTime dataCadastro)
        {
            _id_cliente = id;
            _telefone = telefone;
            _email = email;
            _data_cadastro = dataCadastro;
        }

        public int Id { get => _id_cliente; set => _id_cliente = value; }
        public string Telefone { get => _telefone; set => _telefone = value; }
        public string Email { get => _email; set => _email = value; }
        public DateTime DataCadastro { get => _data_cadastro; set => _data_cadastro = value; }


        public abstract double DescontoEspecial(double valor); 
    }
}