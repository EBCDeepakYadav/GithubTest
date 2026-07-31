namespace GithubTest;

public class Hello
{
    public string SayHello() => "Hello, World! from hello class";

    public void printUsername(string username)
    {
        Console.WriteLine($"Hello, {username}!");
    }
    public void printUsername(string username, string greeting)
    {
        Console.WriteLine($"{greeting}, {username}!");
    }
}
