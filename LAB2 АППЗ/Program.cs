using System;
using System.Text;

namespace UniversitySimulation
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.OutputEncoding = Encoding.UTF8;

            Console.WriteLine("=== СИМУЛЯЦІЯ НАВЧАЛЬНОГО ПРОЦЕСУ У ВНЗ ===");
            Console.WriteLine("-------------------------------------------");

            Teacher teacherAlex = new Teacher("Професор Олександр");
            Teacher teacherElena = new Teacher("Доцент Олена");

            StudentGroup groupId11 = new StudentGroup("ІД-11", 1);
            
            for (int i = 1; i <= 11; i++)
            {
                bool hasLaptop = (i != 5);
                bool hasAudio = (i != 2);
                var student = new Student($"Студент_{i}", 1, hasLaptop, hasAudio);
                
                if (i != 3) 
                {
                    student.SubmittedWorksCount = 4;
                }

                groupId11.AddStudent(student);
            }

            Discipline oop = DisciplineFactory.CreateDiscipline("ооп");
            Discipline english = DisciplineFactory.CreateDiscipline("англійська");

            oop.OnDisciplineAlert += HandleDisciplineNotification;
            english.OnDisciplineAlert += HandleDisciplineNotification;

            Console.WriteLine($"\n>>> Запуск симуляції для дисципліни: {oop.Name} (Група {groupId11.Name})");
            oop.ProcessSimulation(groupId11, teacherAlex);

            Console.WriteLine($"\n>>> Запуск симуляції для дисципліни: {english.Name} (Група {groupId11.Name})");
            english.ProcessSimulation(groupId11, teacherElena);

            Console.WriteLine("\n>>> Перевірка правила: один викладач не може одночасно вести дві дисципліни");
            teacherAlex.StartTeaching("Основи ШІ");
            try 
            {
                oop.ProcessSimulation(groupId11, teacherAlex);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ПОМИЛКА ЛОГІКИ]: {ex.Message}");
            }

            Console.WriteLine("\n-------------------------------------------");
            Console.WriteLine("Симуляцію завершено. Натисніть будь-яку клавішу для виходу.");
            Console.ReadKey();
        }

        private static void HandleDisciplineNotification(object sender, DisciplineEventArgs e)
        {
            Console.WriteLine($"[СПОСТЕРІГАЧ] Дисципліна: {e.DisciplineName} | Об'єкт: {e.StudentName} -> {e.Message}");
        }
    }
}