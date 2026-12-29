using System;
using System.Collections.Generic;
using System.Numerics;

// C# Advanced Session01 Assignment
// Student: Ahmed Hamdy
// Submission code: C50-GSatTue-Adv1
// Written in the style of the lecture: internal classes, block bodies,
// Student / Employee / BaseEntity examples, GenericRepository.

#region Q1
// Q1: Generics allow you to write classes, interfaces and methods with
// type parameters. The actual type is specified when the code is used,
// not when it is written. Key highlights from the lecture:
// Type-safe: errors are caught at compile time.
// Reusable: one implementation works for many types.
// Better performance: no boxing/unboxing for value types.
// Cleaner code: avoids code duplication.

#endregion

#region Q2
// Q2: Generic class Box<T> with Add and Get methods.
internal class Box<T>
{
    private T value = default!;

    public void Add(T value)
    {
        this.value = value;
    }

    public T Get()
    {
        return value;
    }
}

#endregion

#region Q3
// Q3: In a generic class, T belongs to the whole class and all its
// members, like Box<int> and MyStack<Student> in the lecture.
// In a generic method, T belongs to that method only and is decided
// at each call, like Swap<T>(ref T x, ref T y) in the lecture.

#endregion

#region Q4
// Q4: Generic method Print<T>(T item).
internal partial class Utility
{
    public static void Print<T>(T item)
    {
        Console.WriteLine(item);
    }
}

#endregion

#region Q5
internal partial class Utility
{
    // Q5: Generic method FindMax<T> that finds maximum value.
    // Student in the lecture implements IComparable<Student> by Id,
    // so the same idea works here for any comparable type.
    public static T FindMax<T>(T x, T y) where T : IComparable<T>
    {
        if (x.CompareTo(y) > 0)
        {
            return x;
        }
        return y;
    }
}

internal class Student : IComparable<Student>
{
    public Student()
    {
    }

    public Student(int id, string name)
    {
        Id = id;
        Name = name;
    }

    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;

    // From the lecture: +ve caller is bigger, -ve caller is smaller,
    // 0 they're equal.
    public int CompareTo(Student? other)
    {
        return Id > other!.Id ? 1 : Id == other.Id ? 0 : -1;
    }

    public override string ToString()
    {
        return $"Id: {Id}, Name: {Name}";
    }
}

#endregion

#region Q6
// Q6: A generic interface declares operations for a type supplied later.
// In the lecture: IGenericRepository<T> with Add, Delete, Get, GetAll,
// implemented by GenericRepository<T> where T : BaseEntity.
internal class BaseEntity
{
    public int Id { get; set; }
}

internal class Employee : BaseEntity
{
    public string Name { get; set; } = string.Empty;
}

internal interface IRepository<T> where T : BaseEntity
{
    void Add(T item);
    void Delete(int id);
    T Get(int id);
    List<T> GetAll();
}

internal class GenericRepository<T> : IRepository<T> where T : BaseEntity
{
    public List<T> Items { get; set; } = new List<T>();

    public void Add(T item)
    {
        Items.Add(item);
    }

    public void Delete(int id)
    {
        Items.Remove(Get(id));
    }

    public T Get(int id)
    {
        return Items.Find(x => x.Id == id)!;
    }

    public List<T> GetAll()
    {
        return Items;
    }
}

#endregion

#region Q7
// Q7: The struct constraint allows only value types
// (including nullable value types). Reference types are not allowed.
// Lecture slide example: Box<T> where T : struct with Value property.
internal class MaxValue<T> where T : struct
{
    public T Value { get; set; }

    public MaxValue(T value)
    {
        Value = value;
    }
}

#endregion

#region Q8
// Q8: The class constraint allows only reference types.
// Lecture slide example: Repository<T> where T : class.
internal class Repository<T> where T : class
{
    public T? Value { get; set; }
}

#endregion

#region Q9
// Q9: The new() constraint allows creation of new T()
// inside the generic type. T must have a public parameterless constructor.
// Lecture slide example: Factory<T> where T : new().
internal class Factory<T> where T : new()
{
    public T Create()
    {
        return new T();
    }
}


