using System;

namespace Prova02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ClientePF cPF = new ClientePF(
                id: 1,
                telefone: "69 998078976",
                email: "joao@teste.com",
                dataCadastro: Convert.ToDateTime("03/12/2025"),
                cpf: "023.589.756-75",
                dataNascimento: Convert.ToDateTime("22/09/1989"),
                nome: "João do teste"
            );

            Servico s1 = new Servico(
                id: 1,
                descricao: "Troca de óleo",
                tempoEstimado: Convert.ToDateTime("00:30:00"), 
                valorSugerido: 180.00
            );

            Veiculo v1 = new Veiculo(
                placa: "XYZ-1234",
                modelo: "Gol",
                marca: "VW",
                anoFabricacao: 2015,
                cliente: cPF 
            );

            OrdemServiço oS = new OrdemServiço(
                id: 1,
                dataInicio: Convert.ToDateTime("03/12/2025"),
                status: true,
                desconto: 0.02, 
                cliente: cPF, 
                veiculo: v1
            );

            ItemServico iS = new ItemServico(
                id: 1,
                valorUnitário: 180.00,
                quantidade: 2,
                servico: s1,
                ordemServico: oS
            );

            oS.ItensServico.Add(iS);

            double valorFinal = oS.CalcularValorFinal();

            Console.WriteLine("O valor final da ordem de serviço é: R$ " + valorFinal.ToString("F2"));
            Console.WriteLine("Pressione qualquer tecla para sair...");
            Console.ReadKey();
        }
    }
}