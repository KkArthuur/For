// public static class MatrizAtv05
// {
//     public static void Executar()
//     {

//         string[,] tabela = new string[5, 3];
//         double[] soma = { 0, 0, 0 };
//         int aluno = 0;
//         //coluna = x linha = y
//         for (int y = 0; y < 3; y++)
//         {
//             for (int x = 0; x < 5; x++)
//             {
//                 if (x == 0)
//                 {
//                     Console.Write($"Digite o nome do {y + 1}º Aluno: ");
//                     tabela[x, y] = Console.ReadLine()!;
//                 }
//                 else if (x == 4)
//                 {
//                     tabela[x, y] = $"{(soma[y] / 3):F02}";
//                 }
//                 else
//                 {
//                     Console.Write($"Digite a {x}ª nota do(a) {tabela[0, y]}: ");
//                     tabela[x, y] = Console.ReadLine()!;
//                     //Soma Automaticamente as notas
//                     soma[aluno] += Double.Parse(tabela[x, y]);
//                 }
//             }
//             aluno++;
//         }
//         Console.Clear();
//         for (int y = 0; y < 3; y++)
//         {
//             for (int x = 0; x < 5; x++)
//             {
//                 Console.Write($"| {tabela[x, y]} ");
//             }
//             Console.WriteLine("");
//         }
//     }
// }