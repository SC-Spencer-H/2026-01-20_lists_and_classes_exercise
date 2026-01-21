using Classes;
using Tools;

public class Program
{
    static void Main()
    {
        List<Car> Cars = new List<Car>();

        for (int i = 0; i < 3; i++)
        {
            Cars.Add(CarUtilities.CreateCar());
        }

        Console.WriteLine();
        Console.WriteLine("Cars in garage: ");
        foreach (Car car in Cars)
        {
            Console.WriteLine(car.model);
        }
    }
}