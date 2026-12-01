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
                sb.Append($"{i + 1}. {cars[i]}");
                if (i < cars.Count - 1)
                    sb.AppendLine();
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
            IEnumerable<Car> filteredCars = filter == null ? cars : cars.Where(filter);
            var carsList = filteredCars.ToList();

            if (carsList.Count == 0)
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
                TotalCars = carsList.Count,
                AveragePower = Math.Round(carsList.Average(c => c.EnginePower), 1),
                MaxSpeedInFleet = carsList.Max(c => c.MaxSpeed)
            };
        }
    }
}
