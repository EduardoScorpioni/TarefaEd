using System;

namespace Vetores
{
    class Declaracao
    {
        static void Main(string[] args)
        {
        
            int  n;

            Console.WriteLine("Digite o tamanho do vetor");
            n = Convert.ToInt32 (Console.ReadLine());

            int[] vetor = new int[n];
            
            for(int i =  0; i<vetor.Length; i++)
            {
                Console.WriteLine("Digite um elemento do vetor");
                vetor[i] = Convert.ToInt32(Console.ReadLine());
            }

            for (int i = 0; i<vetor.Length; i++)
            {
                Console.WriteLine("Vetor[" + i +"]" + vetor[i]);
            }
            /*
            int soma = 0;
             for (int i = 0; i<vetor.Length; i++)
            {
               
               soma = soma + vetor[i];
               
            }
              Console.WriteLine($"resultado da soma : {soma}");
              */

              int maior = -9999999;

              for(int i = 0; i < vetor.Length; i++)
            {
                if (vetor[i] > maior)
                {
                    maior = vetor[i];
                }
            }

        }
    }
}