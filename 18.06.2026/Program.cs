namespace CW_2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("\n~~~~~~~~~~~~Task1~~~~~~~~~~~~");
            Array array = new Array(5);
            array.Show("Hello");
            Console.WriteLine();
            array.Show();
            Console.WriteLine("\n~~~~~~~~~~~~Task2~~~~~~~~~~~~");
            Console.WriteLine($"max = {array.Max()}");
            Console.WriteLine($"min = {array.Min()}");
            Console.WriteLine($"avg = {array.Avg()}");
            Console.WriteLine($"Search 1 = {array.Search(1)}");
            Console.WriteLine("\n~~~~~~~~~~~~Task3~~~~~~~~~~~~");
            Console.WriteLine("\nInitial array:");
            array.Show();

            Console.WriteLine("\nSorting in ascending order:");
            array.SortAsc();
            array.Show();

            Console.WriteLine("\nSorting in descending order:");
            array.SortDesc();
            array.Show();

            Console.WriteLine("\nSortByParam(true):");
            array.SortByParam(true);
            array.Show();

            Console.WriteLine("\nSortByParam(false):");
            array.SortByParam(false);
            array.Show();
            Console.WriteLine("\n~~~~~~~~~~~~Task4~~~~~~~~~~~~");
            IShape[] shapes =
            {
                new Circle(5),
                new Rectangle(4, 6),
                new Triangle(3, 4, 5)
            };

            foreach (IShape shape in shapes)
            {
                Console.WriteLine($"Area = {shape.CalculateArea()}");
                Console.WriteLine($"Perimeter = {shape.CalculatePerimeter()}");
                Console.WriteLine();
            }
            Console.WriteLine("\n~~~~~~~~~~~~Task5~~~~~~~~~~~~");
            IDrivable[] vehicles =
            {
                new Car(),
                new Motorcycle()
            };

            foreach (IDrivable vehicle in vehicles)
            {
                vehicle.StartEngine();
                vehicle.Drive();
                vehicle.StopEngine();
                Console.WriteLine();
            }
        }
    }    
    public interface IOutput
    {
        void Show();
        void Show(string info);
    }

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
    interface IShape
    {
        double CalculateArea();
        double CalculatePerimeter();
    }
    interface IDrivable
    {
        void StartEngine();
        void StopEngine();
        void Drive();
    }
    public class Car : IDrivable
    {
        public void Drive()
        {
            Console.WriteLine("The car is driving");
        }

        public void StartEngine()
        {
            Console.WriteLine("Car Engine started");
        }

        public void StopEngine()
        {
            Console.WriteLine("Car Engine stoped");
        }
    }
    public class Motorcycle : IDrivable
    {
        public void Drive()
        {
            Console.WriteLine("The motorcycle is driving");
        }

        public void StartEngine()
        {
            Console.WriteLine("Motorcycle Engine started");
        }

        public void StopEngine()
        {
            Console.WriteLine("Motorcycle Engine stoped");
        }
    }
    public class Circle : IShape
    {
        double radius;
        public Circle(double radius)
        {
            this.radius = radius;
        }
        public double CalculateArea()
        {
            return Math.PI * radius * radius;
        }

        public double CalculatePerimeter()
        {
            return 2 * Math.PI * radius;
        }
    }
    class Rectangle : IShape
    {
        double width;
        double height;

        public Rectangle(double width, double height)
        {
            this.width = width;
            this.height = height;
        }

        public double CalculateArea()
        {
            return width * height;
        }

        public double CalculatePerimeter()
        {
            return 2 * (width + height);
        }       
    }
    class Triangle : IShape
    {
        double a;
        double b;
        double c;

        public Triangle(double a, double b, double c)
        {
            this.a = a;
            this.b = b;
            this.c = c;
        }

        public double CalculatePerimeter()
        {
            return a + b + c;
        }

        public double CalculateArea()
        {
            double p = CalculatePerimeter() / 2;
            return Math.Sqrt(p * (p - a) * (p - b) * (p - c));
        }
    }
    public class Array : IOutput, IMath, ISort
    {
        int[] array;
        int count = 0;
        public Array(int count)
        {
            this.count = count;
            array = new int[count];
            Random rand = new Random();
            for (int i = 0; i < count; i++)
            {
                array[i] = rand.Next(1, 50);
            }
        }
              
        public void SortAsc()
        {
            System.Array.Sort(array);
        }
        public void SortDesc()
        {
            System.Array.Sort(array);
            System.Array.Reverse(array);
        }
        public void SortByParam(bool isAsc)
        {
            if (isAsc)
                SortAsc();
            else
                SortDesc();
        }
        public float Avg()
        {
            float avg = 0;
            for (int i = 0; i < count; i++)
            {
                avg += array[i];
            }
            avg = avg / count;
            return avg;
        }

        public int Max()
        {
            return array.Max();
        }

        public int Min()
        {
            return array.Min();
        }

        public bool Search(int valueToSearch)
        {
            if (array.IndexOf(valueToSearch) < 0)
                return false;
            else return true;
        }

        public void Show()
        {
            foreach (var item in array)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
        }

        public void Show(string info)
        {
            Console.WriteLine($"{info}");
            foreach (var item in array)
            {
                Console.Write($"{item} ");
            }
            Console.WriteLine();
        }
                
    }
}