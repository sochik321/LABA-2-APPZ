using System;
using System.Collections.Generic;

namespace UniversitySimulation
{
    // Абстрактний базовий клас дисципліни
    public abstract class Discipline
    {
        public string Name { get; protected set; }
        public List<ActivityType> AllowedActivities { get; protected set; } = new List<ActivityType>();
        public int TargetCourse { get; protected set; }

        // Подія для реалізації патерну Observer (Спостерігач)
        public event EventHandler<DisciplineEventArgs> OnDisciplineAlert;

        protected void RaiseAlert(string studentName, string message)
        {
            OnDisciplineAlert?.Invoke(this, new DisciplineEventArgs(studentName, this.Name, message));
        }

        public abstract bool CheckEquipment(Student student);

        public virtual void ProcessSimulation(StudentGroup group, Teacher teacher)
        {
            // Перевірка обмежень викладача
            if (!teacher.CanTeach(this.Name))
            {
                RaiseAlert("Група: " + group.Name, $"Викладач {teacher.Name} зайнятий іншою дисципліною.");
                return;
            }

            teacher.StartTeaching(this.Name);

            // Перевірка обмежень курсу
            if (group.Course >= 3)
            {
                RaiseAlert("Група: " + group.Name, $"Групи 3-го курсу і вище не можуть вивчати {this.Name}.");
                return;
            }

            // Перевірка чисельності підгруп (мінімум 10 осіб для лаб/практичних)
            if (group.Students.Count < 10)
            {
                RaiseAlert("Група: " + group.Name, $"Неможливо розбити на підгрупи. Менше 10 чоловік.");
                return;
            }

            foreach (var student in group.Students)
            {
                // Перевірка технічних засобів для навчання
                if (!CheckEquipment(student))
                {
                    RaiseAlert(student.Name, "Неможливо навчатися: відсутнє обов'язкове обладнання (ноутбук/комп'ютер).");
                    continue;
                }

                // Симуляція перевірки допуску за кількістю зданих робіт
                if (student.SubmittedWorksCount < 3)
                {
                    RaiseAlert(student.Name, "НЕ ДОПУЩЕНО до МКР або іспиту (немає зданих робіт протягом семестру).");
                }
                else
                {
                    RaiseAlert(student.Name, "Автоматично виставлено залік / Допущено до іспиту.");
                }
            }

            teacher.StopTeaching(this.Name);
        }
    }

    // Конкретні реалізації дисциплін
    public class OopDiscipline : Discipline
    {
        public OopDiscipline()
        {
            Name = "ООП";
            TargetCourse = 1;
            AllowedActivities.AddRange(new[] { ActivityType.Lecture, ActivityType.Laboratory, ActivityType.ModuleControl, ActivityType.Exam, ActivityType.Credit });
        }

        public override bool CheckEquipment(Student student) => student.HasLaptop;
    }

    public class ArchitectureDiscipline : Discipline
    {
        public ArchitectureDiscipline()
        {
            Name = "Архітектура ПЗ";
            TargetCourse = 2;
            AllowedActivities.AddRange(new[] { ActivityType.Lecture, ActivityType.Laboratory, ActivityType.ModuleControl, ActivityType.Exam, ActivityType.Credit });
        }

        public override bool CheckEquipment(Student student) => student.HasLaptop;
    }

    public class EnglishDiscipline : Discipline
    {
        public EnglishDiscipline()
        {
            Name = "Англійська мова";
            TargetCourse = 1;
            AllowedActivities.AddRange(new[] { ActivityType.Practical, ActivityType.ModuleControl, ActivityType.Credit });
        }

        public override bool CheckEquipment(Student student) => student.HasLaptop && student.HasAudioEquipment;
    }
}