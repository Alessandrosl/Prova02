using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova02
{
    public class Cliente
    {
        int _id_cliente;
        string _telefone;
        string _email;
        DateTime _data_cadastro;
        private object valor;

        public double DescontoEspecial
        {
            get { return (double)valor; }
            set { valor = value; }
        }
    }

}
