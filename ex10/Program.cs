List<int> numeros = new List<int>(); 
List<int> unicos = new List<int>();

for (int i = 0; i < 10; i++)
{
    Console.Write("Digite um número: ");
    int n = int.Parse(Console.ReadLine());

    numeros.Add(n);
}
Console.WriteLine();

foreach (int n in numeros)
{
    Console.Write("Todos: " + n + " ");
}
Console.WriteLine();


Console.WriteLine("Unicos:");
foreach (int n in numeros)
{
    if (!unicos.Contains(n))
        unicos.Add(n);
}

Console.WriteLine();

Console.WriteLine("Unicos:");
foreach (int n in unicos)
{
    Console.Write(n + " ");
}