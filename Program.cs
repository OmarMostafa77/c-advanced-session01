using System;


class Program
{
    static void Main()
    {
       
    }
}

// Q1:
// A generic class is a class that has a type placeholder (T) instead of a
// fixed type. The real type is chosen when you use the class, e.g. List<int>.
//
// Why use generics:
// 1. Type safety: type errors are caught at compile time, not at runtime.
// 2. No casting needed when reading values.
// 3. Better performance: no boxing/unboxing for value types.
// 4. Code reuse: one implementation works with many types.



// Q2:
class Container<T>
{
    private T[] _items = new T[10];
    private int _count = 0;
    public void Add(T item) => _items[_count++] = item;
    public T Get(int index) => _items[index];
}

// ============================================================
// Q3:
/* A generic type can have more than one type parameter, separated by commas,
so it can work with several different types at the same time */

    class Pair<TKey, TValue>
    {
        public TKey Key { get; set; }
        public TValue Value { get; set; }                   

        public Pair(TKey key, TValue value)
        {
            Key = key;
            Value = value;
        }
    }
// ============================================================
// Q4: 
/* A generic method has its own type parameter (<T>) declared after the method
 name. It can be written inside a normal (non-generic) class and it works
 with any type */

    static void Swap<T>(ref T a, ref T b)
    {
        T temp = a;
        a = b;
        b = temp;
    }
// ============================================================
// Q5:


{
    static T FindMax<T>(IEnumerable<T> items) where T : IComparable<T>
    {
        T max = default!;
        bool first = true;

        foreach (T item in items)
        {
            if (first || item.CompareTo(max) > 0)
            {
                max = item;
                first = false;
            }
        }

        return max;
    }
// ============================================================
// Q6:
    /* A generic interface is an interface with type parameters. It defines a
       contract that can be implemented for any type */

    interface IRepository<T>
    {
        void Add(T item);
        T? GetById(int id);
        IEnumerable<T> GetAll();
        void Remove(T item);
    }

// ============================================================
// Q7:

/* where T : struct  -> T must be a non-nullable value type (int, double, bool,
 DateTime, any struct...). Reference types like string or classes are not allowed */

    class Wrapper<T> where T : struct
    {
        public T Value;
    }

// ============================================================
// Q8:
// ============================================================
/* where T : class  -> T must be a reference type (class, interface, string,
 array,). Value types like int are not allowed */


class Repo<T> where T : class
    {
        public T? Item = null; 
    }

// ============================================================
// Q9: 

/* where T : new()  -> T must have a public parameterless constructor, so the
 generic code is allowed to write new T().
 It must always be the last constraint in the list */

static T Create<T>() where T : new()
    {
        return new T();
    }

// ============================================================
// Q10: 
/* where T : ISomeInterface  -> T must implement that interface, so the generic
 code can call the interface members on T */


static bool IsGreater<T>(T a, T b) where T : IComparable<T>
    {
        return a.CompareTo(b) > 0;
    }

// ============================================================
// Q11: 
/* where T : BaseClass  -> T must be that class or a class that inherits from it,
   so the generic code can use the members of the base class */

class Animal
    {
        public virtual void Speak() { Console.WriteLine("Some sound"); }
    }

    class Dog : Animal
    {
        public override void Speak() { Console.WriteLine("Woof"); }
    }

    class Zoo<T> where T : Animal
    {
        public void MakeSound(T animal)
        {
            animal.Speak();
        }
    }

// ============================================================
// Q12:
/*Separate the constraints with commas after the same 'where'.
Order: class/struct first, then base class, then interfaces, then new() last.
For several type parameters, each one gets its own 'where' clause */

class Pet : IComparable<Pet>
   {
       public int CompareTo(Pet? other) { return 0; }
   }

   class Factory<T> where T : Pet, IComparable<T>, new()
   {
       public T Make()
       {
           return new T();
       }
   }

   // each type parameter has its own where clause
   class Foo<T, U>
       where T : class
       where U : struct
   {
   }

// ============================================================
// Q13: 
/* Inside generic code we do not know what T is, so we cannot write null or 0.
 default (or default(T)) gives the default value of T:
 - null for reference types
 - 0 for numbers, false for bool
- a struct with all fields set to their defaults for other value types
*/


// ============================================================
// Q14:

    class SafeList<T>
    {
        private List<T> _list = new List<T>();

        public void Add(T item)
        {
            _list.Add(item);
        }

        public T? Get(int index)
        {
            if (index >= 0 && index < _list.Count)
                return _list[index];

            return default;
        }
    }

    public static void Run()
    {
        SafeList<int> s = new SafeList<int>();
        s.Add(10);
        Console.WriteLine(s.Get(0));   
        Console.WriteLine(s.Get(5));   
    }

// ============================================================
// Q15: 
/* Covariance lets you use a more derived type than the one specified.
 The 'out' keyword marks a type parameter as covariant: T can only be used as
 an output return value, never as a method parameter.
 */


// ============================================================
// Q16:
/* Contravariance lets you use a less derived more general type than the one
 specified.
 The 'in' keyword marks a type parameter as contravariant: T can only be used
 as an input method parameter, never as a return value.
 */


// ============================================================
// Q17:
// Covariance (out):
//   - direction: Derived -> Base 
//   - T is used as output (return values)
//
// Contravariance (in):
//   - direction: Base -> Derived 
//   - T is used as input parameters

// Both work only on interfaces and delegates, not on classes.


// ============================================================
// Q18:
// Each closed generic type has its own
// separate copy of the static members. They are not shared between different T.


// ============================================================
// Q19: 
// 1. Close the type: give a real type to the base class.
// 2. Stay generic: pass your own T to the base class.
// 3. Add more type parameters in the derived class.
// 4. Add constraints in the derived class.

// ============================================================
// Q20: 

class Cache<TKey, TValue>
{
    private List<TKey> _keys = new();
    private List<TValue> _values = new();
    private List<DateTime> _expiry = new();

    public void Add(TKey key, TValue value, int seconds)
    {
        Remove(key);   
        _keys.Add(key);
        _values.Add(value);
        _expiry.Add(DateTime.Now.AddSeconds(seconds));
    }

    public bool Contains(TKey key)
    {
        int i = _keys.IndexOf(key);
        if (i == -1) return false;

        if (DateTime.Now > _expiry[i])  
        {
            Remove(key);
            return false;
        }

        return true;
    }

    public TValue? Get(TKey key)
    {
        if (!Contains(key)) return default;
        return _values[_keys.IndexOf(key)];
    }

    public void Remove(TKey key)
    {
        int i = _keys.IndexOf(key);
        if (i == -1) return;

        _keys.RemoveAt(i);
        _values.RemoveAt(i);
        _expiry.RemoveAt(i);
    }
}