using System;

class Program
{
    static void Main()
    {
        // Vetor contendo 10 nomes ou números (como strings)
        string[] vetor = new string[10]
        {
            "Ana", "Bruno", "Carlos", "Diana", "Eduardo",
            "Fernanda", "Gustavo", "Helena", "Igor", "Julia"
        };

        Console.Write("Digite o nome ou número que deseja buscar: ");
        string chave = Console.ReadLine();

        int posicaoEncontrada = -1;

        // Busca linear
        for (int i = 0; i < vetor.Length; i++)
        {
            if (vetor[i].Equals(chave, StringComparison.OrdinalIgnoreCase))
            {
                posicaoEncontrada = i;
                break;
            }
        }

        // Resultado
        if (posicaoEncontrada != -1)
        {
            Console.WriteLine($"Encontrado na posição: {posicaoEncontrada}");
        }
        else
        {
            Console.WriteLine("Não encontrado.");
        }
    }
}
