using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.Pool;

namespace Kit.Spatial
{
    public interface ISpatialGridObject
    {
        Rect Bounds { get; }
    }

    public struct GridCell<T>
    {
        public List<T> Objects;

        public GridCell(int initialCapacity)
        {
            Objects = new List<T>(initialCapacity);
        }

        public void Add(T obj)
        {
            Objects.Add(obj);
        }

        public bool Remove(T obj)
        {
            return Objects.Remove(obj);
        }
    }

    public class SpatialGrid<T> where T : ISpatialGridObject
    {
        private readonly float _cellSize;
        private readonly int _rows;
        private readonly int _cols;
        private readonly float _originX;
        private readonly float _originY;
        private readonly GridCell<T>[] _grid;
        private readonly Dictionary<T, List<int>> _objectCellMap;

        private readonly ObjectPool<List<int>> _listPool; // To minimize GC allocations
        private readonly int _initialListCapacity = 20;

        public int Count => _objectCellMap.Count;

        public SpatialGrid(float width, float height, float cellSize, Vector2 center)
        {
            _cellSize = cellSize;
            _cols = Mathf.CeilToInt(width / cellSize);
            _rows = Mathf.CeilToInt(height / cellSize);
            _originX = center.x - (width / 2);
            _originY = center.y - (height / 2);

            _grid = new GridCell<T>[_rows * _cols];
            for (int i = 0; i < _grid.Length; i++)
            {
                _grid[i] = new GridCell<T>(10); // Assuming an initial capacity
            }

            _objectCellMap = new Dictionary<T, List<int>>();

            // Initialize the object pool
            _listPool = new ObjectPool<List<int>>(
                createFunc: () => new List<int>(_initialListCapacity),
                actionOnGet: (list) => list.Clear(),
                actionOnRelease: (list) => list.Clear(),
                actionOnDestroy: null,
                collectionCheck: false,
                defaultCapacity: 1000,
                maxSize: 5000
            );
        }

        public SpatialGrid(Vector2 minCorner, Vector2 maxCorner, float cellSize)
        {
            _cellSize = cellSize;
            float width = maxCorner.x - minCorner.x;
            float height = maxCorner.y - minCorner.y;
            _cols = Mathf.CeilToInt(width / cellSize);
            _rows = Mathf.CeilToInt(height / cellSize);
            _originX = minCorner.x;
            _originY = minCorner.y;

            _grid = new GridCell<T>[_rows * _cols];
            for (int i = 0; i < _grid.Length; i++)
            {
                _grid[i] = new GridCell<T>(10); // Assuming an initial capacity
            }

            _objectCellMap = new Dictionary<T, List<int>>();

            // Initialize the object pool
            _listPool = new ObjectPool<List<int>>(
                createFunc: () => new List<int>(_initialListCapacity),
                actionOnGet: (list) => list.Clear(),
                actionOnRelease: (list) => list.Clear(),
                actionOnDestroy: null,
                collectionCheck: false,
                defaultCapacity: 1000,
                maxSize: 5000
            );
        }

        public bool Contains(T obj)
        {
            return _objectCellMap.ContainsKey(obj);
        }

        public void Insert(T obj)
        {
            if (_objectCellMap.ContainsKey(obj))
            {
                Debug.LogWarning($"Object {obj} is already in the grid.");
                return;
            }

            var cells = GetCellIndicesForBounds(obj.Bounds);
            if (cells.Count == 0)
            {
                Debug.LogWarning($"Object {obj} is out of grid bounds and cannot be inserted.");
                ReturnListToPool(cells);
                return;
            }

            foreach (var cellIndex in cells)
            {
                _grid[cellIndex].Add(obj);
            }

            _objectCellMap[obj] = cells;
        }

        public void Remove(T obj)
        {
            if (_objectCellMap.TryGetValue(obj, out var cells))
            {
                foreach (var cellIndex in cells)
                {
                    _grid[cellIndex].Remove(obj);
                }

                _objectCellMap.Remove(obj);
                ReturnListToPool(cells);
            }
        }

        private readonly List<int> _cellsToAdd = new(1000);
        private readonly List<int> _cellsToRemove = new(1000);

