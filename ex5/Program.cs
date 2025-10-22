List<int> numeros = new List<int>();

for  (int i = 0; i < 10; i++)
{
    Console.Write("Digite um número: ");
    numeros.Add(int.Parse(Console.ReadLine()));
}

Console.WriteLine("Lista original:");
foreach (int n in numeros)
{
    Console.Write(n + " ");
}

numeros.RemoveAll(x => x < 0);  // Remove valores negativos

Console.WriteLine("\nRemovido valores negativos da lista:");
foreach (int n in numeros)
{
    Console.Write(n + " ");
}