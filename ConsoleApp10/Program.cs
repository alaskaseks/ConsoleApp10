using System;

namespace ConsoleApp10
{
    interface IMath
    {
        int Max();
        int Min();
        float Avg();
        bool Search(int valueToSearch);
    }
    interface ISort
    {
        void SortAsc();
        void SortDesc();
        void SortByParam(bool isAsc);
    }
    class Array : IMath
    {
        private int[] data = { 5, 2, 9, 1, 7 };

        public int Max()
        {
            int max = data[0];
            for (int i = 1; i < data.Length; i++)
                if (data[i] > max)
                    max = data[i];
            return max;
        }

        public int Min()
        {
            int min = data[0];
            for (int i = 1; i < data.Length; i++)
                if (data[i] < min)
                    min = data[i];
            return min;
        }

        public float Avg()
        {
            int sum = 0;
            for (int i = 0; i < data.Length; i++)
                sum += data[i];
            return (float)sum / data.Length;
        }

        public bool Search(int valueToSearch)
        {
            foreach (int x in data)
                if (x == valueToSearch)
                    return true;
            return false;
        }

        public void Print()
        {
            foreach (int x in data)
                Console.Write(x + " ");
            Console.WriteLine();
        }
    }
    class SortArray : ISort
    {
        private int[] arr2 = { 8, 3, 6, 1, 9 };

        public void SortAsc()
        {
            for (int i = 0; i < arr2.Length - 1; i++)
                for (int j = i + 1; j < arr2.Length; j++)
                    if (arr2[i] > arr2[j])
                    {
                        int tmp = arr2[i];
                        arr2[i] = arr2[j];
                        arr2[j] = tmp;
                    }
        }

        public void SortDesc()
        {
            for (int i = 0; i < arr2.Length - 1; i++)
                for (int j = i + 1; j < arr2.Length; j++)
                    if (arr2[i] < arr2[j])
                    {
                        int tmp = arr2[i];
                        arr2[i] = arr2[j];
                        arr2[j] = tmp;
                    }
        }

        public void SortByParam(bool isAsc)
        {
            if (isAsc)
                SortAsc();
            else
                SortDesc();
        }

        public void Print()
        {
            foreach (int x in arr2)
                Console.Write(x + " ");
            Console.WriteLine();
        }
    }
    class Program
    {
        static void Main()
        {
            Console.WriteLine("=== IMath ===");
            Array a = new Array();
            a.Print();
            Console.WriteLine("Max: " + a.Max());
            Console.WriteLine("Min: " + a.Min());
            Console.WriteLine("Avg: " + a.Avg());
            Console.WriteLine("Search 7: " + a.Search(7));

            SortArray s = new SortArray();
            s.Print();
            s.SortAsc();
            s.Print();
            s.SortDesc();
            s.Print();

            Console.ReadLine();
        }
    }
}
