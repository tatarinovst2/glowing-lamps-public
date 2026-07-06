using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Kit.UI
{
    public enum StackDirection
    {
        Left,
        Right,
        Up,
        Down,
        CenterHorizontal,
        CenterVertical
    }

    public enum StackType
    {
        Horizontal,
        Vertical,
        Tiled
    }

    public enum SideAnchor
    {
        None,
        Positive,
        Negative
    }

    public class UIStack : MonoBehaviour, IStackable
    {
        public Transform Transform => transform;
        public GameObject GameObject => gameObject;

        [SerializeField, Tooltip("Objects to arrange. Each must implement IStackable.")]
        private List<GameObject> _stackableObjects = new();

        [Header("Layout")]
        [SerializeField, Tooltip("Direction of growth for the overall layout. For Tiled, this is the wrap direction (rows if Up/Down/CenterVertical, columns if Left/Right/CenterHorizontal).")]
        private StackDirection _direction;

        [SerializeField, Tooltip("If enabled, places the very first active element at the edge implied by Direction (half-size offset).")]
        private bool _anchorTheFirstStackable;

        [Header("Side Anchoring")]
        [SerializeField, Tooltip("Anchors each element to one side on the secondary axis (perpendicular to Direction).")]
        private SideAnchor _sideAnchor;

        [SerializeField, Tooltip("If enabled, the side anchor aligns to 0 on the secondary axis. Otherwise, to the stack's edge.")]
        private bool _sideAnchorToZero;

        [Header("Spacing")]
        [SerializeField, Tooltip("Spacing between neighbors on the primary axis.")]
        private float _spacing;

        [SerializeField, Tooltip("If enabled, spacing may shrink to fit within Max Length for linear stacks.")]
        private bool _limitLength;

        [SerializeField, Tooltip("Maximum total length on the primary axis for linear stacks when Limit Length is enabled.")]
        private float _maxLength;

        [Header("Dynamic")]
        [SerializeField, Tooltip("If enabled, apply transient offsets when removing elements to create a snappy motion for linear stacks.")]
        private bool _isDynamic;

        [SerializeField, Tooltip("Multiplier for dynamic offset decay speed.")]
        private float _dynamicFactor = 1f;

        [Header("Tiled")]
        [SerializeField, Tooltip("Enable tiled layout. Wrap direction is taken from Direction. Primary direction inside each row/column is controlled by Tiled Primary Direction.")]
        private bool _useTiled = false;

        [SerializeField, Min(1), Tooltip("Maximum number of elements per row (if wrapping vertically) or per column (if wrapping horizontally).")]
        private int _tiledPrimaryCount = 1;

        [SerializeField, Tooltip("Growth direction within a row/column for Tiled. Use Left/Right/CenterHorizontal for rows (Up/Down/CenterVertical for columns).")]
        private StackDirection _tiledPrimaryDirection = StackDirection.Right;

        [SerializeField, Tooltip("Spacing between rows/columns in Tiled. If negative, uses Spacing value.")]
        private float _tiledSecondarySpacing = -1f;

        private readonly List<IStackable> _stackables = new();
        private readonly Dictionary<int, float> _dynamicOffsetDictionary = new();
        private float _currentSpacing;

        private StackType StackType =>
            _useTiled
                ? StackType.Tiled
                : (_direction is StackDirection.Left or StackDirection.Right or StackDirection.CenterHorizontal
                    ? StackType.Horizontal
                    : StackType.Vertical);

        public event IStackable.OnStackablesChanged OnStackablesChangedEvent;

        public void AddStackable(GameObject stackableObject)
        {
            IStackable stackable = stackableObject.GetComponent<IStackable>();
            if (stackable is null)
            {
                Debug.LogError("Stackable object " + stackableObject.name + " does not implement IStackable");
                return;
            }

            _stackableObjects.Add(stackableObject);
            stackableObject.transform.SetParent(transform);

            _stackables.Add(stackable);
            stackable.OnStackablesChangedEvent += OnStackablesChanged;

            if (stackable.GameObject.TryGetComponent(out UIFromStackRemovalScript uiTextFromStackRemovalScript))
            {
                uiTextFromStackRemovalScript.RemoveFromStackEvent += RemoveStackable;
            }

            OnStackablesChanged();
        }

        public void RemoveStackable(GameObject stackableObject)
        {
            IStackable stackable = stackableObject.GetComponent<IStackable>();
            if (stackable is null)
            {
                Debug.LogError("Stackable object " + stackableObject.name + " does not implement IStackable");
                return;
            }

            if (_isDynamic && StackType != StackType.Tiled && _stackables.Count > 1)
            {
                int index = _stackableObjects.IndexOf(stackableObject);
                if (index < _stackables.Count - 1)
                {
                    if (StackType == StackType.Vertical)
                    {
                        AddDynamicOffset(index,
                            stackable.GetHeight() * 0.5f + _spacing + _stackables[index + 1].GetHeight() * 0.5f);
                    }
                    else
                    {
                        AddDynamicOffset(index,
                            stackable.GetWidth() * 0.5f + _spacing + _stackables[index + 1].GetWidth() * 0.5f);
                    }
                }
            }

            _stackableObjects.Remove(stackableObject);

            _stackables.Remove(stackable);
            stackable.OnStackablesChangedEvent -= OnStackablesChanged;

            if (stackable.GameObject.TryGetComponent(out UIFromStackRemovalScript uiTextFromStackRemovalScript))
            {
                uiTextFromStackRemovalScript.RemoveFromStackEvent -= RemoveStackable;
            }

            OnStackablesChanged();
        }

        private void Awake()
        {
            foreach (GameObject stackableObject in _stackableObjects)
            {
                if (stackableObject.TryGetComponent(out IStackable stackable))
                {
                    _stackables.Add(stackable);
                }
                else
                {
                    Debug.LogError("Stackable object " + stackableObject.name + " does not implement IStackable");
                }
            }

            foreach (IStackable stackable in _stackables)
            {
                stackable.OnStackablesChangedEvent += OnStackablesChanged;
            }

            _currentSpacing = _spacing;
        }

        private void OnEnable()
        {
            if (_stackables.Count != _stackableObjects.Count)
            {
                _stackables.Clear();
                Awake();
            }

            UpdateStackables();
        }

        private void OnStackablesChanged()
        {
            UpdateStackables();
            OnStackablesChangedEvent?.Invoke();
        }

        private void OnDestroy()
        {
            foreach (IStackable stackable in _stackables)
            {
                stackable.OnStackablesChangedEvent -= OnStackablesChanged;
            }
        }

        private void AddDynamicOffset(int index, float offset)
        {
            if (_dynamicOffsetDictionary.Count == 0)
            {
                _dynamicOffsetDictionary[index] = offset;
                StartCoroutine(ReduceDynamicOffsetCoroutine());
            }
            else
            {
                if (_dynamicOffsetDictionary.ContainsKey(index))
                {
                    _dynamicOffsetDictionary[index] += offset;
                }
                else
                {
                    _dynamicOffsetDictionary[index] = offset;
                }
            }
        }

        private IEnumerator ReduceDynamicOffsetCoroutine()
        {
            while (true)
            {
                List<int> keys = new List<int>(_dynamicOffsetDictionary.Keys);

                foreach (int key in keys)
                {
                    bool isOffsetPositive = _dynamicOffsetDictionary[key] > 0;

                    if (isOffsetPositive)
                    {
                        _dynamicOffsetDictionary[key] -= Time.unscaledDeltaTime * _dynamicFactor * 200f;
                    }
                    else
                    {
                        _dynamicOffsetDictionary[key] += Time.unscaledDeltaTime * _dynamicFactor * 200f;
                    }

                    if ((isOffsetPositive && _dynamicOffsetDictionary[key] <= 0) ||
                        (!isOffsetPositive && _dynamicOffsetDictionary[key] >= 0))
                    {
                        _dynamicOffsetDictionary.Remove(key);
                    }
                }

                UpdateStackables();

                if (_dynamicOffsetDictionary.Count == 0)
                {
                    yield break;
                }

                yield return null;
            }
        }

        public void UpdateStackables()
        {
            if (_stackables.Count == 0)
            {
                return;
            }

            UpdateSpacing();

            if (StackType == StackType.Tiled)
            {
                UpdateStackablesPositionsTiled();
            }
            else
            {
                UpdateStackablesPositionsLinear();
            }

            UpdateSideAnchoring();
            UpdateDynamicOffsets();
        }

        private void UpdateSpacing()
        {
            if (StackType == StackType.Tiled)
            {
                _currentSpacing = _spacing;
                return;
            }

            if (_limitLength == false || _stackables.Count <= 1)
            {
                _currentSpacing = _spacing;
                return;
            }

            float elementsLength = 0f;
            int activeCount = 0;

            foreach (IStackable stackable in _stackables)
            {
                if (stackable.GameObject.activeSelf == false) continue;

                if (StackType == StackType.Vertical)
                {
                    elementsLength += stackable.GetHeight();
                }
                else
                {
                    elementsLength += stackable.GetWidth();
                }

                activeCount += 1;
            }

            if (activeCount <= 1)
            {
                _currentSpacing = _spacing;
                return;
            }

            float spacingWithLength = _spacing - (elementsLength - _maxLength) / (activeCount - 1);
            _currentSpacing = Mathf.Min(spacingWithLength, _spacing);
        }

        private void UpdateStackablesPositionsLinear()
        {
            float x = 0f;
            float y = 0f;

            int firstActiveIndex = -1;
            for (int i = 0; i < _stackables.Count; i++)
            {
                if (_stackables[i].GameObject.activeSelf)
                {
                    firstActiveIndex = i;
                    break;
                }
            }

            if (firstActiveIndex == -1)
            {
                Debug.LogError("All stackables are inactive");
                return;
            }

            if (_direction == StackDirection.CenterHorizontal)
            {
                x = -GetWidth() / 2f + _stackables[firstActiveIndex].GetWidth() / 2f;
            }

            if (_direction == StackDirection.CenterVertical)
            {
                y = GetHeight() / 2f - _stackables[firstActiveIndex].GetHeight() / 2f;
            }

            if (_anchorTheFirstStackable)
            {
                if (_direction == StackDirection.Left)
                {
                    x = -_stackables[firstActiveIndex].GetWidth() / 2f;
                }
                else if (_direction == StackDirection.Right)
                {
                    x = _stackables[firstActiveIndex].GetWidth() / 2f;
                }
                else if (_direction == StackDirection.Up)
                {
                    y = _stackables[firstActiveIndex].GetHeight() / 2f;
                }
                else if (_direction == StackDirection.Down)
                {
                    y = -_stackables[firstActiveIndex].GetHeight() / 2f;
                }
            }

            _stackables[firstActiveIndex].Transform.localPosition = new Vector3(x, y, 0f);

            for (int i = firstActiveIndex + 1; i < _stackables.Count; i++)
            {
                if (_stackables[i].GameObject.activeSelf == false) continue;

                if (_direction == StackDirection.Left)
                {
                    x -= _stackables[i].GetWidth() * 0.5f + _currentSpacing + _stackables[i - 1].GetWidth() * 0.5f;
                }
                else if (_direction is StackDirection.Right or StackDirection.CenterHorizontal)
                {
                    x += _stackables[i].GetWidth() * 0.5f + _currentSpacing + _stackables[i - 1].GetWidth() * 0.5f;
                }
                else if (_direction == StackDirection.Up)
                {
                    y += _stackables[i].GetHeight() * 0.5f + _currentSpacing + _stackables[i - 1].GetHeight() * 0.5f;
                }
                else if (_direction is StackDirection.Down or StackDirection.CenterVertical)
                {
                    y -= _stackables[i].GetHeight() * 0.5f + _currentSpacing + _stackables[i - 1].GetHeight() * 0.5f;
                }

                _stackables[i].Transform.localPosition = new Vector3(x, y, 0f);
            }
        }

        private void UpdateStackablesPositionsTiled()
        {
            List<IStackable> active = CollectActiveStackables();
            if (active.Count == 0)
            {
                Debug.LogError("All stackables are inactive");
                return;
            }

            if (_direction is StackDirection.Up or StackDirection.Down or StackDirection.CenterVertical)
            {
                ArrangeTiledRows(active);
            }
            else if (_direction is StackDirection.Left or StackDirection.Right or StackDirection.CenterHorizontal)
            {
                ArrangeTiledColumns(active);
            }
            else
            {
                Debug.LogWarning("Unsupported Direction for tiled layout.");
            }
        }

        private void ArrangeTiledRows(List<IStackable> active)
        {
            int perRow = Mathf.Max(1, _tiledPrimaryCount);
            float primarySpacing = _currentSpacing;
            float secondarySpacing = _tiledSecondarySpacing >= 0f ? _tiledSecondarySpacing : _currentSpacing;

            var rows = new List<List<IStackable>>();
            for (int i = 0; i < active.Count; i += perRow)
            {
                var row = new List<IStackable>();
                int end = Mathf.Min(i + perRow, active.Count);
                for (int j = i; j < end; j++) row.Add(active[j]);
                rows.Add(row);
            }

            var rowHeights = new List<float>();
            var rowWidths = new List<float>();

            foreach (var row in rows)
            {
                float maxH = 0f;
                float sumW = 0f;
                for (int i = 0; i < row.Count; i++)
                {
                    maxH = Mathf.Max(maxH, row[i].GetHeight());
                    sumW += row[i].GetWidth();
                }
                if (row.Count > 1) sumW += primarySpacing * (row.Count - 1);

                rowHeights.Add(maxH);
                rowWidths.Add(sumW);
            }

            float y;
            if (_direction == StackDirection.CenterVertical)
            {
                float totalHeight = 0f;
                for (int r = 0; r < rows.Count; r++) totalHeight += rowHeights[r];
                if (rows.Count > 1) totalHeight += secondarySpacing * (rows.Count - 1);
                y = totalHeight / 2f - rowHeights[0] / 2f;
            }
            else if (_direction == StackDirection.Down)
            {
                y = _anchorTheFirstStackable ? -rowHeights[0] / 2f : 0f;
            }
            else
            {
                y = _anchorTheFirstStackable ? rowHeights[0] / 2f : 0f;
            }

            float firstW = rows[0][0].GetWidth();
            float xEdgeLeft = _tiledPrimaryDirection == StackDirection.Right
                ? (_anchorTheFirstStackable ? 0f : -firstW / 2f)
                : 0f;

            float xEdgeRight = _tiledPrimaryDirection == StackDirection.Left
                ? (_anchorTheFirstStackable ? 0f : firstW / 2f)
                : 0f;

            for (int r = 0; r < rows.Count; r++)
            {
                var row = rows[r];

                float xFirst;
                if (_tiledPrimaryDirection == StackDirection.CenterHorizontal)
                {
                    float rowWidth = rowWidths[r];
                    xFirst = -rowWidth / 2f + row[0].GetWidth() / 2f;
                }
                else if (_tiledPrimaryDirection == StackDirection.Right)
                {
                    xFirst = xEdgeLeft + row[0].GetWidth() / 2f;
                }
                else
                {
                    xFirst = xEdgeRight - row[0].GetWidth() / 2f;
                }

                Vector3 pos = new Vector3(xFirst, y, 0f);
                row[0].Transform.localPosition = pos;

                float x = xFirst;
                for (int c = 1; c < row.Count; c++)
                {
                    float prevW = row[c - 1].GetWidth();
                    float curW = row[c].GetWidth();

                    if (_tiledPrimaryDirection == StackDirection.Right || _tiledPrimaryDirection == StackDirection.CenterHorizontal)
                    {
                        x += curW * 0.5f + primarySpacing + prevW * 0.5f;
                    }
                    else
                    {
                        x -= curW * 0.5f + primarySpacing + prevW * 0.5f;
                    }

                    row[c].Transform.localPosition = new Vector3(x, y, 0f);
                }

                if (r < rows.Count - 1)
                {
                    float curH = rowHeights[r];
                    float nextH = rowHeights[r + 1];

                    if (_direction == StackDirection.Down || _direction == StackDirection.CenterVertical)
                    {
                        y -= curH * 0.5f + secondarySpacing + nextH * 0.5f;
                    }
                    else
                    {
                        y += curH * 0.5f + secondarySpacing + nextH * 0.5f;
                    }
                }
            }
        }

        private void ArrangeTiledColumns(List<IStackable> active)
        {
            int perCol = Mathf.Max(1, _tiledPrimaryCount);
            float primarySpacing = _currentSpacing;
            float secondarySpacing = _tiledSecondarySpacing >= 0f ? _tiledSecondarySpacing : _currentSpacing;

            int totalCols = Mathf.CeilToInt(active.Count / (float)perCol);

            var cols = new List<List<IStackable>>();
            for (int c = 0; c < totalCols; c++) cols.Add(new List<IStackable>());
            for (int i = 0; i < active.Count; i++)
            {
                int c = i / perCol;
                cols[c].Add(active[i]);
            }

            var colWidths = new List<float>();
            var colHeights = new List<float>();

            for (int c = 0; c < cols.Count; c++)
            {
                float maxW = 0f;
                float sumH = 0f;

                for (int r = 0; r < cols[c].Count; r++)
                {
                    maxW = Mathf.Max(maxW, cols[c][r].GetWidth());
                    sumH += cols[c][r].GetHeight();
                }

                if (cols[c].Count > 1) sumH += primarySpacing * (cols[c].Count - 1);

                colWidths.Add(maxW);
                colHeights.Add(sumH);
            }

            float x;
            if (_direction == StackDirection.CenterHorizontal)
            {
                float totalWidth = 0f;
                for (int c = 0; c < cols.Count; c++) totalWidth += colWidths[c];
                if (cols.Count > 1) totalWidth += secondarySpacing * (cols.Count - 1);
                x = -totalWidth / 2f + colWidths[0] / 2f;
            }
            else if (_direction == StackDirection.Right)
            {
                x = _anchorTheFirstStackable ? colWidths[0] / 2f : 0f;
            }
            else
            {
                x = _anchorTheFirstStackable ? -colWidths[0] / 2f : 0f;
            }

            float firstH = cols[0][0].GetHeight();
            float yEdgeTop = _tiledPrimaryDirection == StackDirection.Down
                ? (_anchorTheFirstStackable ? 0f : firstH / 2f)
                : 0f;

            float yEdgeBottom = _tiledPrimaryDirection == StackDirection.Up
                ? (_anchorTheFirstStackable ? 0f : -firstH / 2f)
                : 0f;

            for (int c = 0; c < cols.Count; c++)
            {
                var col = cols[c];

                float yFirst;
                if (_tiledPrimaryDirection == StackDirection.CenterVertical)
                {
                    float colHeight = colHeights[c];
                    yFirst = colHeight / 2f - col[0].GetHeight() / 2f;
                }
                else if (_tiledPrimaryDirection == StackDirection.Down)
                {
                    yFirst = yEdgeTop - col[0].GetHeight() / 2f;
                }
                else
                {
                    yFirst = yEdgeBottom + col[0].GetHeight() / 2f;
                }

                Vector3 pos = new Vector3(x, yFirst, 0f);
                col[0].Transform.localPosition = pos;

                float y = yFirst;
                for (int r = 1; r < col.Count; r++)
                {
                    float prevH = col[r - 1].GetHeight();
                    float curH = col[r].GetHeight();

                    if (_tiledPrimaryDirection == StackDirection.Down || _tiledPrimaryDirection == StackDirection.CenterVertical)
                    {
                        y -= curH * 0.5f + primarySpacing + prevH * 0.5f;
                    }
                    else
                    {
                        y += curH * 0.5f + primarySpacing + prevH * 0.5f;
                    }

                    col[r].Transform.localPosition = new Vector3(x, y, 0f);
                }

                if (c < cols.Count - 1)
                {
                    float curW = colWidths[c];
                    float nextW = colWidths[c + 1];

                    if (_direction == StackDirection.Right || _direction == StackDirection.CenterHorizontal)
                    {
                        x += curW * 0.5f + secondarySpacing + nextW * 0.5f;
                    }
                    else
                    {
                        x -= curW * 0.5f + secondarySpacing + nextW * 0.5f;
                    }
                }
            }
        }

        private void UpdateSideAnchoring()
        {
            foreach (IStackable stackable in _stackables)
            {
                if (_sideAnchor == SideAnchor.None)
                {
                    break;
                }

                float x = stackable.Transform.localPosition.x;
                float y = stackable.Transform.localPosition.y;

                if (_direction is StackDirection.Up or StackDirection.Down or StackDirection.CenterVertical)
                {
                    float stackWidth = GetWidth();

                    if (_sideAnchor == SideAnchor.Negative)
                    {
                        float leftAnchorPosition = _sideAnchorToZero ? 0f : -stackWidth / 2f;
                        x = leftAnchorPosition + stackable.GetWidth() / 2f;
                    }
                    else if (_sideAnchor == SideAnchor.Positive)
                    {
                        float rightAnchorPosition = _sideAnchorToZero ? 0f : stackWidth / 2f;
                        x = rightAnchorPosition - stackable.GetWidth() / 2f;
                    }
                }
                else if (_direction is StackDirection.Left or StackDirection.Right or StackDirection.CenterHorizontal)
                {
                    float stackHeight = GetHeight();

                    if (_sideAnchor == SideAnchor.Negative)
                    {
                        float bottomAnchorPosition = _sideAnchorToZero ? 0f : stackHeight / 2f;
                        y = bottomAnchorPosition + stackable.GetHeight() / 2f;
                    }
                    else if (_sideAnchor == SideAnchor.Positive)
                    {
                        float topAnchorPosition = _sideAnchorToZero ? 0f : stackHeight / 2f;
                        y = topAnchorPosition - stackable.GetHeight() / 2f;
                    }
                }

                stackable.Transform.localPosition = new Vector3(x, y, 0f);
            }
        }

        private void UpdateDynamicOffsets()
        {
            if (!_isDynamic || _dynamicOffsetDictionary.Count == 0 || StackType == StackType.Tiled)
            {
                return;
            }

            for (int i = 0; i < _stackables.Count; i++)
            {
                foreach (KeyValuePair<int, float> keyValuePair in _dynamicOffsetDictionary)
                {
                    if (keyValuePair.Key > i)
                    {
                        if (_direction == StackDirection.CenterHorizontal)
                        {
                            _stackables[i].Transform.localPosition -= new Vector3(keyValuePair.Value * 0.5f, 0f, 0f);
                        }
                        else if (_direction == StackDirection.CenterVertical)
                        {
                            _stackables[i].Transform.localPosition -= new Vector3(0f, keyValuePair.Value * 0.5f, 0f);
                        }

                        continue;
                    }

                    if (StackType == StackType.Vertical)
                    {
                        if (_direction == StackDirection.Up)
                        {
                            _stackables[i].Transform.localPosition += new Vector3(0f, -keyValuePair.Value, 0f);
                        }
                        else if (_direction == StackDirection.Down)
                        {
                            _stackables[i].Transform.localPosition -= new Vector3(0f, keyValuePair.Value, 0f);
                        }
                        else
                        {
                            _stackables[i].Transform.localPosition -= new Vector3(0f, keyValuePair.Value * 0.5f, 0f);
                        }
                    }
                    else
                    {
                        if (_direction == StackDirection.Left)
                        {
                            _stackables[i].Transform.localPosition -= new Vector3(keyValuePair.Value, 0f, 0f);
                        }
                        else if (_direction == StackDirection.Right)
                        {
                            _stackables[i].Transform.localPosition += new Vector3(keyValuePair.Value, 0f, 0f);
                        }
                        else
                        {
                            _stackables[i].Transform.localPosition += new Vector3(keyValuePair.Value * 0.5f, 0f, 0f);
                        }
                    }
                }
            }
        }

        public float GetWidth()
        {
            if (StackType == StackType.Vertical)
            {
                return GetMaxStackableWidth();
            }

            if (StackType == StackType.Tiled)
            {
                ComputeTiledExtents(out float width, out _, out _, out _);
                return width;
            }

            float widthSum = 0f;
            int activeCount = 0;

            foreach (IStackable stackable in _stackables)
            {
                if (stackable.GameObject.activeSelf == false) continue;

                widthSum += stackable.GetWidth();
                activeCount += 1;
            }

            if (activeCount > 1)
            {
                widthSum += _currentSpacing * (activeCount - 1);
            }

            return widthSum;
        }

        public float GetHeight()
        {
            if (StackType == StackType.Horizontal)
            {
                return GetMaxStackableHeight();
            }

            if (StackType == StackType.Tiled)
            {
                ComputeTiledExtents(out _, out float height, out _, out _);
                return height;
            }

            float heightSum = 0f;
            int activeCount = 0;

            foreach (IStackable stackable in _stackables)
            {
                if (stackable.GameObject.activeSelf == false) continue;

                heightSum += stackable.GetHeight();
                activeCount += 1;
            }

            if (activeCount > 1)
            {
                heightSum += _currentSpacing * (activeCount - 1);
            }

            return heightSum;
        }

        private float GetMaxStackableWidth()
        {
            float width = 0f;

            foreach (IStackable stackable in _stackables)
            {
                if (stackable.GameObject.activeSelf == false) continue;
                width = Mathf.Max(width, stackable.GetWidth());
            }

            return width;
        }

        private float GetMaxStackableHeight()
        {
            float height = 0f;

            foreach (IStackable stackable in _stackables)
            {
                if (stackable.GameObject.activeSelf == false) continue;
                height = Mathf.Max(height, stackable.GetHeight());
            }

            return height;
        }

        private int GetActiveCount()
        {
            int c = 0;
            foreach (var s in _stackables) if (s.GameObject.activeSelf) c++;
            return c;
        }

        private List<IStackable> CollectActiveStackables()
        {
            var list = new List<IStackable>();
            foreach (var s in _stackables)
            {
                if (s.GameObject.activeSelf) list.Add(s);
            }
            return list;
        }

        private void ComputeTiledExtents(out float totalWidth, out float totalHeight, out int majorCount, out int minorCount)
        {
            totalWidth = 0f;
            totalHeight = 0f;
            majorCount = 0;
            minorCount = 0;

            List<IStackable> active = CollectActiveStackables();
            if (active.Count == 0) return;

            int perLine = Mathf.Max(1, _tiledPrimaryCount);
            float primarySpacing = _currentSpacing;
            float secondarySpacing = _tiledSecondarySpacing >= 0f ? _tiledSecondarySpacing : _currentSpacing;

            if (_direction is StackDirection.Up or StackDirection.Down or StackDirection.CenterVertical)
            {
                var rows = new List<List<IStackable>>();
                for (int i = 0; i < active.Count; i += perLine)
                {
                    var row = new List<IStackable>();
                    int end = Mathf.Min(i + perLine, active.Count);
                    for (int j = i; j < end; j++) row.Add(active[j]);
                    rows.Add(row);
                }

                float maxRowWidth = 0f;
                float sumRowHeights = 0f;

                foreach (var row in rows)
                {
                    float rowWidth = 0f;
                    float maxH = 0f;

                    for (int i = 0; i < row.Count; i++)
                    {
                        rowWidth += row[i].GetWidth();
                        maxH = Mathf.Max(maxH, row[i].GetHeight());
                    }

                    if (row.Count > 1) rowWidth += primarySpacing * (row.Count - 1);

                    maxRowWidth = Mathf.Max(maxRowWidth, rowWidth);
                    sumRowHeights += maxH;
                }

                if (rows.Count > 1) sumRowHeights += secondarySpacing * (rows.Count - 1);

                totalWidth = maxRowWidth;
                totalHeight = sumRowHeights;

                majorCount = rows.Count;
                minorCount = Mathf.Min(perLine, active.Count);
            }
            else
            {
                int totalCols = Mathf.CeilToInt(active.Count / (float)perLine);

                var cols = new List<List<IStackable>>();
                for (int c = 0; c < totalCols; c++) cols.Add(new List<IStackable>());
                for (int i = 0; i < active.Count; i++)
                {
                    int c = i / perLine;
                    cols[c].Add(active[i]);
                }

                float sumColWidths = 0f;
                float maxColHeight = 0f;

                for (int c = 0; c < cols.Count; c++)
                {
                    float maxW = 0f;
                    float colHeight = 0f;

                    for (int r = 0; r < cols[c].Count; r++)
                    {
                        maxW = Mathf.Max(maxW, cols[c][r].GetWidth());
                        colHeight += cols[c][r].GetHeight();
                    }

                    if (cols[c].Count > 1) colHeight += primarySpacing * (cols[c].Count - 1);

                    sumColWidths += maxW;
                    maxColHeight = Mathf.Max(maxColHeight, colHeight);
                }

                if (cols.Count > 1) sumColWidths += secondarySpacing * (cols.Count - 1);

                totalWidth = sumColWidths;
                totalHeight = maxColHeight;

                majorCount = totalCols;
                minorCount = Mathf.Min(perLine, active.Count);
            }
        }

        public bool Contains(GameObject stackableObject)
        {
            return _stackableObjects.Contains(stackableObject);
        }

        public bool Contains(IStackable stackable)
        {
            return _stackables.Contains(stackable);
        }
    }
}
