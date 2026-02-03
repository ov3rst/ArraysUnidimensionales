

void SalesWeek()
{
    double[] sales = new double[7];
    double totalSales = 0, maxValueSale = double.MinValue, avg;

    Console.WriteLine("\tBienvenido al sistema de calculo de ventas");
    Console.WriteLine("===========================================================");
    for (int i = 0; i < sales.Length; i++)
    {
        Console.Write($"\tIngrese el valor de las ventas del dia {i + 1}: ");
        sales[i] = double.Parse(Console.ReadLine()!);
        totalSales += sales[i];
        if (sales[i] > maxValueSale)
            maxValueSale = sales[i];
    }

    avg = totalSales / sales.Length;
    Console.WriteLine("===========================================================");
    Console.WriteLine($"\tEl total de ventas de la semana es: {totalSales}");
    Console.WriteLine($"\tEl promedio de ventas de la semana es: {Math.Round(avg, 2)}");
    Console.WriteLine($"\tEl valor maximo de venta en la semana es: {maxValueSale}");
    Console.ReadKey(true);
}

void CityTemperature()
{
    int[] temperature = new int[10];
    int maxTemp = int.MinValue, minTemp = int.MaxValue, daysAbove30 = 0, avg = 0;
    Console.WriteLine("\tBienvenidos al sistema de temperaturas");
    Console.WriteLine("===========================================================");

    for (int i = 0; i < temperature.Length; i++)
    {
        Console.Write($"\tIngrese la temperatura del dia {i + 1}: ");
        temperature[i] = int.Parse(Console.ReadLine()!);
        if (temperature[i] > maxTemp)
            maxTemp = temperature[i];
        if (temperature[i] < minTemp)
            minTemp = temperature[i];

        if (temperature[i] > 30)
            daysAbove30++;

        avg += temperature[i];
    }

    avg /= temperature.Length;
    Console.WriteLine("===========================================================");
    Console.WriteLine($"\tLa temperatura maxima registrada es: {maxTemp}");
    Console.WriteLine($"\tLa temperatura minima registrada es: {minTemp}");
    Console.WriteLine($"\tEl promedio de las temperaturas es: {avg}");
    Console.WriteLine($"\tLa cantidad de dias con temperatura mayor a 30 grados es: {daysAbove30}");
    Console.ReadKey(true);
}

void ReverseArray()
{
    int[] numbers = new int[6];
    Console.WriteLine("\tBienvenido al sistema de arreglo inverso");
    Console.WriteLine("===========================================================");
    for (int i = 0; i < numbers.Length; i++)
    {
        Console.Write($"\tIngrese el numero {i + 1}: ");
        numbers[i] = int.Parse(Console.ReadLine()!);
    }
    Console.WriteLine("===========================================================");
    Console.Write("\tEl arreglo en orden inverso es:");
    for (int i = numbers.Length - 1; i >= 0; i--)
    {
        Console.Write($"   {numbers[i]}");
    }
    Console.ReadKey(true);
}
