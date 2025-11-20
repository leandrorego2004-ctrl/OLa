public class Menu
{
    private Dictionary<int, Student> studentDictionary;
    private Course oopCourse;
    private Course appCourse;

    // Construtor: recebe os dados criados no Program
    public Menu(Dictionary<int, Student> students, Course oop, Course app)
    {
        studentDictionary = students;
        oopCourse = oop;
        appCourse = app;
    }

    // Método principal do menu
    public void Show()
    {
        int opcao = -1;

        while (opcao != 0)
        {
            Console.WriteLine("\n===== MENU PRINCIPAL =====");
            Console.WriteLine("1 - Procurar Estudante por ID");
            Console.WriteLine("2 - Mostrar Médias por Disciplina");
            Console.WriteLine("3 - Mostrar Boletins Gerais");
            Console.WriteLine("4 - Mostrar Curso OOP");
            Console.WriteLine("5 - Mostrar Curso APP");
            Console.WriteLine("0 - Sair");
            Console.Write("Escolha uma opção: ");

            if (!int.TryParse(Console.ReadLine(), out opcao))
            {
                Console.WriteLine("Opção inválida! Tente novamente.");
                continue;
            }

            Console.WriteLine();

            switch (opcao)
            {
                case 1:
                    SearchStudentByID();
                    break;

                case 2:
                    DisplaySubjectAverages();
                    break;

                case 3:
                    GenerateReportCards();
                    break;

                case 4:
                    oopCourse.DisplayCourse();
                    break;

                case 5:
                    appCourse.DisplayCourse();
                    break;

                case 0:
                    Console.WriteLine("A sair do programa...");
                    break;

                default:
                    Console.WriteLine("Opção inválida.");
                    break;
            }

            if (opcao != 0)
            {
                Console.WriteLine("\nPrima ENTER para continuar...");
                Console.ReadKey();
                Console.Clear();
            }
        }
    }

    // 🔹 Procurar estudante por ID
    private void SearchStudentByID()
    {
        Console.Write("Insira o ID do estudante: ");
        if (int.TryParse(Console.ReadLine(), out int id))
        {
            if (studentDictionary.ContainsKey(id))
            {
                var aluno = studentDictionary[id];
                Console.WriteLine($"Encontrado: {aluno.Name}, Idade: {aluno.Age}, ID: {aluno.StudentID}");
            }
            else
            {
                Console.WriteLine("ID não encontrado.");
            }
        }
        else
        {
            Console.WriteLine("Entrada inválida.");
        }
    }

    // 🔹 Mostrar médias por disciplina
    private void DisplaySubjectAverages()
    {
        Console.WriteLine("=== Médias por Disciplina ===\n");

        var disciplinas = studentDictionary.Values
            .SelectMany(s => s.GetGrades().Keys)
            .Distinct();

        foreach (var disciplina in disciplinas)
        {
            Console.WriteLine($"--- {disciplina} ---");
            foreach (var aluno in studentDictionary.Values)
            {
                if (aluno.GetGrades().TryGetValue(disciplina, out var notas))
                {
                    double mediaAluno = notas.Average();
                    Console.WriteLine($"{aluno.Name}: {string.Join(", ", notas)} → Média: {mediaAluno:F2}");
                }
            }
            Console.WriteLine();
        }
    }

    // 🔹 Mostrar boletins gerais
    private void GenerateReportCards()
    {
        Console.WriteLine("=== Classificações Gerais ===\n");

        foreach (var aluno in studentDictionary.Values)
        {
            double mediaGeral = aluno.GetOverallAverage();
            string letra = mediaGeral switch
            {
                >= 18 => "A+",
                >= 16 => "A",
                >= 14 => "B",
                >= 12 => "C",
                >= 10 => "D",
                _ => "F"
            };

            Console.WriteLine($"{aluno.Name} → Média Geral: {mediaGeral:F2} → Classificação: {letra}");
        }
    }
}