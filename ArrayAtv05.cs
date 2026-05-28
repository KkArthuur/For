// public static class ArrayAtv05
// {
//     public static void Executar()
//     {
//         int[] numeros = { 1, 2, 3, 4, 5 };
//         int maior = numeros[0];
//         Console.Clear();
//         for (int i = 0; i < 5; i++)
//         {
//             Console.WriteLine($"Insira o {i + 1}º número:");
//             numeros[i] = int.Parse(Console.ReadLine()!);
//             Thread.Sleep(250);
//         }
//         for (int ns = 0; ns < 4; ns++)
//         {

//             if (maior < numeros[ns + 1])
//             {
//                 maior = numeros[ns + 1];

//             }
//         }
//         Thread.Sleep(1000);
//         Console.Clear();
//         Console.WriteLine($"O maior digitado número foi: {maior}");
//     }
// }