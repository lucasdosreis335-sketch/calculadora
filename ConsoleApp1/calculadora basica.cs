using System;
class HelloWorld
{
    static void Main()
    {
        Console.WriteLine("1-soma 2-menos 3-divisão 4-multiplicação 5-raiz quadrada 6-potência 7-sair 8-histórico");
        while (true)
        {
            Console.WriteLine("Digite a operação desejada");
            var input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    Console.WriteLine(calculadora.pergutar("soma"));
                    continue;
                case "2":
                    Console.WriteLine(calculadora.pergutar("menos"));
                    continue;
                case "3":
                    Console.WriteLine(calculadora.pergutar("divisão"));
                    continue;
                case "4":
                    Console.WriteLine(calculadora.pergutar("multiplicação"));
                    continue;

                case "5":
                    Console.WriteLine(calculadora.pergutar("raiz quadrada"));
                    continue;
                case "6":
                    Console.WriteLine(calculadora.pergutar("potência"));
                    continue;
                case "7":
                    Console.WriteLine("Saindo...");
                    return;
                case "8":
                    Historico.Exibir();
                    continue;
                default:
                    Console.WriteLine("Opção inválida");
                    continue;
            }
        }

        }


}

class calculadora
{
    public static float ler(string te)
    {
        while (true)
        {
            Console.WriteLine(te);
            string entrada = Console.ReadLine();
            if (float.TryParse(entrada, out float numero))
            {
                return numero;
            }
            else
            {
                Console.WriteLine("Entrada inválida. Por favor, digite um número válido.");
            }
        }
    }
    public static float pergutar(string text)
    {
        if (text == "raiz quadrada")
        {
            var num1 = calculadora.ler($"Digite o número para {text}:");
            Console.WriteLine($"{text} de {num1}");
            return calculadora.operações(num1, 0, text);
        }
        else
        {


            var num1 = calculadora.ler($"Digite o primeiro número para {text}:");
            var num2 = calculadora.ler($"Digite o segundo número para {text}:");
            Console.WriteLine($"{num1} {text} {num2}");
            switch (text)
            {
                case "soma":
                    return calculadora.operações(num1, num2, text);

                case "menos":
                    return calculadora.operações(num1, num2, text);
                case "divisão":
                    return calculadora.operações(num1, num2, text);
                case "multiplicação":
                    return calculadora.operações(num1, num2, text);
                case "potência":
                    return calculadora.operações(num1, num2, text);
                default:
                    return 0;
            }
        }
    }


    public static float operações(float a, float b, string operacao)
    {
        switch (operacao)
        {
            case "soma":
                Historico.Adicionar("soma", a, b, a + b);
                return (a + b);
            case "menos":
                Historico.Adicionar("menos", a, b, a - b);
                return (a - b);
            case "divisão":
                if (b == 0)
                {
                    Console.WriteLine("Não é possível dividir por zero");
                    return 0;
                }
                else
                {
                    Historico.Adicionar("divisão", a, b, a / b);
                    return (a / b);

                }
                

            case "multiplicação":
                Historico.Adicionar("multiplicação", a, b, a * b);
                return (a * b);
            case "raiz quadrada":
                if (a < 0)
                {
                    Console.WriteLine("Não é possível calcular a raiz quadrada de um número negativo");
                    return 0;
                }
                else
                {
                    Historico.Adicionar("raiz quadrada", a, 0, (float)(Math.Sqrt(a)));
                    return (float)(Math.Sqrt(a));
                }
                
            case "potência":
                Historico.Adicionar("potência", a, b, (float)(Math.Pow(a, b)));
                return (float)(Math.Pow(a, b));
            default:
                throw new ArgumentException("Operação inválida");
        }
    }
}
 
public static class Historico
{
    private static List<string> historico = new List<string>();
    public static void Adicionar(string operacao, float num1, float num2, float resultado)
    {
        historico.Add($"{num1} {operacao} {num2} = {resultado}");
    }
    public static void Exibir()
    {
        Console.WriteLine("Histórico de operações:");
        foreach (var item in historico)
        {
            Console.WriteLine(item);
        }
    }
}