using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova02
{
    public class Veiculo
    {
        string _placa;
        string _modelo;
        string _marca;
        int _ano_fabricacao;
        Cliente _proprietario;
        Cliente Cliente
        {
            get { return _proprietario; }
            set { _proprietario = value; }
        }
    }
}
