using DesignPatternsSamples.CriationalPatterns.AbstractFactory.Implementations;
using DesignPatternsSamples.CriationalPatterns.AbstractFactory.Interfaces;

namespace DesignPatternsSamples.CriationalPatterns
{
    internal class LanguageCourseClient
    {
        private LanguageCourseFactory languageCourseFactory;
        private Teacher teacher;
        private Book book;
        private SupplementaryMaterial supplementaryMaterial;

        private enum LanguageCourse
        {
            English,
            German
        }

        public void Configure()
        {
            LanguageCourse languageCourse = LanguageCourse.English;

            switch (languageCourse)
            {
                case LanguageCourse.English:
                    languageCourseFactory = new EnglishCourseFactory();                  
                    break;
                case LanguageCourse.German:
                    languageCourseFactory = new GermanCourseFactory();
                    break;
                default:
                    Console.WriteLine("Invalid course");
                    break;
            }

            teacher = languageCourseFactory.ContractTeacher();
            book = languageCourseFactory.PublishBook();
            supplementaryMaterial = languageCourseFactory.CreateSupplementaryMaterial();
        }
    }
}