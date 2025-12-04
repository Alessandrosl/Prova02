using System;

namespace Prova02
{
    public class ClientePF : Cliente
    {
        string _cpf;
        DateTime _data_nascimento;
        string _nome;

        public ClientePF(int id, string telefone, string email,
            DateTime dataCadastro, string cpf, DateTime dataNascimento, string nome)
            : base(id, telefone, email, dataCadastro)
        {
            _cpf = cpf;
            _data_nascimento = dataNascimento;
            _nome = nome;
        }

        public string Cpf { get => _cpf; set => _cpf = value; }
        public DateTime DataNascimento { get => _data_nascimento; set => _data_nascimento = value; }
        public string Nome { get => _nome; set => _nome = value; }

        public override double DescontoEspecial(double valor)
        {
            if (valor > 500 && valor <= 1000)
            {
                return valor * 0.05;
            }
            else if (valor > 1000) 
            {
                return valor * 0.07;
            }
            return 0;
        }
    }
}