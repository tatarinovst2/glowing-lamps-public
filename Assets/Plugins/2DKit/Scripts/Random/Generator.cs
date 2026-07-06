using System.Collections.Generic;

namespace Kit.RNG
{
    public class Generator<T>
    {
        private List<T> _items;
        private List<T> _currentList;
        private int _currentIndex = 0;
        private T? _lastItem = default;
        private System.Random _rng;

        public Generator(List<T> input)
        {
            _items = new List<T>(input);
            _rng = new System.Random();
            ShuffleNextList();
        }

        public Generator(int max) : this(CreateRange(max)) { }

        private Generator(List<int> range)
        {
            _items = new List<T>(range.Count);
            foreach (int i in range)
            {
                _items.Add((T)(object)i);
            }
            _rng = new System.Random();
            ShuffleNextList();
        }

        private static List<int> CreateRange(int max)
        {
            List<int> range = new List<int>(max);
            for (int i = 0; i < max; i++)
            {
                range.Add(i);
            }
            return range;
        }

        private void ShuffleNextList()
        {
            _currentList = new List<T>(_items);
            if (_lastItem != null && _currentList.Count > 1)
            {
                int firstIndex = _rng.Next(_currentList.Count - 1) + 1;
                (_currentList[0], _currentList[firstIndex]) = (_currentList[firstIndex], _currentList[0]);
            }

            int n = _currentList.Count;
            while (n > 1)
            {
                n -= 1;
                int k = _rng.Next(n + 1);
                (_currentList[k], _currentList[n]) = (_currentList[n], _currentList[k]);
            }

            _currentIndex = 0;
            if (_currentList.Count > 0)
            {
                _lastItem = _currentList[^1];
            }
        }

        public T Next()
        {
            if (_currentIndex >= _currentList.Count)
            {
                ShuffleNextList();
            }

            return _currentList[_currentIndex++];
        }
    }
}
