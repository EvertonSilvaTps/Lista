List<int> numeros = new List<int>();


do
{
    Console.Write("Digite um número: ");
    int n = int.Parse(Console.ReadLine());

    numeros.Add(n);

} while (numeros.Count != 5);

int maior = numeros[0];
int menor = numeros[0];

foreach (int n in numeros)
{
    if (n > maior)
        maior = n;
    if (n < menor)
        menor = n;
    Console.Write(n + " ");
}


Console.WriteLine($"\nMaior: {maior} | Menor: {menor}");
