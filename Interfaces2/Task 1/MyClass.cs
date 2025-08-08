using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces2
{
    internal class MyClass(int id)
    {
        public int Id { get; set; } = id;

        public static implicit operator MyClass(int id) => new(id);

        public override string ToString() => Id.ToString();
    }
}
