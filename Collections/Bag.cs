using System.Collections;

namespace Collections
{
    internal class Bag<T> : IEnumerable<T> where T : notnull
    {
        // Mapping from element to index
        private readonly Dictionary<T, int> _set;

        // List of unique elements in the order they were added along with the number of times they were added to the collection 
        private readonly List<(T item, int count)> _list;

        public Bag()
        {
            _set = [];
            _list = [];
        }

        public int Count => _list.Count;

        public T this[int index] => _list[index].item;

        public bool Add(T item)
        {
            if (_set.TryGetValue(item, out int index))
            {
                _list[index] = (item, _list[index].count + 1);
                return false;
            }
            else
            {
                _set[item] = _list.Count;
                _list.Add((item, 1));
                return true;
            }
        }

        public void AddRange(IEnumerable<T> items)
        {
            foreach (var item in items)
            {
                Add(item);
            }
        }

        public bool Remove(T item)
        {
            if (_set.TryGetValue(item, out int index))
            {
                if (_list[index].count > 1)
                {
                    _list[index] = (item, _list[index].count - 1);
                }
                else
                {
                    _set.Remove(item);

                    // Move the last element to the removed element's position
                    var last = _list[_list.Count - 1];
                    _list[index] = last;
                    _set[last.item] = index;
                    
                    _list.RemoveAt(_list.Count - 1);
                }
                return true;
            }
            return false;
        }

        public bool RemoveAll(T item)
        {
            if (_set.TryGetValue(item, out int index))
            {
                _set.Remove(item);

                // Move the last element to the removed element's position
                var last = _list[_list.Count - 1];
                _list[index] = last;
                _set[last.item] = index;

                _list.RemoveAt(_list.Count - 1);
                return true;
            }
            return false;
        }

        public int GetCount(T item)
        {
            if (_set.TryGetValue(item, out int index))
            {
                return _list[index].count;
            }
            return 0;
        }

        public IEnumerator<T> GetEnumerator()
        {
            return _list.Select(x => x.item).GetEnumerator();
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }
}