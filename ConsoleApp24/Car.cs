using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp24
{
    internal class Car
    {

        private string carId;
        private int seats;
        private bool isSports;
        private double price;
        private string color;
        private DateTime manufactureDate;
        private int hand;

        public Car(string carId, int seats, bool isSports, double price, string color, DateTime manufactureDate, int hand)
        {
            this.carId = carId;
            this.seats = seats;
            this.isSports = isSports;
            this.price = price;
            this.color = color;
            this.manufactureDate = manufactureDate;
            this.hand = hand;
        }

        public string CarId { get => carId; set => carId = value; }
        public int Seats { get => seats; set => seats = value; }
        public bool IsSports { get => isSports; set => isSports = value; }
        public double Price { get => price; set => price = value; }
        public string Color { get => color; set => color = value; }
        public DateTime ManufactureDate { get => manufactureDate; set => manufactureDate = value; }
        public int Hand { get => hand; set => hand = value; }

        public override string ToString()
        {
            return $"ID: {carId}, Seats: {seats}, Sports: {isSports}, Price: {price:N0}₪, " + $"Color: {color}, Year: {manufactureDate.Year}, Hand: {hand}";
        }
    }
}
