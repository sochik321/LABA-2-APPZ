using System;

namespace UniversitySimulation
{
    // Клас аргументів події для сповіщення про недопуск студента або інші критичні зміни
    public class DisciplineEventArgs : EventArgs
    {
        public string StudentName { get; }
        public string DisciplineName { get; }
        public string Message { get; }

        public DisciplineEventArgs(string studentName, string disciplineName, string message)
        {
            StudentName = studentName;
            DisciplineName = disciplineName;
            Message = message;
        }
    }
}