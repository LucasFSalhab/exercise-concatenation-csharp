using System;

class Program
{
    static void Main(string[] args)
    {
        string nome = LerEntrada("Digite seu nome: ");
        string sobrenome = LerEntrada("Digite seu sobrenome: ");
        string nomeCompleto = $"{nome} {sobrenome}";

        Console.WriteLine($"Seu nome completo é: {nomeCompleto}");
    }

    static string LerEntrada(string mensagem)
    {
        string entrada;
        do
        {
            Console.Write(mensagem);
            entrada = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(entrada))
            {
                Console.WriteLine("Entrada inválida. Tente novamente.");
            }
        } while (string.IsNullOrEmpty(entrada));

        return entrada;
    }
}