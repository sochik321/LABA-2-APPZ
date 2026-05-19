using System;
using System.Collections.Generic;

namespace UniversitySimulation
{
    public enum ActivityType
    {
        Lecture,
        Practical,
        Laboratory,
        CourseWork,
        ModuleControl,
        Exam,
        Credit
    }

    public class Student
    {
        public string Name { get; private set; }
        public int Course { get; private set; }
        public bool HasLaptop { get; set; }
        public bool HasAudioEquipment { get; set; }
        public int SubmittedWorksCount { get; set; }

        public Student(string name, int course, bool hasLaptop, bool hasAudioEquipment)
        {
            Name = name;
            Course = course;
            HasLaptop = hasLaptop;
            HasAudioEquipment = hasAudioEquipment;
            SubmittedWorksCount = 0;
        }
    }

    public class Teacher
    {
        public string Name { get; private set; }
        public List<string> CurrentDisciplines { get; private set; } = new List<string>();

        public Teacher(string name)
        {
            Name = name;
        }

        public bool CanTeach(string disciplineName)
        {
            // Викладач не може вести одночасно заняття з кількох різних дисциплін
            return CurrentDisciplines.Count == 0 || CurrentDisciplines.Contains(disciplineName);
        }

        public void StartTeaching(string disciplineName)
        {
            if (!CanTeach(disciplineName))
                throw new InvalidOperationException($"{Name} вже викладає іншу дисципліну!");
            
            if (!CurrentDisciplines.Contains(disciplineName))
                CurrentDisciplines.Add(disciplineName);
        }

        public void StopTeaching(string disciplineName)
        {
            CurrentDisciplines.Remove(disciplineName);
        }
    }

    public class StudentGroup
    {
        public string Name { get; private set; }
        public int Course { get; private set; }
        public List<Student> Students { get; private set; } = new List<Student>();

        public StudentGroup(string name, int course)
        {
            Name = name;
            Course = course;
        }

        public void AddStudent(Student student)
        {
            Students.Add(student);
        }
    }
}