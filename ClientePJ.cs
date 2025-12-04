using System;

namespace Prova02
{
    public class ClientePJ : Cliente
    {
        string _cnpj;
        string _nome_fantasia;
        string _razao_social;

        public ClientePJ(int id, string telefone, string email, 
            DateTime dataCadastro, string cnpj, string nomeFantasia, string razaoSocial)
            : base(id, telefone, email, dataCadastro)
        {
            _cnpj = cnpj;
            _nome_fantasia = nomeFantasia;
            _razao_social = razaoSocial;
        }

        public string Cnpj { get => _cnpj; set => _cnpj = value; }
        public string NomeFantasia { get => _nome_fantasia; set => _nome_fantasia = value; }
        public string RazaoSocial { get => _razao_social; set => _razao_social = value; }

        public override double DescontoEspecial(double valor)
        {
            if (valor > 500 && valor <= 1000) 
            {
                return valor * 0.06;
            }
            else if (valor > 1000) 
            {
                return valor * 0.09;
            }
            return 0; 
        }
    }
}