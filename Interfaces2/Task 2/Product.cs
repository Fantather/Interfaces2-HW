using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces2.Task_2
{
    internal class Product(string name, DateTime date, decimal price) : IComparable<Product>, ICloneable, IEquatable<Product>
    {
        public string Name { get; set; } = name;
        public DateTime Date { get; set; } = date;
        public decimal Price { get; set; } = price;

        public override string ToString()
        {
            StringBuilder result = new StringBuilder();
            result.Append($"Product: {Name}\n");
            result.Append($"Date: {Date.ToShortDateString()}\n");
            result.Append($"Price: {Price}\n");
            return result.ToString();
        }

        // IComparable
        public int CompareTo(Product? other)
        {
            if ( other == null ) return 1;
            return Price.CompareTo( other.Price );
        }

        // IEquatable and Equal, GetHashCode
        public bool Equals(Product? other)
        {
            if ( other == null ) return false;
            return Price.Equals( other.Price );
        }

        public override bool Equals(object? obj) => Equals(obj as Product);
        public override int GetHashCode() => Price.GetHashCode();

        // IClonable
        public object Clone() => new Product(Name, Date, Price);
    }
}
