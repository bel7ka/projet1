namespace projet_1;

 public class Student
{
    public int id;
    public string name;
    public float average;
    public bool isScholarshipHolder;

    public Student()
    {
        
    }
     public Student(string name, float average, 
     bool isScholarshipHolder)
    {
        this.name = name;
        this.average = average;
        this.isScholarshipHolder = isScholarshipHolder;
    }
     public Student(string name, float average)
    {
        this.name = name;
        this.average = average;
    }
}

class Program
{
   
    static void Main(string[] args)
    {
        Console.WriteLine("Hello, World!");
    }
}
