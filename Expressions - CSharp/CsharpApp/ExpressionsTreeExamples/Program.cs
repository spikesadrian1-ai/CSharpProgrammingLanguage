// See https://aka.ms/new-console-template for more information
//Console.WriteLine("Hello, World!");


using System.Linq.Expressions;

string url = "";

CreateUrl(url, "name", "age");

//CreateUrl(url, ???).Dump();


//Expression<Function>> five_exp = () => 5;

var user = new User();
user.Name = "asdfghjkl"; 

Expression<Func<User?, object>> exp = user => user.Name;

Console.WriteLine(user.Name);
Console.WriteLine(CreateUrl(url: url, user.Name));

string CreateUrl(string url, params string[] fields)
{
    var selectedFields = string.Join(",", fields);
    return string.Concat(url, "?fields=", selectedFields);
}

// string CreateUrl (string url, ???)
// {
//     return string.Concat(url, "?fields=", ???);
// }

class User
{
    public string Name { get; set; } 
    int Age {get; set;}
}