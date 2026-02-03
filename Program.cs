using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace zadacha12
{
    internal class Program
    {
        class MyVector<T>
        {
            protected T[] data;
            protected int count;
            protected int grow;
            public MyVector(int capacity, int inc)
            {
                data = new T[capacity];
                grow = inc;
                count = 0;
            }
            public MyVector(int capacity)
            {
                data = new T[capacity];
                grow = 0;
                count = 0;
            }
            public MyVector()
            {
                data = new T[10];
                grow = 0;
                count = 0;
            }
            public void Add(T item)
            {
                if (count == data.Length)
                {
                    int newCap;
                    if (grow > 0)
                        newCap = data.Length + grow;
                    else
                        newCap = data.Length * 2;

                    T[] tmp = new T[newCap];
                    for (int i = 0; i < data.Length; i++)
                        tmp[i] = data[i];

                    data = tmp;
                }
                data[count++] = item;
            }
            public T Get(int index)
            {
                if (index >= 0 && index < count)
                    return data[index];

                throw new Exception("Index out of range");
            }
            public int Size()
            {
                return count;
            }
            public T RemoveLast()
            {
                if (count == 0)
                    throw new Exception("Vector is empty");
                T item = data[count - 1];
                data[count - 1] = default(T);
                count--;
                return item;
            }
        }
        class MyStack<T> : MyVector<T>
        {
            public void Push(T item)
            {
                Add(item);
            }
            public T Pop()
            {
                if (Empty())
                    throw new InvalidOperationException("Стек пуст");
                T value = Get(Size() - 1);
                RemoveLast();
                return value;
            }
            public T Peek()
            {
                if (Empty())
                    throw new InvalidOperationException("Стек пуст");
                return Get(Size() - 1);
            }
            public bool Empty()
            {
                return Size() == 0;
            }
            public int Search(T item)
            {
                for (int i = Size() - 1, pos = 1; i >= 0; i--, pos++)
                {
                    if (Equals(Get(i), item))
                        return pos;
                }
                return -1;
            }
        }
        static void Main(string[] args)
        {
            MyStack<int> st = new MyStack<int>();
            st.Push(10);
            st.Push(20);
            st.Push(30);
            Console.WriteLine("Peek: " + st.Peek());
            Console.WriteLine("Search 20: " + st.Search(20));
            Console.WriteLine("Pop: " + st.Pop());
            Console.WriteLine("Peek: " + st.Peek());
            Console.WriteLine("Empty: " + st.Empty());
            st.Pop();
            st.Pop();
            Console.WriteLine("Empty after pops: " + st.Empty());
            Console.ReadKey();
        }

    }
}