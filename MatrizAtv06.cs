// public static class MatrizAtv06
// {
//     public static void Executar()
//     {
//         Console.Clear();
//         int[,] tabela = new int[2, 3];
//         int maior;
//         int numeros = 1;
//         for (int y = 0; y < 2; y++)
//         {
//             for (int x = 0; x < 3; x++)
//             {
//                 Console.Write($"Digite o {numeros}º número: ");
//                 tabela[y, x] = int.Parse(Console.ReadLine()!);
//                 numeros++;
//             }
//         }
//         maior = tabela[0, 0];
//         Console.Clear();
//         for (int x = 0; x < 2; x++)
//         {
//             for (int y = 0; y < 3; y++)
//             {
//                 if (maior < tabela[x, y])
//                 {
//                     maior = tabela[x, y];
//                 }
//             }
//         }
//         for (int y = 0; y < 3; y++)
//         {
//             for (int x = 0; x < 2; x++)
//             {
//                 Console.Write($"| {tabela[x, y]} ");
//             }
//             Console.WriteLine("");
//         }
//         Console.WriteLine("");
//         Console.WriteLine($"O maior número é {maior}");
//     }
// }