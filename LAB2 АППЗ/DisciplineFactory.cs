using System;

namespace UniversitySimulation
{
    public static class DisciplineFactory
    {
        public static Discipline CreateDiscipline(string type)
        {
            return type.ToLower() switch
            {
                "ооп" => new OopDiscipline(),
                "архітектура" or "архітектура пз" => new ArchitectureDiscipline(),
                "англійська" or "англійська мова" => new EnglishDiscipline(),
                _ => throw new ArgumentException($"Невідомий тип дисципліни: {type}")
            };
        }
    }
}