using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_OperatorOverloading_
{
    public class Spivrobitnyk
    {
        private string name;
        private decimal salary;

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public decimal Salary
        {
            get { return salary; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Зарплата не може бути від’ємною.");
                salary = value;
            }
        }

        public Spivrobitnyk(string name, decimal salary)
        {
            Name = name;
            Salary = salary;
        }

        //    Перевантаження "+"

        public static Spivrobitnyk operator +(Spivrobitnyk emp, decimal amount)
        {
            return new Spivrobitnyk(emp.Name, emp.Salary + amount);
        }


        //    Перевантаження "-"

        public static Spivrobitnyk operator -(Spivrobitnyk emp, decimal amount)
        {
            return new Spivrobitnyk(emp.Name, emp.Salary - amount);
        }


        //   Оператори порівняння
        public static bool operator ==(Spivrobitnyk a, Spivrobitnyk b)
        {
            // Перевірка на null
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null)) return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;

            return a.Salary == b.Salary;
        }

        public static bool operator !=(Spivrobitnyk a, Spivrobitnyk b)
        {
            return !(a == b);
        }

        public static bool operator <(Spivrobitnyk a, Spivrobitnyk b)
        {
            return a.Salary < b.Salary;
        }

        public static bool operator >(Spivrobitnyk a, Spivrobitnyk b)
        {
            return a.Salary > b.Salary;
        }

        // Перевизначення Equals та GetHashCode
        public override bool Equals(object obj)
        {
            if (obj is Spivrobitnyk other)
            {
                return this.Salary == other.Salary;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return Salary.GetHashCode();
        }

        public override string ToString()
        {
            return $"{Name}, зарплата: {Salary} грн";
        }
    }
}
