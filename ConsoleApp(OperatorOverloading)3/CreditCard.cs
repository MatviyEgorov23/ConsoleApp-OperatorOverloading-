using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp_OperatorOverloading_3
{
    public class CreditCard
    {
        // Приватні поля
        private string cardNumber;
        private int cvc;
        private decimal balance;

        // Властивості
        public string CardNumber
        {
            get { return cardNumber; }
            set { cardNumber = value; }
        }

        public int CVC
        {
            get { return cvc; }
            set
            {
                if (value < 100 || value > 999)
                    throw new ArgumentException("CVC повинен складатися з 3 цифр.");
                cvc = value;
            }
        }

        public decimal Balance
        {
            get { return balance; }
            set
            {
                if (value < 0)
                    throw new ArgumentException("Баланс не може бути від’ємним.");
                balance = value;
            }
        }

        // Конструктор
        public CreditCard(string cardNumber, int cvc, decimal balance)
        {
            CardNumber = cardNumber;
            CVC = cvc;
            Balance = balance;
        }

        // ==========================
        //   Оператор "+"
        // ==========================
        public static CreditCard operator +(CreditCard card, decimal amount)
        {
            return new CreditCard(card.CardNumber, card.CVC, card.Balance + amount);
        }

        // ==========================
        //   Оператор "-"
        // ==========================
        public static CreditCard operator -(CreditCard card, decimal amount)
        {
            return new CreditCard(card.CardNumber, card.CVC, card.Balance - amount);
        }

        // ==========================
        //   Порівняння == та !=
        //   Порівнюємо CVC !!!
        // ==========================
        public static bool operator ==(CreditCard a, CreditCard b)
        {
            if (ReferenceEquals(a, null) && ReferenceEquals(b, null)) return true;
            if (ReferenceEquals(a, null) || ReferenceEquals(b, null)) return false;

            return a.CVC == b.CVC;
        }

        public static bool operator !=(CreditCard a, CreditCard b)
        {
            return !(a == b);
        }

        // ==========================
        //   Порівняння суми < >
        // ==========================
        public static bool operator <(CreditCard a, CreditCard b)
        {
            return a.Balance < b.Balance;
        }

        public static bool operator >(CreditCard a, CreditCard b)
        {
            return a.Balance > b.Balance;
        }

        // Перевизначення Equals та GetHashCode
        public override bool Equals(object obj)
        {
            if (obj is CreditCard other)
            {
                return this.CVC == other.CVC;
            }
            return false;
        }

        public override int GetHashCode()
        {
            return CVC.GetHashCode();
        }

        // Для читабельного виводу
        public override string ToString()
        {
            return $"Картка: {CardNumber}, CVC: {CVC}, Баланс: {Balance} грн";
        }
    }
}
