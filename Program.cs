using System;

class Person
{
    // Private field-ler
    private string name;
    private int age;

    // Getter ve Setter metodları
    public string GetName()
    {
        return name;
    }

    public void SetName(string name)
    {
        this.name = name;
    }

    public int GetAge()
    {
        return age;
    }

    public void SetAge(int age)
    {
        this.age = age;
    }

    // Melumatlari ekrana cixaran metod
    public void DisplayInfo()
    {
        Console.WriteLine("Name: " + name);
        Console.WriteLine("Age: " + age);
    }
}

// Student clasi Person-dan miras alir
class Student : Person
{
    private int grade;

    public int GetGrade()
    {
        return grade;
    }

    public void SetGrade(int grade)
    {
        this.grade = grade;
    }

    public void Study()
    {
        Console.WriteLine("Telebe tehsil aril.");
    }
}

// Teacher classı Person-dan miras alır
class Teacher : Person
{
    private string subject;

    public string GetSubject()
    {
        return subject;
    }

    public void SetSubject(string subject)
    {
        this.subject = subject;
    }

    public void Teach()
    {
        Console.WriteLine("Mellim ders deyir");
    }
}

// Main proqram
class Program
{
    static void Main(string[] args)
    {
        // Telebe obyekti
        Student student = new Student();
        student.SetName("Ali");
        student.SetAge(20);
        student.SetGrade(3);

        student.DisplayInfo();
        Console.WriteLine("Grade: " + student.GetGrade());
        student.Study();

        Console.WriteLine();

        // Mellim obyekti
        Teacher teacher = new Teacher();
        teacher.SetName("Veli");
        teacher.SetAge(40);
        teacher.SetSubject("Programlashdirma");

        teacher.DisplayInfo();
        Console.WriteLine("Fenn: " + teacher.GetSubject());
        teacher.Teach();
    }
}