#endregion

#region Q10
// Q10: Interface constraint: T must implement a specific interface.
// Lecture slide examples: Logger<T> where T : ILoggable,
// Printer<T> where T : IPrintable so we can call item.Print().
internal interface IPrintable
{
    void Print();
}

internal class Printer<T> where T : IPrintable
{
    public void Print(T item)
    {
        item.Print(); // We can call Print() because of the constraint
    }
}

internal class Report : IPrintable
{
    public void Print()
    {
        Console.WriteLine("Report");
    }
}

#endregion

#region Q11
// Q11: Base class constraint: T or its derived types must inherit
// from BaseClass. Lecture slide example: Service<T> where T : Person.
// Also GenericRepository<T> where T : BaseEntity in the lecture demo.
internal class Person
{
    public string Name { get; set; } = string.Empty;
}

internal class Service<T> where T : Person
{
    public T Person { get; set; } = default!;
}

#endregion

#region Q12
// Q12: Multiple constraints are combined in one where clause.
// Lecture demo: Sum<T>(T x, T y) where T : INumber<T>, IComparable<T>, new()
internal class Calculator
{
    public static T Sum<T>(T x, T y) where T : INumber<T>, IComparable<T>, new()
    {
        return x + y;
    }
}

#endregion

#region Q13
// Q13: default(T) returns the default value of T:
// null for reference types, 0 for numeric types, false for bool.

#endregion

#region Q14
// Q14: SafeList<T> returns default when the index is invalid.
internal class SafeList<T>
{
    private List<T> items = new List<T>();

    public void Add(T item)
    {
        items.Add(item);
    }

    public T Get(int index)
    {
        if (index >= 0 && index < items.Count)
        {
            return items[index];
        }
        return default!;
    }
}

#endregion

#region Q15
// Q15: Covariance: a producer of a derived type can be used as a
// producer of its base type. The out keyword marks T as output-only.
internal interface IProducer<out T>
{
    T Produce();
}

internal class Animal
{
    public virtual string Speak()
    {
        return "Animal sound";
    }
}

internal class Dog : Animal
{
    public override string Speak()
    {
        return "Woof";
    }
}

internal class DogProducer : IProducer<Dog>
{
    public Dog Produce()
    {
        return new Dog();
    }
}

#endregion

#region Q16
// Q16: Contravariance: a consumer of a base type can be used as a
// consumer of a derived type. The in keyword marks T as input-only.
internal interface IConsumer<in T>
{
    void Consume(T item);
}

internal class AnimalConsumer : IConsumer<Animal>
{
    public void Consume(Animal animal)
    {
        Console.WriteLine(animal.Speak());
    }
}

#endregion

#region Q17
// Q17: Covariance (out) is for producing/returning values: derived to base.
// Contravariance (in) is for consuming/accepting values: base to derived.

#endregion

#region Q18
// Q18: Each closed generic type has its own copy of static members.
// Counter<int>.Count and Counter<string>.Count are separate variables.
internal class Counter<T>
{
    public static int Count;

    public Counter()
    {
        Count++;
    }
}

#endregion

#region Q19
// Q19: A generic class can inherit from another generic class by
// passing its type parameter to the base class, or fixing a concrete type.
internal class NamedBox<T> : Box<T>
{
    public string Name { get; set; } = string.Empty;

    public NamedBox(string name, T value)
    {
        Name = name;
        Add(value);
    }
}

#endregion

#region Q20
// Q20: Generic Cache<TKey, TValue> with Add, Get, Remove, Contains,
// and expiration support. Lecture slide: Cache<T> where T : notnull
// prevents nullable reference types.
internal class Cache<TKey, TValue> where TKey : notnull
{
    private class Entry
    {
        public TValue Value = default!;
        public DateTime ExpiresAt;
    }

    private Dictionary<TKey, Entry> cache = new Dictionary<TKey, Entry>();

    public void Add(TKey key, TValue value, TimeSpan duration)
    {
        cache[key] = new Entry
        {
            Value = value,
            ExpiresAt = DateTime.UtcNow.Add(duration)
        };
    }

