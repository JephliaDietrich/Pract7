using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Pract7._4
{
    public class Plant7
    {
        private string name;
        private double height;

        public Plant7(string name, double height)
        {
            this.name = name;
            this.height = height;
        }

        public string Name
        {
            get { return name; }
            set { name = value; }
        }

        public double Height
        {
            get { return height; }
            set { height = value; }
        }
    }

    public class GenericList<T> where T : Plant7
    {
        private class Node
        {
            public T Data { get; set; }
            public Node? Next { get; set; }

            public Node(T data)
            {
                Data = data;
                Next = null;
            }
        }

        private Node head;

        public GenericList()
        {
            head = null;
        }

        public void AddHead(T item)
        {
            Node n = new Node(item);
            n.Next = head;
            head = n;
        }

        public IEnumerator<T> GetEnumerator()
        {
            Node current = head;
            while (current != null)
            {
                yield return current.Data;
                current = current.Next;
            }
        }

        public T FindFirstOccurrence(string name)
        {
            Node current = head;

            while (current != null)
            {
                if (current.Data.Name == name)
                    return current.Data;

                current = current.Next;
            }

            return null;
        }
    }

}
