using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace kolok
{
    internal class TransportCompany
    {
        List<CarFleet> carFleets = new List<CarFleet>();

        public void AddFleet(CarFleet fleet)
        {
            carFleets.Add(fleet);
        }

        public List<Car> FilterSportsCars()
        {
            List<Car> cars = new List<Car>();

            foreach (CarFleet fleet in carFleets)
            {
                foreach (Car car in fleet)
                {
                    if (car.MaxSpeed > 250)
                        cars.Add(car);
                }
            }

            return cars;
        }

        public List<CarFleet> FilterEcoCars()
        {
            List<CarFleet> result = new List<CarFleet>();

            foreach (CarFleet fleet in carFleets)
            {
                foreach (Car car in fleet)
                {
                    if (car.EnginePower < 100)
                    {
                        result.Add(fleet);
                    }
                }
            }

            return result;
        }

        public List<Car> FilterLuxuryCars()
        {
            List<Car> result = new List<Car>();

            foreach (CarFleet fleet in carFleets)
            {
                foreach (Car car in fleet)
                {
                    if (car.BodyType == BodyType.Limousine)
                    {
                        result.Add(car);
                    }
                }
            }

            return result;
        }

        public List<CarFleet> FilterOldFleet()
        {
            List<CarFleet> result = new List<CarFleet>();

            foreach (CarFleet fleet in carFleets)
            {
                foreach (Car car in fleet)
                {
                    if (car.EnginePower < 120 && car.MaxSpeed < 160)
                    {
                        result.Add(fleet);
                        break;
                    }
                }
            }

            return result;
        }
    }
}