        public void UpdatePosition(T obj)
        {
            if (!_objectCellMap.TryGetValue(obj, out var oldCells))
            {
                Insert(obj);
                return;
            }

            var newCells = GetCellIndicesForBounds(obj.Bounds);

            _cellsToAdd.Clear();
            _cellsToRemove.Clear();

            // Find cells to add
            foreach (var cellIndex in newCells)
            {
                if (!oldCells.Contains(cellIndex))
                    _cellsToAdd.Add(cellIndex);
            }

            // Find cells to remove
            foreach (var cellIndex in oldCells)
            {
                if (!newCells.Contains(cellIndex))
                    _cellsToRemove.Add(cellIndex);
            }

            // Add to new cells
            foreach (var cellIndex in _cellsToAdd)
            {
                _grid[cellIndex].Add(obj);
                oldCells.Add(cellIndex);
            }

            // Remove from old cells
            foreach (var cellIndex in _cellsToRemove)
            {
                _grid[cellIndex].Remove(obj);
                oldCells.Remove(cellIndex);
            }

            if (oldCells.Count == 0)
            {
                _objectCellMap.Remove(obj);
                Debug.LogWarning($"Object {obj} moved out of grid bounds and was removed.");
                ReturnListToPool(oldCells);
            }
        }

        public List<T> QueryRange(Rect queryBounds)
        {
            var cells = GetCellIndicesForBounds(queryBounds);
            List<T> results = new List<T>();

            foreach (var cellIndex in cells)
            {
                var cell = _grid[cellIndex];
                foreach (var obj in cell.Objects)
                {
                    if (queryBounds.Overlaps(obj.Bounds))
                    {
                        results.Add(obj);
                    }
                }
            }

            // Return the cell indices to the pool
            ReturnListToPool(cells);

            // Optionally remove duplicates if objects can be in multiple cells
            return results.Distinct().ToList();
        }

        public List<T> QueryAll()
        {
            return _objectCellMap.Keys.ToList();
        }

        public List<T> QueryPoint(Vector2 point)
        {
            int cellIndex = GetCellIndex(point);
            if (cellIndex != -1)
            {
                return new List<T>(_grid[cellIndex].Objects);
            }

            return new List<T>();
        }

        private List<int> GetCellIndicesForBounds(Rect bounds)
        {
            int minX = Mathf.FloorToInt((bounds.xMin - _originX) / _cellSize);
            int minY = Mathf.FloorToInt((bounds.yMin - _originY) / _cellSize);
            int maxX = Mathf.FloorToInt((bounds.xMax - _originX) / _cellSize);
            int maxY = Mathf.FloorToInt((bounds.yMax - _originY) / _cellSize);

            minX = Mathf.Clamp(minX, 0, _cols - 1);
            minY = Mathf.Clamp(minY, 0, _rows - 1);
            maxX = Mathf.Clamp(maxX, 0, _cols - 1);
            maxY = Mathf.Clamp(maxY, 0, _rows - 1);

            List<int> cellIndices = GetListFromPool();

            for (int y = minY; y <= maxY; y++)
            {
                int rowOffset = y * _cols;
                for (int x = minX; x <= maxX; x++)
                {
                    cellIndices.Add(rowOffset + x);
                }
            }

            return cellIndices;
        }

        private int GetCellIndex(Vector2 point)
        {
            int x = Mathf.FloorToInt((point.x - _originX) / _cellSize);
            int y = Mathf.FloorToInt((point.y - _originY) / _cellSize);

            if (x >= 0 && x < _cols && y >= 0 && y < _rows)
            {
                return y * _cols + x;
            }

            return -1;
        }

        public override string ToString()
        {
            StringBuilder sb = new StringBuilder();

            sb.AppendLine("Spatial Grid");
            sb.AppendLine($"Rows: {_rows}, Cols: {_cols}, Cell Size: {_cellSize}");
            sb.AppendLine($"Origin: ({_originX}, {_originY})");
            sb.AppendLine("Grid:");

            for (int y = 0; y < _rows; y++)
            {
                for (int x = 0; x < _cols; x++)
                {
                    int cellIndex = y * _cols + x;
                    sb.Append(_grid[cellIndex].Objects.Count);
                    sb.Append(" ");
                }

                sb.AppendLine();
            }

            return sb.ToString();
        }

        // Object Pool Helper Methods
        private List<int> GetListFromPool()
        {
            return _listPool.Get();
        }

        private void ReturnListToPool(List<int> list)
        {
            _listPool.Release(list);
        }
    }
}
