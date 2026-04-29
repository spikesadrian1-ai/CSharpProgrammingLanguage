// See https://aka.ms/new-console-template for more information
Console.WriteLine("Hello, World!");

#region Procademy Using Delegates As A Callback Function

/// Pass a method to another argument
void printMoney(int price) => Console.WriteLine($"Price is {price}", price);

void printNumber(int num) => Console.WriteLine($"Number is {num}", num);

void printHelper(int x, PrintDelegate del) => del(x);

printHelper(100, printMoney);

printHelper(10, printNumber);

/// Returning a
ReturnDelegate Demo()
{
    return Print;
}

void Print(string message) => Console.WriteLine("Hello from C#");

ReturnDelegate r = Demo();
r(message: "");

delegate void PrintDelegate(int x);             // Pass a method to another argument
delegate void ReturnDelegate(string message);   // Returning a

#endregion Procademy Using Delegates As A Callback Function
