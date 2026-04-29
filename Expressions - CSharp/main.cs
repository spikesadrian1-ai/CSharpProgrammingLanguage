using System;
using System.IO.MemoryMappedFiles;
using System.Linq.Expressions;

void main()
{

    //var a = 1 + 2 * 3;
    //          O
    //         / \
    //          
    //
    //

    //Func<int> five = () => 5;
    Func<int> five = () => { return 5; };
    five.Dump();

    Expression<Func<int>> five_exp = () => 5;
    five_exp.Dump();

    string url ="";
    CreateUrl(url, "name", "age");

    /// SLOW
    ///
                                                                      // thousand bytes of shared memory
    using (var mmf = MemoryMappedFile.CreateNew("Shared Memory Demo", 1000))
    using (var accessor = mmf.CreateViewAccessor())
    {
        accessor.Write(500, 123);
        Console.ReadLine();
    }

    using (var mmf = MemoryMappedFile.OpenExisting("Shared Memory Demo"))
    using (var accessor = mmf.CreateViewAccessor())
    {
        accessor.ReadInt32(500).Dump();
    }

    /// POINTERS
    ///
    unsafe
    {                                                                
        using (var mmf = MemoryMappedFile.CreateNew("Shared Memory Demo", 1000))
        using (var accessor = mmf.CreateViewAccessor())
        {
            byte* pointer = (byte*)accessor.SafeMemoryMappedViewHandle.DangerousGetHandle().ToPointer();
            pointer += 500;
            int* intPointer = (int*)pointer;
            *intPointer = 123;
            Console.ReadLine();
        }

        using (var mmf = MemoryMappedFile.OpenExisting("Shared Memory Demo"))
        using (var accessor = mmf.CreateViewAccessor())
        {
            accessor.ReadInt32(500).Dump();
        }

    }


    ////////////////////////////////////////////////////
    ///

    Foo(() => Console.WriteLine("Hello World");
}

class SafeMemoryMappedFile : SafeDisposable
{
    readonly MemoryMappedFile _mmFile;
    readonly MemoryMappedViewAccessor _accessor;
    unsafe byte* _pointer;

    public int Length { get; private set; }

    public MemoryMappedViewAccessor Accessor
    {
        get { AssertSafe(); return _accessor; }
    }

    public unsafe byte* Pointer
    {
        get { AssertSafe(); return _pointer; }
    }

    public unsafe SafeMemoryMappedFile(MemoryMappedFile _mmFile)
    {
        _mmFile = mmFile;
        _accessor = _mmFile.CreateViewAccessor();
        _pointer = (byte*)_accessor.SafeMemoryMappedViewHandle.DangerousGetHandle();
        Length = (int)_accessor.Capacity;
    }

    unsafe protected override void DisposeCore()
    {
        base.DisposeCore();
        _accessor.Dispose();
        _mmFile.Dispose();
        _pointer = null;
    }
}

abstract class MutexFreePipe : SafeDisposable
{ 
    
}


/////////////////////////////////////////////////////////
///

/// How to treat a Function as a Value
void Foo (Action a)
{
    a();
}

/// Tells compiler we want to treat the code as data
/// construct a code DOM
/// complete static Type Safety
void Foo(Expression<Action> a)
{
    a.Dump();
}

/// complete static Type Safety
void Foo(Expression<Action> a)
{
    if (a.Body is MethodCallExpression mce)
    {
        mce.Method.Dump("Method");
        mce.Arguments.Dump("Arguments");
    }
}

