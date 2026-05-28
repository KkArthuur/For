// public static class MatrizAtv04
// {
//     public static void Executar()
//     {
//         Console.Clear();
//         double nMedia = 0;
//         double divisor = 0;
//         double[,] numeros = new double[2, 3];
//         for (int y = 0; y < 3; y++)
//         {
//             for (int x = 0; x < 2; x++)
//             {
//                 Console.Write("Digite seu número: ");
//                 numeros[x, y] = double.Parse(Console.ReadLine()!);
//                 nMedia += numeros[x, y];
//                 divisor++;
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
//         Console.WriteLine($"Média Final dos Valores: {nMedia / divisor}");
//     }
// }