//средний уровень вар 5
Random rnd = new Random();
double[] data = new double[10];
for (int i = 0; i < data.Length; i++)
{
    data[i] = rnd.NextDouble() * 50;
}

Console.WriteLine($"Массив данных: {string.Join(", ", data.Select(x => x.ToString("F2")))}");
Console.WriteLine($"Среднее: {Average(data):F4}");
Console.WriteLine($"Дисперсия: {Variance(data):F4}");

double Average(double[] arr)
{
    double sum = 0;
    foreach (var x in arr) sum += x;
    return sum / arr.Length;
}

double Variance(double[] arr)
{
    double avg = Average(arr);
    double sum = 0;
    foreach (var x in arr) sum += (x - avg) * (x - avg);
    return sum / arr.Length;
}