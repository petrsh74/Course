abstract class Worker
{
    public abstract void Print();
}

class President : Worker
{
    public override void Print()
    {
        Console.WriteLine("Президент керує");
    }
}

class Security : Worker
{
    public override void Print()
    {
        Console.WriteLine("Охорона охороняє");
    }
}

class Manager : Worker
{
    public override void Print()
    {
        Console.WriteLine("Менеджер працює");
    }
}

class Engineer : Worker
{
    public override void Print()
    {
        Console.WriteLine("Інженер розробляє");
    }
}

class Program
{
    static void Main()
    {
        Worker[] staff = {
            new President(),
            new Security(),
            new Manager(),
            new Engineer()
        };

        foreach (Worker w in staff)
        {
            w.Print();
        }
    }
}
