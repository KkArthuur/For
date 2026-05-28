// public static class DesafioTutui
// {
//     public static void Executar()
//     {
//         Console.Clear();
//         int[,] tabela = new int[4, 4];
//         int numeros = 0;
//         int vSup;
//         int[] nArray = new int[16];
//         //Marcar numeros
//         for (int y = 0; y < 4; y++)
//         {
//             for (int x = 0; x < 4; x++)
//             {
//                 Console.WriteLine($"Digite o {numeros + 1}º número");
//                 nArray[numeros] = int.Parse(Console.ReadLine()!);
//                 numeros++;
//             }
//         }

//         //Organizar
//         for (int verificar = 0; verificar < 16; verificar++)
//         {
//             for (int ns = 0; ns < 15; ns++)
//             {
//                 if (nArray[ns] < nArray[ns + 1])
//                 {
//                     vSup = nArray[ns + 1];
//                     nArray[ns + 1] = nArray[ns];
//                     nArray[ns] = vSup;
//                 }
//             }
//         }
//         numeros = 0;
//         for (int y = 0; y < 4; y++)
//         {
//             for (int x = 0; x < 4; x++)
//             {
//                 Console.Write($"| {nArray[numeros]} ");
//                 numeros++;
//             }
//             Console.WriteLine("");
//         }
//     }
// }
