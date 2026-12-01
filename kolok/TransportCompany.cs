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

        public List<Car> FilterSportsCars()
        {
            List<Car> cars = new List<Car>();

            foreach(CarFleet fleet in carFleets)
            {
                foreach(Car car in fleet)
                {
                    if(car.MaxSpeed > 250)
                        cars.Add(car);
                }
            }

            return cars;
        }



    }
}
