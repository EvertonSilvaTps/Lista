
List<int> numeros = new List<int> { 4, 8, 90, 74, 66, 5, 4, 88, 66, 0, -4 ,6, 66};

int cont = 0;
foreach (int numero in numeros)
{
    Console.Write(numero + " ");

    if (numero == 66)
        cont++;
}

Console.WriteLine();

Console.WriteLine($"O número 66 apareceu {cont} vezes.");
