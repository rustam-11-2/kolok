namespace kolok
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Создание автопарка
            CarFleet fleet = new CarFleet("Городской автопарк");
            fleet.AddCar(new Car("Toyota Camry", 180, 150, BodyType.Sedan));
            fleet.AddCar(new Car("Lada Granta", 160, 90, BodyType.Sedan));
            fleet.AddCar(new Car("Ford Focus", 190, 125, BodyType.Hatchback));
            fleet.AddCar(new Car("BMW X5", 240, 300, BodyType.SUV));
            fleet.AddCar(new Car("Ferrari", 330, 500, BodyType.Sedan));
            fleet.AddCar(new Car("Rolls-Royce", 250, 400, BodyType.Limousine));

            // 1. Анализ ВСЕХ автомобилей
            var fullAnalysis = fleet.Analyze();
            Console.WriteLine("АНАЛИЗ ВСЕГО АВТОПАРКА:");
            Console.WriteLine($"Всего авто: {fullAnalysis.TotalCars}");

            // 2. Анализ только СЕДАНОВ
            var sedanAnalysis = fleet.Analyze(car => car.BodyType == BodyType.Sedan);
            Console.WriteLine("\nАНАЛИЗ СЕДАНОВ:");
            Console.WriteLine($"Седанов: {sedanAnalysis.TotalCars}");
            Console.WriteLine($"Средняя мощность седанов: {sedanAnalysis.AveragePower} л.с.");

            // 3. Анализ автомобилей с МОЩНОСТЬЮ выше 200 л.с.
            var powerfulAnalysis = fleet.Analyze(car => car.EnginePower > 200);
            Console.WriteLine("\nАНАЛИЗ МОЩНЫХ АВТО (>200 л.с.):");
            Console.WriteLine($"Мощных авто: {powerfulAnalysis.TotalCars}");
            Console.WriteLine($"Макс. скорость среди мощных: {powerfulAnalysis.MaxSpeedInFleet} км/ч");

            // 4. Анализ автомобилей со СКОРОСТЬЮ выше 200 км/ч
            var fastAnalysis = fleet.Analyze(car => car.MaxSpeed > 200);
            Console.WriteLine("\nАНАЛИЗ БЫСТРЫХ АВТО (>200 км/ч):");
            Console.WriteLine($"Быстрых авто: {fastAnalysis.TotalCars}");

            // 5. Анализ автомобилей определенной МАРКИ
            var toyotaAnalysis = fleet.Analyze(car => car.Brand.Contains("Toyota"));
            Console.WriteLine("\nАНАЛИЗ TOYOTA:");
            Console.WriteLine($"Toyota в парке: {toyotaAnalysis.TotalCars}");

            // 6. Комбинированный фильтр - СЕДАНЫ с МОЩНОСТЬЮ > 100 л.с.
            var comboAnalysis = fleet.Analyze(car => car.BodyType == BodyType.Sedan && car.EnginePower > 100);
            Console.WriteLine("\nАНАЛИЗ МОЩНЫХ СЕДАНОВ:");
            Console.WriteLine($"Мощных седанов: {comboAnalysis.TotalCars}");
        }
    }
}
