// public static class ArrayAtv03
// {
//     public static void Executar()
//     {
//         int[] numeros = { 1, 2, 3, 4, 5 };
//         int rSoma = 0;
//         Console.Clear();
//         for (int i = 0; i < 5; i++)
//         {
//             Console.WriteLine($"Insira o {i + 1}º número:");
//             numeros[i] = int.Parse(Console.ReadLine()!);
//             rSoma += numeros[i];
//             Thread.Sleep(250);
//         }
//         Thread.Sleep(1000);
//         Console.Clear();
//         Console.WriteLine("== Números Escolhidos ==");
//         Console.WriteLine("");
//         for (int listar = 0; listar < 5; listar++)
//         {
//             Console.WriteLine(numeros[listar]);
//         }
//         Console.WriteLine("");
//         Console.WriteLine($"Resultado da Soma: {rSoma}");
//         Console.WriteLine("");
//         Console.WriteLine("========================");
//     }
// }