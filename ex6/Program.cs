List<string> nomes =  new List<string>();

for (int i = 0; i < 5; i++)
{
    Console.Write($"Digite o {i+1}° nome: ");
    nomes.Add(Console.ReadLine());
}

Console.WriteLine();
foreach (string nome in nomes)
{
    Console.WriteLine(nome);
}
Console.Write("\nInforme o nome que deseja buscar: ");
string esc = Console.ReadLine();

Console.WriteLine(nomes.Contains(esc)); //  Retorna true se o valor existe ou False caso não exista

Console.WriteLine();

if (nomes.Contains(esc))
    Console.WriteLine($"\nNome encontrado: {esc} na posição {nomes.IndexOf(esc)+1}");
else
    Console.WriteLine("\nNome não encontrado");


// Segunda opção

//string res = nomes.Find(n => n == esc);

//if (res is not null)
//    Console.WriteLine($"\nNome encontrado: {res}");
//else
//    Console.WriteLine("\nNome não encontrado");