using System;

class Program
{
    static void Main()
    {
        Console.OutputEncoding = System.Text.Encoding.UTF8;
        Console.WriteLine("==============================================");
        Console.WriteLine("       FORMAS GEOMÉTRICAS EM C#");
        Console.WriteLine("==============================================");

        int tamanhoTriangulo = 5;
        int tamanhoCubo = 4;
        int metadeLosango = 5;

        Console.WriteLine("\n1. TRIÂNGULO:");
        DesenharTriangulo(tamanhoTriangulo);

        Console.WriteLine("\n2. CUBO:");
        DesenharCubo(tamanhoCubo);

        Console.WriteLine("\n3. LOSANGO:");
        DesenharLosango(metadeLosango);

        Console.WriteLine("\n4. BÔNUS: PIRÂMIDE DE NÚMEROS:");
        DesenharPiramideNumeros(5);

        Console.WriteLine("\n==============================================");
        Console.WriteLine("Pressione qualquer tecla para sair...");
        Console.ReadKey();
    }

    static void DesenharTriangulo(int numeroLinhas)
    {
        Console.WriteLine($"Triângulo com {numeroLinhas} linhas:");
        if (numeroLinhas <= 0) return;
        for (int i = 1; i <= numeroLinhas; i++)
        {
            Console.Write(new string(' ', numeroLinhas - i));
            Console.WriteLine(new string('*', 2 * i - 1));
        }
    }

    static void DesenharCubo(int size)
    {
        Console.WriteLine($"Cubo de tamanho {size}:");
        if (size <= 0) return;

        Console.WriteLine(new string(' ', size) + " " + new string('_', size * 2));

        for (int i = 0; i < size; i++)
        {
            Console.Write(new string(' ', size - i - 1));
            Console.Write("/");
            Console.Write(new string(' ', size * 2));
            Console.Write("/");
            Console.Write(new string(' ', i));
            Console.WriteLine("|");
        }

        Console.Write("|");
        Console.Write(new string(' ', size * 2));
        Console.Write("|");
        Console.Write(new string(' ', size));
        Console.WriteLine("|");

        for (int i = 0; i < size - 1; i++)
        {
            Console.Write("|");
            Console.Write(new string(' ', size * 2));
            Console.Write("|");
            Console.Write(new string(' ', size - 1));
            Console.WriteLine("|");
        }

        Console.Write("|");
        Console.Write(new string('_', size * 2));
        Console.Write("|");
        Console.Write(new string(' ', size - 1));
        Console.WriteLine("|");

        for (int i = 0; i < size; i++)
        {
            Console.Write(new string(' ', i));
            Console.WriteLine(new string(' ', 0) + "/");
        }
    }

    static void DesenharLosango(int metadeTamanho)
    {
        Console.WriteLine($"Losango com {metadeTamanho * 2} linhas:");
        if (metadeTamanho <= 0) return;

        for (int i = 1; i <= metadeTamanho; i++)
        {
            Console.Write(new string(' ', metadeTamanho - i));
            Console.WriteLine(new string('*', 2 * i - 1));
        }

        for (int i = metadeTamanho - 1; i >= 1; i--)
        {
            Console.Write(new string(' ', metadeTamanho - i));
            Console.WriteLine(new string('*', 2 * i - 1));
        }
    }

    static void DesenharPiramideNumeros(int numeroLinhas)
    {
        Console.WriteLine($"Pirâmide de números com {numeroLinhas} linhas:");
        if (numeroLinhas <= 0) return;

        for (int i = 1; i <= numeroLinhas; i++)
        {
            Console.Write(new string(' ', numeroLinhas - i));
            for (int k = 1; k <= i; k++) Console.Write(k);
            for (int k = i - 1; k >= 1; k--) Console.Write(k);
            Console.WriteLine();
        }
    }
}
