// public static class desafio
// {
//     public static void Executar()
//     {
//         Console.Clear();
//         int[,] tabela = new int[3, 3];
//         int resposta;
//         for (int y = 0; y < 3; y++)
//         {
//             for (int x = 0; x < 3; x++)
//             {
//                 Console.Write("Digite seu número: ");
//                 resposta = int.Parse(Console.ReadLine()!);
//                 if (resposta > 0 && resposta < 10)
//                 {
//                     tabela[x, y] = resposta;
//                 }
//                 else
//                 {
//                     x--;
//                 }
//             }
//         }
//         Console.Clear();
//         for (int printY = 0; printY < 3; printY++)
//         {
//             for (int printX = 0; printX < 3; printX++)
//             {
//                 Console.Write($"| {tabela[printX, printY]} ");
//             }
//             Console.WriteLine("");
//         }
//     }
// }