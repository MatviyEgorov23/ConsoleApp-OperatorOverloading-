using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_OperatorOverloading_2
{
    public class City
    {
        // Приватні поля
        private string name;
        private int population;

        // Властивості
        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public int Population
        {
            get { return population; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Кількість мешканців не може бути від’ємною.");
                population = value;
            }
        }

        // Конструктор
        public City(string name, int population)
        {
            Name = name;
            Population = population;
        }

        // ==========================
        //    Оператор "+"
        // ==========================
        public static City operator +(City city, int amount)
        {
            return new City (city.Name, city.Population + amount);
        }

        // ==========================
        //    Оператор "-"
        // ==========================
        public static City operator -(City city, int amount)
        {
            return new City(city.Name, city.Population - amount);
        }

        // ==========================
        //   Порівняння ==
        // ==========================
        public static bool operator ==(City a, City b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null)) return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;

            return a.Population == b.Population;
        }

        public static bool operator !=(City a, City b)
        {
            return !(a == b);
        }

        // ==========================
        //   Порівняння < >
        // ==========================
        public static bool operator <(City a, City b)
        {
            return a.Population < b.Population;
        }

        public static bool operator >(City a, City b)
        {
            return a.Population > b.Population;
        }

        // Перевизначення Equals і GetHashCode
        public override bool Equals(object obj)
        {
            if (obj is City other)
                return this.Population == other.Population;

            return false;
        }

        public override int GetHashCode()
        {
            return Population.GetHashCode();
        }

        // Для зручного виводу
        public override string ToString()
        {
            return $"{Name}: населення {Population} ос.";
        }
    }
}