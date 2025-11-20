public class Program
{
    private Dictionary<int, Student> studentDictionary = new();

    public static void Main()
    {
        Program program = new Program();
        program.Run();
    }

    public void Run()
    {
        // Criar estudantes
        Student Carlos = new("Carlos", 20, 1234);
        Student Leandro = new("Leandro", 21, 1122);
        Student Tânia = new("Tânia", 19, 1123);

        // Adicionar ao Dicionário 
        studentDictionary.Add(Carlos.StudentID, Carlos);
        studentDictionary.Add(Leandro.StudentID, Leandro);
        studentDictionary.Add(Tânia.StudentID, Tânia);

        // Criação dos Crusos ("OOP";"APP")
        Course oop = new("Programação", "Carla");
        Course app = new("Aplicações", "Delfim");

        // Adicionar Alunos aos Respetivos Cursos - ("OOP";"APP")
        oop.AddStudent(Carlos);
        oop.AddStudent(Leandro);
        oop.AddStudent(Tânia);
        app.AddStudent(Carlos);
        app.AddStudent(Leandro);
        app.AddStudent(Tânia);

        // Notas OOP - Adicionar Notas á Disciplina "OOP"
        Carlos.AddGrade("OOP", 15);
        Carlos.AddGrade("OOP", 11);
        Leandro.AddGrade("OOP", 14);
        Leandro.AddGrade("OOP", 7);
        Tânia.AddGrade("OOP", 19);
        Tânia.AddGrade("OOP", 17);

        // Notas APP - Adicionar Notas á Disciplina "APP"
        Carlos.AddGrade("APP", 18);
        Carlos.AddGrade("APP", 8);
        Leandro.AddGrade("APP", 16);
        Leandro.AddGrade("APP", 11);
        Tânia.AddGrade("APP", 17);
        Tânia.AddGrade("APP", 13);

        // Criar e mostrar o menu
        Menu menu = new Menu(studentDictionary, oop, app);
        menu.Show();
    }
}
    

 
