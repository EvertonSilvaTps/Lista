List<double> notas = new List<double>();
int n = 0;
double s = 0;

do
{
    Console.Write($"Nota {n+1}: ");
    notas.Add(double.Parse(Console.ReadLine()));

    s += notas[n];
    n++;
    


}  while (notas.Count != 10);

double mediaNotas = s / notas.Count;

Console.WriteLine(mediaNotas);