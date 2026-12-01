using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kolok
{
    public enum BodyType
    {
        Sedan,
        StationWagon,
        Hatchback,
        Limousine,
        SUV
    }
    public class Car
    {
        static int counter = 0;
        public string Brand { get; set; }
        public double MaxSpeed { get; set; }
        public double EnginePower { get; set; }
        public BodyType BodyType { get; set; }

        public Car()
        {
            char letter = (char)('A' + counter);
            counter++;
            Brand = letter.ToString();
            MaxSpeed = 180;
            EnginePower = 120;
            BodyType = BodyType.Sedan;
        }

        public Car(string brand, double maxSpeed, double power, BodyType bodyType)
        {
            Brand = brand;
            MaxSpeed = maxSpeed;
            EnginePower = power;
            BodyType = bodyType;
        }

        public void Upgrade()
        {
            this.MaxSpeed += MaxSpeed * 0.1;
            this.EnginePower += EnginePower * 0.15;
        }

        public override string ToString()
        {
            return $"Марка: {Brand}, Кузов: {BodyType}, Макс. скорость: {MaxSpeed} км/ч, Мощность: {EnginePower} л.с.";
        }
    }
}
