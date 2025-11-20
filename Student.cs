 public class Student {

   public string Name;
   public int Age;
   public int StudentID;
   //private List <int > grades = new List <int >() ;

   // Dicionário para armazenar as notas por disciplina
    private Dictionary<string, List<int>> grades = new Dictionary<string, List<int>>();
 
 public Student (string name , int age, int studentid) 
 { 
    Name = name;
    Age = age;
    StudentID = studentid;   
 }

    public void Display_Info()
    {
        Console.WriteLine($"Nome: {Name}, Idade: {Age}, Nº: {StudentID}");
    }

    // Adiciona nota a uma disciplina
    public void AddGrade(string subject, int grade)
    {
        if (!grades.ContainsKey(subject))
        {
            grades[subject] = new List<int>();
        }
        grades[subject].Add(grade);
    }

    // Retorna todas as notas
    public Dictionary<string, List<int>> GetGrades()
    {
        return grades;
    }

    // Média de uma disciplina específica
    public double GetAverageForSubject(string subject)
    {
        if (grades.ContainsKey(subject) && grades[subject].Count > 0)
            return grades[subject].Average();
        else
            return 0;
    }

    //média geral de todas as disciplinas
    public double GetOverallAverage()
    {
        var allGrades = grades.Values.SelectMany(g => g);
        return allGrades.Any() ? allGrades.Average() : 0;
    }






}