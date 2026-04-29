// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

#region Single Instance Delegate

Del del = new Del(MyMethod1);
del += MyMethod2;
del += MyMethod3;

//del -= MyMethod2;

del();

#endregion Single Instance Delegate

#region Multicast Delegate
/// Multi-Casting Delegates
/// multiple instances of the delegate 'Del'
Del del1, del2, del3, del4;
del1 = new Del(MyMethod1);
del2 = new Del(MyMethod2);
del3 = new Del(MyMethod3);

/// del4 points to all methods
/// order of methods change be arranged as needed
/// will be executed in that same order
del4 = del1 + del2 + del3;
//del4 = del1 + del2 + del3 - del2;

del4();

void MyMethod1() => Console.WriteLine("Method One Called");
void MyMethod2() => Console.WriteLine("Method Two Called");
void MyMethod3() => Console.WriteLine("Method Three Called");

#endregion Multicast Delegate

#region Return Type Delegate

DelInt delInt1, delInt2, delInt3, delInt4;
DelInt delInt = new DelInt(MyMethodInt1);
delInt1 = new DelInt(MyMethodInt1);
delInt2 = new DelInt(MyMethodInt2);
delInt3 = new DelInt(MyMethodInt3);

delInt4 = delInt1 + delInt2 + delInt3;

//int result = delInt();
//delInt4();

Console.WriteLine("Result = " /* + delInt1*/);

//void MyMethodInt1(out int num) { num = 1; }
int MyMethodInt1(out int num) { return num = 1; }
int MyMethodInt2(out int num) { return num = 2; }
int MyMethodInt3(out int num) { return num = 3; }

#endregion Return Type Delegate

delegate int DelInt(out int num);
delegate void Del();
