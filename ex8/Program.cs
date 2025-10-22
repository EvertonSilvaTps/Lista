
List<int> numeros = new List<int> { 1, 7, 9, 15, 2, 97, 50, 70, 6, 4, 8, 9 };


Console.WriteLine("Desordenado:");
foreach (int numero in numeros)
{
    Console.Write(numero + " ");
}

Console.WriteLine();

numeros.Sort();

Console.WriteLine("Ordenado:");
foreach (int numero in numeros)
{
    Console.Write(numero + " ");
}