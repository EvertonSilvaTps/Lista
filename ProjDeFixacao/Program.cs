
List<int> impares = new List<int>();
List<int> pares = new List<int>();
List<int> todosNumeros = new List<int>();

int n;
do
{
    Console.Write("Informe um número (digite [999] para parar): ");
    n = int.Parse(Console.ReadLine());

    if (n == 999)
        break;

    if (n % 2 == 0)
        pares.Add(n);
    else
        impares.Add(n);

    todosNumeros.Add(n);

} while (true);


foreach (int p in pares)
{
    Console.Write(p + " ");
}
Console.WriteLine($"\nQuantidade de Pares: {pares.Count}");

foreach (int i in impares)
{
    Console.Write(i + " ");
}
Console.WriteLine($"\nQuantidade de Impares: {impares.Count}");

foreach (int number in todosNumeros)
{
    Console.Write(number + " ");
}
Console.WriteLine($"\nQuantidade de números: {todosNumeros.Count}");