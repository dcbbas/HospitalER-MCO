using System;

namespace HospitalERManagementSystem.ADTs
{
    public class CustomStack<T>
    {
        private class Node
        {
            public T Value;
            public Node? Next;

            public Node(T value)
            {
                Value = value;
            }
        }

        private Node? _top;
        private int _count;

        public int Count => _count;

        public bool IsEmpty()
        {
            return _count == 0;
        }

        public void Push(T item)
        {
            Node newNode = new Node(item);
            newNode.Next = _top;
            _top = newNode;
            _count++;
        }

        public T Pop()
        {
            if (_top == null)
            {
                throw new InvalidOperationException("Stack is empty.");
            }

            T value = _top.Value;
            _top = _top.Next;
            _count--;
            return value;
        }

        public T Peek()
        {
            if (_top == null)
            {
                throw new InvalidOperationException("Stack is empty.");
            }

            return _top.Value;
        }

        public void Display()
        {
            if (_top == null)
            {
                Console.WriteLine("[Empty Stack]");
                return;
            }

            Node? current = _top;
            while (current != null)
            {
                Console.WriteLine(current.Value);
                current = current.Next;
            }
        }
    }
}