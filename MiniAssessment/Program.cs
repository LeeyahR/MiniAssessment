using System;
using System.Linq;

namespace MiniAssessment
{
    // Task 1: Finalizable Objects
    class DemoResource
    {
        public string Name { get; set; }

        public DemoResource(string name)
        {
            Name = name;
            Console.WriteLine($"Created: {Name}");
        }

        // Finalizer (Destructor) to demonstrate cleanup
        ~DemoResource()
        {
            Console.WriteLine($"Finalizer called for {Name}");
        }
    }

    // Task 2: Indexers
    class SimpleBag
    {
        private string[] _items = new string[5];

        // Indexer for accessing elements
        public string this[int i]
        {
            get
            {
                if (i >= 0 && i < _items.Length)
                    return _items[i];
                return null;
            }
            set
            {
                if (i >= 0 && i < _items.Length)
                    _items[i] = value;
            }
        }

        // Property to count the number of stored items
        public int Count
        {
            get
            {
                int count = 0;
                foreach (var item in _items)
                    if (item != null) count++;
                return count;
            }
        }
    }

    // Task 3: Operator Overloading
    class Money
    {
        public decimal Amount { get; set; }
        public string Currency { get; set; }

        public Money(decimal amount, string currency)
        {
            Amount = amount;
            Currency = currency;
        }

        // Overload the + operator to add Money objects
        public static Money operator +(Money m1, Money m2)
        {
            if (m1.Currency != m2.Currency)
            {
                Console.WriteLine("Warning: Currencies differ. Returning left value unchanged.");
                return m1;
            }
            return new Money(m1.Amount + m2.Amount, m1.Currency);
        }

        public override string ToString()
        {
            return $"{Amount:F2} {Currency}";
        }
    }

    // Task 4: Anonymous Types with LINQ
    class Student
    {
        public string Name { get; set; }
        public int Score { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            // Task 1: Finalizer Demo            
            Console.WriteLine("=== Task 1: Finalizable Objects ===");
            RunFinalizerDemo();

            // Task 2: Indexer Demo
            Console.WriteLine("\n=== Task 2: Indexers ===");
            RunIndexerDemo();

            // Task 3: Operator Overloading Demo
            Console.WriteLine("\n=== Task 3: Operator Overloading ===");
            RunOperatorDemo();

            
            // Task 4: Anonymous Types + LINQ Demo           
            Console.WriteLine("\n=== Task 4: Anonymous Types with LINQ ===");
            RunLinqDemo();

            Console.WriteLine("\nAll tasks completed!");
        }

        //Task 1 Method
        static void RunFinalizerDemo()
        {
            for (int i = 1; i <= 3; i++)
            {
                var res = new DemoResource($"Resource {i}");
            }

            // Force garbage collection to call finalizers
            GC.Collect();
            GC.WaitForPendingFinalizers();
        }

        //Task 2 Method
        static void RunIndexerDemo()
        {
            var bag = new SimpleBag();
            bag[0] = "Apple";
            bag[1] = "Banana";
            bag[2] = "Cherry";

            for (int i = 0; i < 5; i++)
            {
                Console.WriteLine($"Item {i}: {bag[i]}");
            }

            Console.WriteLine($"Total items in bag: {bag.Count}");
        }

        //Task 3 Method
        static void RunOperatorDemo()
        {
            var m1 = new Money(100.50m, "ZAR");
            var m2 = new Money(50.75m, "ZAR");
            var result = m1 + m2;

            Console.WriteLine($"Sum: {result}");
        }

        //Task 4 Method
        static void RunLinqDemo()
        {
            Student[] students =
            {
                new Student { Name = "Alice", Score = 80 },
                new Student { Name = "Bob", Score = 45 },
                new Student { Name = "Charlie", Score = 60 }
            };

            var results = students
                .Select(s => new { s.Name, Passed = s.Score >= 50 })
                .OrderBy(r => r.Name);

            foreach (var r in results)
            {
                Console.WriteLine($"Name: {r.Name}, Passed: {r.Passed}");
            }
        }
    }
}
