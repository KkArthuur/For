// public static class MatrizAtv03
// {
//     public static void Executar()
//     {
//         Console.Clear();
//         int nSoma = 0;
//         int[,] numeros = new int[2, 3];
//         for (int y = 0; y < 3; y++)
//         {
//             for (int x = 0; x < 2; x++)
//             {
//                 Console.Write("Digite seu número: ");
//                 numeros[x, y] = int.Parse(Console.ReadLine()!);
//                 nSoma += numeros[x, y];
//             }

//         }
//         Thread.Sleep(500);
//         Console.Clear();
//         for (int printY = 0; printY < 3; printY++)
//         {
//             for (int printX = 0; printX < 2; printX++)
//             {
//                 Console.Write($"| {numeros[printX, printY]} ");
//             }
//             Console.WriteLine("");
//         }
//         Console.WriteLine("");
//         Console.WriteLine($"Soma Final dos Valores: {nSoma}");
//     }
// }