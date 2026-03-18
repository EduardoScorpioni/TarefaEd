using System;

class Exe8
{
    public static void Executar()
    {
        int n, reverso, digito;

        Console.Write("Digite um número inteiro positivo: ");
        n = Convert.ToInt32(Console.ReadLine());

        reverso = 0;

        while (n > 0)
        {
            digito = n % 10;
            reverso = reverso * 10 + digito;
            n = n / 10;
        }

        Console.WriteLine("Número reverso: " + reverso);
    }
}