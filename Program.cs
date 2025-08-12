decimal saldo = 1000.00m;
bool continuar = true;
decimal qtdFinal = 0;

do
{
    Console.WriteLine("Sistema de Banco C# iniciado.\nDigite 1 para ler o saldo.\nDigite 2 para depositar.\nDigite 3 para sacar\nDigite sair.");

    string? opcao = Console.ReadLine();

    switch (opcao)
    {
        case "1":
            Console.WriteLine($"Seu saldo é: {saldo}R$");
            break;
        case "2":
            Console.WriteLine("Qual quantia você deseja depositar?");
            string? quantiaDep = Console.ReadLine();
            qtdFinal = Convert.ToDecimal(quantiaDep);
            if (qtdFinal >= 0)
            {
                saldo += qtdFinal;
                Console.WriteLine($"Depósito feito com sucesso, seu saldo atual é {saldo}R$");
            }
            else
            {
                Console.WriteLine("Erro, a quantia depositada precisa ser um número positivo.");
            }
            break;
        case "3":
            Console.WriteLine("Qual quantia você deseja sacar?");
            string? quantiaSaq = Console.ReadLine();
            qtdFinal = Convert.ToDecimal(quantiaSaq);
            if (qtdFinal <= saldo)
            {
                saldo -= qtdFinal;
                Console.WriteLine($"Saque feito com sucesso, seu saldo atual é {saldo}R$");
            }
            else
            {
                Console.WriteLine("Erro, você tentou sacar uma quantia maior do que o seu saldo atual");
            }
            break;
        case "sair":
            continuar = false;
            break;
        default:
            Console.WriteLine("Opção inválida");
            break;
    }
} while (continuar);

Console.WriteLine("Operação finalizada");