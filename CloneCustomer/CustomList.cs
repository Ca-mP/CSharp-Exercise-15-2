using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CloneCustomer
{
    internal class CustomList<T> : IEnumerable<T>
    {
        private List<T> _list = new();
        public int Count => _list.Count();

        public T this[int i]
        {
            get => _list[i];
        }
        public CustomList<T> Add(T item)
        {
            _list.Add(item);
            return this;
        }

        public IEnumerator<T> GetEnumerator()
        {
            return _list.GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return ((IEnumerator)_list.GetEnumerator());
        }
    }
}
