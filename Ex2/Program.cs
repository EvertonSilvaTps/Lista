List<int> numeros = new List<int>();

int s = 0;
do
{
    Console.Write("Digite um número: ");
    int n = int.Parse(Console.ReadLine());
    numeros.Add(n);
    s += n;

} while (numeros.Count < 10);



foreach (int n in numeros)
{
    Console.Write(n + " ");
}

Console.WriteLine($"\nTotal números: {numeros.Count} | Soma: {s}");