using System.Collections.Generic;

public class Course { 

   public string CourseName;
   public string Professor;
   private List<Student> students = new List<Student> ();

public Course ( string coursename, string professor) 
 { 
   CourseName = coursename;
   Professor = professor;
 }

public void DisplayCourse()
 {
   Console.WriteLine ($"Curso: {CourseName}, Professor: {Professor}");
   Console.WriteLine("Estudantes:");

      foreach (var student in students){ 
      student.Display_Info();   
    }
    
   Console.WriteLine();
 }

public void AddStudent(Student student)
 { 
    students.Add(student);
 }

public void RemoveStudent(Student student)
 {
    students.Remove(student);
 }
}