using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kolok
{
    public class CarFleet : IEnumerator, IEnumerable
    {
        int ind = -1;
        public string Name { get; }

        public object Current => cars[ind];

        List<Car> cars = new List<Car>();

        public CarFleet(string name)
        {
            Name = name;
        }

        public void AddCar(Car car)
        {
            cars.Add(car);
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine($"Автопарк: {Name}");

            for (int i = 0; i < cars.Count; i++)
            {
                sb.AppendLine($"{i + 1}. {cars[i]}");
            }

            return sb.ToString();
        }

        public bool MoveNext()
        {
            ind++;
            if(ind >= cars.Count)
                return false;
            else
                return true;
        }

        public void Reset()
        {
            ind = -1;
        }

        public IEnumerator GetEnumerator()
        {
            Reset();
            return this;
        }

        public FleetAnalysisResult Analyze(Func<Car, bool> filter = null)
        {
            int count = 0;
            double totalPower = 0;
            double maxSpeed = 0;

            foreach (Car car in cars)
            {
                if (filter == null || filter(car))
                {
                    count++;
                    totalPower += car.EnginePower;

                    if (car.MaxSpeed > maxSpeed)
                    {
                        maxSpeed = car.MaxSpeed;
                    }
                }
            }

            if (count == 0)
            {
                return new FleetAnalysisResult
                {
                    TotalCars = 0,
                    AveragePower = 0,
                    MaxSpeedInFleet = 0
                };
            }

            return new FleetAnalysisResult
            {
                TotalCars = count,
                AveragePower = Math.Round(totalPower / count, 1),
                MaxSpeedInFleet = maxSpeed
            };
        }

    }
}
