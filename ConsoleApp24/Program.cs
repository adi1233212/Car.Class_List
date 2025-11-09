using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp24
{
    internal class Program
    {
        static void Main(string[] args)
        {

            List<Car> cars = new List<Car>()
            {
                new Car("123ABC", 5, false, 95000, "Red", new DateTime(2020, 5, 12), 1),
                new Car("456DEF", 2, true, 250000, "Blue", new DateTime(2023, 3, 25), 1),
                new Car("789GHI", 7, false, 180000, "Black", new DateTime(2021, 11, 5), 2),
                new Car("321JKL", 4, false, 75000, "White", new DateTime(2019, 6, 10), 3),
                new Car("654MNO", 5, true, 310000, "Yellow", new DateTime(2024, 1, 15), 1),
                new Car("987PQR", 2, true, 270000, "Green", new DateTime(2022, 9, 8), 1),
                new Car("159STU", 5, false, 120000, "Silver", new DateTime(2020, 4, 20), 2),
                new Car("753VWX", 4, false, 88000, "Gray", new DateTime(2018, 2, 17), 3),
                new Car("852YZA", 5, false, 99000, "Orange", new DateTime(2021, 12, 1), 2),
                new Car("951BCD", 2, true, 320000, "Red", new DateTime(2023, 8, 30), 1)
            };

            Console.WriteLine("List of all cars:");
            foreach (Car car in cars)
                Console.WriteLine(car);
            Console.WriteLine();

            Console.WriteLine($"A. Total number of cars: {cars.Count}");

            int sportsCarsCount = 0;
            foreach (Car car in cars)
                if (car.IsSports)
                    sportsCarsCount++;
            Console.WriteLine($"B. Number of sports cars: {sportsCarsCount}");

            List<Car> carsAfter2020 = new List<Car>();
            foreach (Car car in cars)
                if (car.ManufactureDate.Year > 2020)
                    carsAfter2020.Add(car);
            Console.WriteLine($"C. Cars manufactured after 2020 ({carsAfter2020.Count}):");
            foreach (Car car in carsAfter2020)
                Console.WriteLine("   " + car);

            bool hasMoreThan6Seats = false;
            foreach (Car car in cars)
                if (car.Seats > 6)
                {
                    hasMoreThan6Seats = true;
                    break;
                }
            Console.WriteLine($"D. Is there a car with more than 6 seats? {hasMoreThan6Seats}");

            bool hasMoreThan6SeatsAndHand3 = false;
            foreach (Car car in cars)
                if (car.Seats > 6 && car.Hand <= 3)
                {
                    hasMoreThan6SeatsAndHand3 = true;
                    break;
                }
            Console.WriteLine($"E. Is there a car with more than 6 seats and hand ≤ 3? {hasMoreThan6SeatsAndHand3}");

            double totalPrice = 0;
            foreach (Car car in cars)
                totalPrice += car.Price;
            double avgPrice = totalPrice / cars.Count;
            Console.WriteLine($"F. Average price of all cars: {avgPrice:N0}₪");

            double totalRedPrice = 0;
            int redCount = 0;
            foreach (Car car in cars)
                if (car.Color.ToLower() == "red")
                {
                    totalRedPrice += car.Price;
                    redCount++;
                }
            double avgRedPrice = redCount > 0 ? totalRedPrice / redCount : 0;
            Console.WriteLine($"G. Average price of red cars: {avgRedPrice:N0}₪");

            double maxPrice = 0;
            foreach (Car car in cars)
                if (car.Price > maxPrice)
                    maxPrice = car.Price;
            Console.WriteLine($"H. Maximum car price: {maxPrice:N0}₪");

            double maxSportPrice = 0;
            foreach (Car car in cars)
                if (car.IsSports && car.Price > maxSportPrice)
                    maxSportPrice = car.Price;
            Console.WriteLine($"I. Maximum price among sports cars: {maxSportPrice:N0}₪");

            double maxSportFirstHand = 0;
            foreach (Car car in cars)
                if (car.IsSports && car.Hand == 1 && car.Price > maxSportFirstHand)
                    maxSportFirstHand = car.Price;
            Console.WriteLine($"J. Maximum price among first-hand sports cars: {maxSportFirstHand:N0}₪");

        }
    }
}
