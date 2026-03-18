using System;

class Program
{
    static void Main()
    {
        int opcao;

        do
        {
            Console.Clear();
            Console.WriteLine("===== LISTA DE EXERCÍCIOS =====");
            Console.WriteLine("1 - Exercício 1");
            Console.WriteLine("2 - Exercício 2");
            Console.WriteLine("3 - Exercício 3");
            Console.WriteLine("4 - Exercício 4");
            Console.WriteLine("5 - Exercício 5");
            Console.WriteLine("6 - Exercício 6");
            Console.WriteLine("7- Exercício 7");
            Console.WriteLine("8 - Exercício 8");
            Console.WriteLine("9 - Exercício 9");
            Console.WriteLine("10 - Exercício 10");
            Console.WriteLine("11 - Exercício 11");
            Console.WriteLine("12 - Exercício 12");
            Console.WriteLine("13 - Exercício 13");
            Console.WriteLine("14 - Exercício 14");
            Console.WriteLine("15 - Exercício 15");
            Console.WriteLine("16 - Exercício 16");
            Console.WriteLine("17- Exercício 17");
            Console.WriteLine("18 - Exercício 18");
            Console.WriteLine("19 - Exercício 19");

            Console.WriteLine("0 - Sair");
            Console.Write("Escolha: ");

            opcao = int.Parse(Console.ReadLine());

            Console.Clear();

            switch (opcao)
            {
                case 1:
                    Exe1.Executar();
                    break;

                case 2:
                    Exe2.Executar();
                    break;

                case 3:
                    Exe3.Executar();
                    break;
                case 4:
                    Exe4.Executar();
                    break;

                case 5:
                    Exe5.Executar();
                    break;
                case 6:
                    Exe6.Executar();
                    break;

                case 7:
                    Exe7.Executar();
                    break;
                case 8:
                    Exe8.Executar();
                    break;

                case 9:
                    Exe9.Executar();
                    break;
                case 10:
                    Exe10.Executar();
                    break;

                case 11:
                    Exe11.Executar();
                    break;
                case 12:
                    Exe12.Executar();
                    break;

                case 13:
                    Exe13.Executar();
                    break;
                case 14:
                    Exe14.Executar();
                    break;

                case 15:
                    Exe15.Executar();
                    break;
                case 16:
                    Exe16.Executar();
                    break;

                case 17:
                    Exe17.Executar();
                    break;
                case 18:
                    Exe18.Executar();
                    break;

                case 19:
                    Exe19.Executar();
                    break;
            }

            Console.WriteLine("\nPressione qualquer tecla...");
            Console.ReadKey();

        } while (opcao != 0);
    }
}