using System;
using System.Collections.Generic;
using System.Linq;

namespace ListaGenerica.Models
{
    public class DoublyLinkedList<T> where T : IComparable<T>
    {
        public Node<T> Head { get; set; }
        public Node<T> Tail { get; set; }

        // 1. Adicionar (Siempre en orden ascendente)
        public void Add(T data)
        {
            Node<T> newNode = new Node<T>(data);
            if (Head == null)
            {
                Head = Tail = newNode;
                return;
            }

            if (data.CompareTo(Head.Data) <= 0)
            {
                newNode.Next = Head;
                Head.Previous = newNode;
                Head = newNode;
            }
            else if (data.CompareTo(Tail.Data) >= 0)
            {
                Tail.Next = newNode;
                newNode.Previous = Tail;
                Tail = newNode;
            }
            else
            {
                Node<T> current = Head;
                while (current != null && current.Data.CompareTo(data) < 0)
                {
                    current = current.Next;
                }
                newNode.Next = current;
                newNode.Previous = current.Previous;
                current.Previous.Next = newNode;
                current.Previous = newNode;
            }
        }

        // 2 & 3. Mostrar
        public void DisplayForward() => Print(Head, true);
        public void DisplayBackward() => Print(Tail, false);

        private void Print(Node<T> startNode, bool forward)
        {
            Node<T> current = startNode;
            while (current != null)
            {
                Console.Write($"{current.Data} <-> ");
                current = forward ? current.Next : current.Previous;
            }
            Console.WriteLine("NULL");
        }

        // 4. Ordenar Descendente (Invierte los punteros físicamente)
        public void SortDescending()
        {
            Node<T> current = Head;
            Node<T> temp = null;
            while (current != null)
            {
                temp = current.Previous;
                current.Previous = current.Next;
                current.Next = temp;
                current = current.Previous;
            }
            if (temp != null) Head = temp.Previous;
        }

        // 5. Mostrar Modas
        public void ShowModes()
        {
            var counts = new Dictionary<T, int>();
            Node<T> current = Head;
            while (current != null)
            {
                if (counts.ContainsKey(current.Data)) counts[current.Data]++;
                else counts[current.Data] = 1;
                current = current.Next;
            }

            int max = counts.Values.Max();
            var modes = counts.Where(x => x.Value == max).Select(x => x.Key);
            Console.WriteLine($"Moda(s) [Frecuencia {max}]: " + string.Join(", ", modes));
        }

        // 6. Mostrar Gráfico
        public void ShowGraph()
        {
            var counts = new Dictionary<T, int>();
            Node<T> current = Head;
            while (current != null)
            {
                if (counts.ContainsKey(current.Data)) counts[current.Data]++;
                else counts[current.Data] = 1;
                current = current.Next;
            }
            foreach (var item in counts)
                Console.WriteLine($"{item.Key} {new string('*', item.Value)}");
        }

        // 7. Existe
        public bool Exists(T data)
        {
            Node<T> current = Head;
            while (current != null)
            {
                if (current.Data.CompareTo(data) == 0) return true;
                current = current.Next;
            }
            return false;
        }

        // 8. Eliminar una ocurrencia
        public void RemoveFirst(T data)
        {
            Node<T> current = Head;
            while (current != null)
            {
                if (current.Data.CompareTo(data) == 0)
                {
                    if (current.Previous != null) current.Previous.Next = current.Next;
                    else Head = current.Next;

                    if (current.Next != null) current.Next.Previous = current.Previous;
                    else Tail = current.Previous;
                    return;
                }
                current = current.Next;
            }
        }
    }
}