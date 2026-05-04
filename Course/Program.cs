using System;

class Course
{
    public string Name { get; set; }
    public int Duration { get; set; } 

    public Course(string name, int duration)
    {
        Name = name;
        Duration = duration;
    }

    public override string ToString()
    {
        return $"Курс: {Name}, тривалість: {Duration} годин";
    }
}

class OnlineCourse : Course
{
    public string Platform { get; set; }

    public OnlineCourse(string name, int duration, string platform)
        : base(name, duration)
    {
        Platform = platform;
    }

    public override string ToString()
    {
        return $"Онлайн-курс: {Name}, тривалість: {Duration} годин, платформа: {Platform}";
    }
}

class Program
{
    static void Main()
    {
        Course c1 = new Course("математика", 40);
        Course c2 = new Course("укр мова", 60);

        OnlineCourse oc1 = new OnlineCourse("C#", 30, ".net");
        OnlineCourse oc2 = new OnlineCourse("структури даних", 50, "");

        Console.WriteLine(c1);
        Console.WriteLine(c2);
        Console.WriteLine(oc1);
        Console.WriteLine(oc2);
    }
}
