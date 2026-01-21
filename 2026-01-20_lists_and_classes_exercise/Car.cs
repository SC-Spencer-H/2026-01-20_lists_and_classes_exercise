using System;
using System.Collections.Generic;
using System.Text;

namespace Classes
{
    public class Car
    {
        public string model { get; set; }
        public int speed { get; set; }

        public Car(string model)
        {
            this.model = model;
            speed = 0;
        }

        public void Accelerate()
        {
            speed += 10;
        }

        public void Brake()
        {
            speed -= 10;
        }
    }
}
