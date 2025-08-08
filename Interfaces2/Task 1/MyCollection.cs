using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces2
{
    internal class MyCollection<T> : IEnumerable<T>
    {
        private readonly List<T> _list = new List<T>();
        public void Add(T item) => _list.Add(item);

        // Indexer to access elements by index
        public T this[int index]
        {
            get
            {
                if (index < 0 || index >= _list.Count)
                    throw new IndexOutOfRangeException("Index out of range");
                return _list[index];
            }
            set
            {
                if (index < 0 || index >= _list.Count)
                    throw new IndexOutOfRangeException("Index out of range");
                _list[index] = value;
            }
        }

        // Sort method to sort the collection
        public void Sort(IComparer<T> comparer)
        {
            if (comparer == null) throw new ArgumentNullException(nameof(comparer));
            _list.Sort(comparer);
        }

        // GetEumerator methods
        public IEnumerator<T> GetEnumerator()
        {
            foreach(var item in _list)
                yield return item;
        }
        // public IEnumerator<T> GetEnumerator() => new MyEnumerator(this);
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();


        public class MyEnumerator(MyCollection<T> parent) : IEnumerator<T>
        {
            private readonly MyCollection<T> _parent = parent;
            private int _index = -1;

            public T Current
            {
                get
                {
                    if (_index < 0 || _index >= _parent._list.Count)
                        throw new IndexOutOfRangeException();
                    return _parent._list[_index];
                }
            }
            object IEnumerator.Current => Current!;

            public bool MoveNext()
            {
                _index++;
                return _index < _parent._list.Count;
            }

            public void Reset() => _index = -1;

            public void Dispose()
            {
                // No resourses to release
            }
        }
    }
}
