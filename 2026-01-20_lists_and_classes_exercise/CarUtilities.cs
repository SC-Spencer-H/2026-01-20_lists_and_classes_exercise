using System;
using System.Collections.Generic;
using System.Text;
using Classes;

namespace Tools
{
    static internal class CarUtilities
    {
        public static void DisplayCar(Car car)
        {
            Console.WriteLine($"Model: {car.model} | Speed: {car.speed}");
        }

        public static Car CreateCar()
        {
            Console.WriteLine("Enter car model: ");
            string input = Console.ReadLine();
            Car car = new Car(input);
            return car;
        }
    }
}