    public TValue Get(TKey key)
    {
        if (!cache.TryGetValue(key, out Entry? entry))
        {
            return default!;
        }
        if (DateTime.UtcNow > entry.ExpiresAt)
        {
            cache.Remove(key);
            return default!;
        }
        return entry.Value;
    }

    public bool Remove(TKey key)
    {
        return cache.Remove(key);
    }

    public bool Contains(TKey key)
    {
        if (!cache.TryGetValue(key, out Entry? entry))
        {
            return false;
        }
        if (DateTime.UtcNow > entry.ExpiresAt)
        {
            cache.Remove(key);
            return false;
        }
        return true;
    }
}

#endregion

internal class Program
{
    static void Main(string[] args)
    {
        #region Generics Intro
        Box<int> box = new Box<int>();
        box.Add(42);
        Console.WriteLine($"Q2 Box<int>: {box.Get()}");

        Console.Write("Q4 Print<string>: ");
        Utility.Print("Hello Generics");

        Console.WriteLine($"Q5 FindMax(10, 25): {Utility.FindMax(10, 25)}");
        Student amr = new Student(10, "Amr");
        Student ziad = new Student(20, "Ziad");
        Console.WriteLine($"Q5 FindMax(Student): {Utility.FindMax(amr, ziad)}");
        #endregion

        #region Generic Interface
        GenericRepository<Employee> employeeRepository = new GenericRepository<Employee>();
        employeeRepository.Add(new Employee() { Id = 1, Name = "Ali" });
        employeeRepository.Add(new Employee() { Id = 2, Name = "Omar" });
        List<Employee> employees = employeeRepository.GetAll();
        foreach (Employee employee in employees)
        {
            Console.WriteLine($"Q6 Id: {employee.Id}, EmpName: {employee.Name}");
        }
        #endregion

        #region Generic Constraint
        Console.WriteLine($"Q7 MaxValue<int>: {new MaxValue<int>(10).Value}");
        Console.WriteLine($"Q8 Repository<string>: {new Repository<string>() { Value = "Route" }.Value}");
        Console.WriteLine($"Q9 Factory<Student>: {new Factory<Student>().Create()}");
        Console.Write("Q10 Printer<Report>: ");
        new Printer<Report>().Print(new Report());
        Console.WriteLine($"Q11 Service<Person>: {new Service<Person>() { Person = new Person() { Name = "Ahmed" } }.Person.Name}");
        Console.WriteLine($"Q12 Sum<float>(10, 15): {Calculator.Sum<float>(10, 15)}");
        Console.WriteLine($"Q13 default(int): {default(int)}, default(string): {default(string) ?? "null"}");

        SafeList<int> safeList = new SafeList<int>();
        safeList.Add(100);
        Console.WriteLine($"Q14 SafeList valid: {safeList.Get(0)}, invalid: {safeList.Get(99)}");
        #endregion

        IProducer<Animal> producer = new DogProducer();
        Console.WriteLine($"Q15 Covariance: {producer.Produce().Speak()}");

        IConsumer<Dog> consumer = new AnimalConsumer();
        Console.Write("Q16 Contravariance: ");
        consumer.Consume(new Dog());

        Console.WriteLine("Q17 Covariance = out (produce), Contravariance = in (consume)");

        Counter<int> counter1 = new Counter<int>();
        Counter<int> counter2 = new Counter<int>();
        Counter<string> counter3 = new Counter<string>();
        Console.WriteLine($"Q18 Counter<int>.Count: {Counter<int>.Count}, Counter<string>.Count: {Counter<string>.Count}");
        Console.WriteLine($"Q19 NamedBox<string>: {new NamedBox<string>("MyBox", "Value").Get()}");

        Cache<string, int> cache = new Cache<string, int>();
        cache.Add("score", 95, TimeSpan.FromMinutes(5));
        Console.WriteLine($"Q20 Cache Get: {cache.Get("score")}, Contains: {cache.Contains("score")}");
        cache.Remove("score");
        Console.WriteLine($"Q20 Cache after Remove Contains: {cache.Contains("score")}");
    }
}
