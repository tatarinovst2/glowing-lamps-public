using System;

namespace Kit.Utility
{
    /// <summary>
    /// A high-performance fixed-size circular buffer.
    /// Designed to minimize Garbage Collection (GC) by avoiding per-operation allocations.
    /// </summary>
    /// <typeparam name="T">Type of elements stored in the buffer.</typeparam>
    public class CircularBuffer<T>
    {
        private readonly T[] _buffer;
        private int _head; // Points to the start (front) of the buffer
        private int _tail; // Points to the end (back) of the buffer
        private int _count; // Number of elements in the buffer

        /// <summary>
        /// Gets the capacity of the buffer.
        /// </summary>
        public int Capacity { get; }

        /// <summary>
        /// Gets the current number of elements in the buffer.
        /// </summary>
        public int Count => _count;

        /// <summary>
        /// Initializes a new instance of the <see cref="CircularBuffer{T}"/> class with a specified capacity.
        /// </summary>
        /// <param name="capacity">The maximum number of elements the buffer can hold. Must be greater than zero.</param>
        public CircularBuffer(int capacity)
        {
            if (capacity <= 0)
                throw new ArgumentException("Capacity must be greater than zero.", nameof(capacity));

            Capacity = capacity;
            _buffer = new T[capacity];
            _head = 0;
            _tail = 0;
            _count = 0;
        }

        /// <summary>
        /// Adds a new item to the front of the buffer.
        /// If the buffer is full, the oldest element is overwritten.
        /// </summary>
        /// <param name="item">The item to add.</param>
        public void PushFront(T item)
        {
            // Decrement head index circularly
            _head = (_head - 1 + Capacity) % Capacity;
            _buffer[_head] = item;

            if (_count == Capacity)
            {
                // Buffer is full, overwrite the oldest element by moving the tail
                _tail = (_tail - 1 + Capacity) % Capacity;
            }
            else
            {
                _count++;
            }
        }

        /// <summary>
        /// Removes the oldest item from the back of the buffer.
        /// </summary>
        /// <exception cref="InvalidOperationException">Thrown when attempting to remove from an empty buffer.</exception>
        public void PopBack()
        {
            if (_count == 0)
                throw new InvalidOperationException("Cannot pop from an empty buffer.");

            // Optional: Clear the value (helps with garbage collection for reference types)
            _buffer[_tail] = default;

            // Decrement tail index circularly
            _tail = (_tail - 1 + Capacity) % Capacity;
            _count--;
        }

        /// <summary>
        /// Retrieves spans of items from the front of the buffer.
        /// If the requested span wraps around the buffer, two spans are returned via out parameters.
        /// This operation does not allocate memory and provides a view into the buffer.
        /// </summary>
        /// <param name="count">The number of elements to sample from the front.</param>
        /// <param name="first">The first span of elements.</param>
        /// <param name="second">The second span of elements if a wrap occurs; otherwise, it's empty.</param>
        /// <exception cref="ArgumentOutOfRangeException">Thrown when the requested count exceeds the number of elements in the buffer.</exception>
        public void SampleFront(int count, out Span<T> first, out Span<T> second)
        {
            if (count < 0 || count > _count)
                throw new ArgumentOutOfRangeException(nameof(count), "Requested count is out of range.");

            first = Span<T>.Empty;
            second = Span<T>.Empty;

            if (count == 0)
                return;

            int availableFromHead = Capacity - _head;
            if (count <= availableFromHead)
            {
                // The requested span does not wrap
                first = new Span<T>(_buffer, _head, count);
            }
            else
            {
                // The requested span wraps around the end of the buffer
                int firstPart = availableFromHead;
                int secondPart = count - firstPart;

                first = new Span<T>(_buffer, _head, firstPart);
                second = new Span<T>(_buffer, 0, secondPart);
            }
        }

        /// <summary>
        /// Clears all elements from the buffer.
        /// </summary>
        public void Clear()
        {
            // Optional: Clear the buffer for reference types
            // Array.Clear(_buffer, 0, _buffer.Length);
            _head = 0;
            _tail = 0;
            _count = 0;
        }

        /// <summary>
        /// Checks if the buffer is full.
        /// </summary>
        public bool IsFull => _count == Capacity;

        /// <summary>
        /// Checks if the buffer is empty.
        /// </summary>
        public bool IsEmpty => _count == 0;
    }
}
