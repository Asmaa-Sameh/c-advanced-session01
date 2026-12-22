using System;

namespace Assignment_10_ADVC_01;

public class Program
{
    public static void Main()
    {
        // Q1-Q2: Generic class
        Storage<int> storage = new Storage<int>();
        storage.Add(45);
        Console.WriteLine("Stored value: " + storage.Get());

        // Q3: Multiple type parameters
        Entry<int, string> entry = new Entry<int, string>(7, "Computer Science");
        Console.WriteLine($"Entry: {entry.Key} - {entry.Value}");

        // Q4: Generic method
        int a = 3;
        int b = 8;
        TypeUtilities.Exchange(ref a, ref b);
        Console.WriteLine($"After exchange: {a}, {b}");

        // Q5: Find maximum
        Console.WriteLine("Maximum: " + TypeUtilities.Maximum(14, 9));

        // Q6: Generic interface
        NameStore store = new NameStore();
        store.Insert("Sara");
        Console.WriteLine("Stored name: " + store.Find(1));

        // Q7: struct constraint
        NumberSlot<double> numberSlot = new NumberSlot<double>();
        numberSlot.Data = 12.5;
        Console.WriteLine("Number: " + numberSlot.Data);

        // Q8: class constraint
        ObjectSlot<Customer> customerSlot = new ObjectSlot<Customer>();
        customerSlot.Data = new Customer();
        Console.WriteLine("Customer: " + customerSlot.Data.Name);

        // Q9: new() constraint
        ObjectCreator<Customer> creator = new ObjectCreator<Customer>();
        Customer customer = creator.Build();
        Console.WriteLine("Created: " + customer.Name);

        // Q10: Interface constraint
        JobRunner<TaskJob> runner = new JobRunner<TaskJob>();
        runner.Start(new TaskJob());

        // Q11: Base class constraint
        VehicleController<Car> controller = new VehicleController<Car>();
        controller.Start(new Car());

        // Q12: Multiple constraints
        RecordManager<Record> manager = new RecordManager<Record>();
        Record firstRecord = new Record { Number = 15 };
        Record secondRecord = new Record { Number = 21 };
        Console.WriteLine("Larger record: " + manager.Larger(firstRecord, secondRecord).Number);

        // Q13: default keyword
        Console.WriteLine("Default int: " + TypeUtilities.InitialValue<int>());
        Console.WriteLine("Default string: " +
                          (TypeUtilities.InitialValue<string>() ?? "null"));

        // Q14: Safe list
        GuardedList<string> names = new GuardedList<string>();
        names.Add("Ali");
        names.Add("Mona");
        Console.WriteLine("Valid item: " + names.GetAt(1));
        Console.WriteLine("Invalid item: " + (names.GetAt(10) ?? "null"));

        // Q15: Covariance
        ISource<Car> carSource = new CarSource();
        ISource<Vehicle> vehicleSource = carSource;
        Vehicle vehicle = vehicleSource.Produce();
        Console.WriteLine("Produced: " + vehicle.GetType().Name);

        // Q16: Contravariance
        IHandler<Vehicle> vehicleHandler = new VehicleHandler();
        IHandler<Car> carHandler = vehicleHandler;
        carHandler.Process(new Car());

        // Q18: Static members in generic types
        InstanceTracker<int> firstTracker = new InstanceTracker<int>();
        InstanceTracker<int> secondTracker = new InstanceTracker<int>();
        InstanceTracker<string> thirdTracker = new InstanceTracker<string>();

        Console.WriteLine("Int tracker count: " + InstanceTracker<int>.Total);
        Console.WriteLine("String tracker count: " + InstanceTracker<string>.Total);

        // Q19: Generic inheritance
        CustomerService customerService = new CustomerService();
        customerService.Store(new Customer());

        SpecializedService<int> integerService = new SpecializedService<int>();
        integerService.Store(900);

        // Q20: Cache
        TimedCache<string, int> cache = new TimedCache<string, int>();
        cache.Add("score", 95, TimeSpan.FromSeconds(10));

        Console.WriteLine("Cache contains score: " + cache.Contains("score"));
        Console.WriteLine("Cached score: " + cache.Get("score"));

        cache.Remove("score");
        Console.WriteLine("After removal: " + cache.Contains("score"));
    }
}
