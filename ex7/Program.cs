
List<int> numeros = new List<int>();


for (int i = 0; i < 10; i++)
{
    Console.Write("Digite um numero: ");
    int n = int.Parse(Console.ReadLine());
    numeros.Add(n);
}

Console.WriteLine();

Console.WriteLine("Original:");
foreach (int n in numeros)
{
    Console.Write(n + " ");
}

Console.WriteLine();

numeros.Reverse();  //  Ele reverte os valores

Console.WriteLine("Revertido:");
foreach (int n in numeros)
{
    Console.Write(n + " ");
}