
namespace Calculator
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.Clear();
            Console.WriteLine("Calculadora Simples");
            Console.WriteLine("------------------");
            Console.WriteLine("");

            Menu();

        }

        static void Menu()
        {
            Console.WriteLine("Qual operação deseja realizar?");
            Console.WriteLine("1 - Soma");
            Console.WriteLine("2 - Subtração");
            Console.WriteLine("3 - Divisão");
            Console.WriteLine("4 - Multiplicação");
            Console.WriteLine("5 - Sair");
            Console.WriteLine("------------------");

            Console.WriteLine("Selecione uma opção:");
            short res = short.Parse(Console.ReadLine()!);

            if (res == 5)
            {
                Console.WriteLine("Obrigado por utilizar nossa calculadora!");
                System.Environment.Exit(0);
            }
            else if (res < 1 || res > 5)
            {
                Console.WriteLine("Opção inválida, tente novamente.");
                Console.WriteLine("------------------");
                Console.WriteLine("");
                Menu();
            }
            else
            {
                switch (res)
                {
                    case 1: Soma(); break;
                    case 2: Subtracao(); break;
                    case 3: Divisao(); break;
                    case 4: Multiplicacao(); break;
                }
            }
        }
        static void Soma()
        {
            Console.Clear();

            Console.WriteLine("Calculadora - Soma");
            Console.WriteLine("------------------");
            Console.WriteLine("Primeiro valor:");
            // Lê o valor digitado pelo usuário e converte para double
            // O operador ! é usado para indicar que o valor não será nulo
            double valor1 = double.Parse(Console.ReadLine()!);

            Console.WriteLine("Segundo valor:");
            double valor2 = double.Parse(Console.ReadLine()!);

            Console.WriteLine("");
            Console.WriteLine(valor1);
            Console.WriteLine(valor2);

            Console.WriteLine("");
            int resultado = (int)(valor1 + valor2);
            Console.WriteLine($"O resultado da soma é:{resultado}");

            // Mantém a janela do console aberta até que uma tecla seja pressionada
            Console.ReadKey();

            Menu();
        }

        static void Subtracao()
        {
            Console.Clear();

            Console.WriteLine("Calculadora - Subtração");
            Console.WriteLine("------------------");
            Console.WriteLine("Primeiro valor:");
            // Lê o valor digitado pelo usuário e converte para double
            // O operador ! é usado para indicar que o valor não será nulo
            double valor1 = double.Parse(Console.ReadLine()!);

            Console.WriteLine("Segundo valor:");
            double valor2 = double.Parse(Console.ReadLine()!);

            Console.WriteLine("");
            Console.WriteLine(valor1);
            Console.WriteLine(valor2);

            Console.WriteLine("");
            int resultado = (int)(valor1 - valor2);
            Console.WriteLine($"O resultado da subtração é:{resultado}");

            // Mantém a janela do console aberta até que uma tecla seja pressionada
            Console.ReadKey();

            Menu();
        }

        static void Divisao()
        {
            Console.Clear();

            Console.WriteLine("Calculadora - Divisão");
            Console.WriteLine("------------------");

            Console.WriteLine("Primeiro valor:");
            double valor1 = double.Parse(Console.ReadLine()!);

            Console.WriteLine("");

            Console.WriteLine("Segundo valor:");
            double valor2 = double.Parse(Console.ReadLine()!);

            Console.WriteLine("");

            int resultado = (int)(valor1 / valor2);
            Console.WriteLine($"O resultado da divisão é:{resultado}");

            Console.ReadKey();

            Menu();
        }

        static void Multiplicacao()
        {
            Console.Clear();

            Console.WriteLine("Calculadora - Multiplicação");
            Console.WriteLine("------------------");

            Console.WriteLine("Primeiro valor:");
            double valor1 = double.Parse(Console.ReadLine()!);

            Console.WriteLine("");

            Console.WriteLine("Segundo valor:");
            double valor2 = double.Parse(Console.ReadLine()!);

            Console.WriteLine("");

            int resultado = (int)(valor1 * valor2);
            Console.WriteLine($"O resultado da multiplicação é:{resultado}");

            Console.ReadKey();

            Menu();
        }

    }
}