using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RoomLibrary.InternalOnly
{
    internal sealed class MinStack<T> where T : notnull
    {
        private class Node
        {
            public Node? Child { get; set; }
            public T Item { get; }
            public float Value { get; }

            public Node(T item, float value)
            {
                Item = item;
                Value = value;
            }

            public void ReplaceChild(Node newNode)
            {
                if (Child is null)
                {
                    Child = newNode;
                    return;
                }

                if (Child.Value > newNode.Value)
                {
                    newNode.Child = Child;
                    Child = newNode;
                    return;
                }
                else Child.ReplaceChild(newNode);
            }
        }

        private Node? _top;
        private Func<T, float> _func;

        public bool IsEmpty { get => _top is null; }

        public MinStack(Func<T, float> func)
        {
            _func = func;
        }

        public void Push(T item)
        {
            Node newNode = new Node(item, _func(item));

            if (_top is null)
            {
                _top = newNode;
                return;
            }

            if (_top.Value > newNode.Value)
            {
                newNode.Child = _top;
                _top = newNode;
                return;
            }

            _top.ReplaceChild(newNode);
        }

        public T Pop()
        {
            ArgumentNullException.ThrowIfNull(_top);

            T item = _top.Item;
            _top = _top.Child;

            return item;
        }
    }
}
