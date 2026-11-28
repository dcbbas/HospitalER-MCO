using System;

namespace HospitalERManagementSystem.ADTs
{
    public class CustomPriorityQueue<T>
    {
        private class Node
        {
            public T Value;
            public int Priority;
            public Node? Next;

            public Node(T value, int priority)
            {
                Value = value;
                Priority = priority;
            }
        }

        private Node? _head;
        private int _count;

        public int Count => _count;

        public bool IsEmpty()
        {
            return _count == 0;
        }

        public void Enqueue(T item, int priority)
        {
            Node newNode = new Node(item, priority);

            if (_head == null || priority < _head.Priority)
            {
                newNode.Next = _head;
                _head = newNode;
            }
            else
            {
                Node current = _head;
                while (current.Next != null && current.Next.Priority <= priority)
                {
                    current = current.Next;
                }

                newNode.Next = current.Next;
                current.Next = newNode;
            }

            _count++;
        }

        public T Dequeue()
        {
            if (_head == null)
            {
                throw new InvalidOperationException("Priority queue is empty.");
            }

            T value = _head.Value;
            _head = _head.Next;
            _count--;
            return value;
        }

        public T Peek()
        {
            if (_head == null)
            {
                throw new InvalidOperationException("Priority queue is empty.");
            }

            return _head.Value;
        }

        public void Display()
        {
            if (_head == null)
            {
                Console.WriteLine("[Empty Priority Queue]");
                return;
            }

            Node? current = _head;
            while (current != null)
            {
                Console.WriteLine($"[Priority {current.Priority}] {current.Value}");
                current = current.Next;
            }
        }
    }
}