using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Prova02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ClientePF cPF = new ClientePF();
            cPF._telefone = "69 998078976";
            cPF._data_cadastro = Convert.ToDateTime("03/12/2025");
            cPF._nome = "João do teste";
            cPF._data_nascimento = Convert.ToDateTime("22/09/1989");
            cPF._cpf = "023.589.756-75";

            Servico s1 = new Servico();
            s1._descricao = "Troca de óleo";
            s1._valorSugerido = 180.00;
            s1._tempoEstimado = Convert.ToDateTime("00:30:00");

            OrdemServiço oS = new OrdemServiço();
            oS._DataInicio = "03/12/2025";
            oS._status = true; // Aberto
            oS._desconto = 0.02; // 2%
            oS._cliente = "023.589.756-75";

            ItemServico iS = new ItemServico();
            iS.ValorUnitário = 180.00;
            iS.Quantidade = 2;
            iS._ordemServico = oS;
            iS._servico = s1;
            oS._itensServico.Add(iS);

            double valorFinal = oS.CalcularValorFinal();
            Console.WriteLine("O valor final da ordem de serviço é: R$ " + valorFinal);
            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
            

        }
    }
}
