using DesignPatternsSamples.CriationalPatterns.AbstractFactory.Interfaces;

namespace DesignPatternsSamples.CriationalPatterns.AbstractFactory.Implementations
{
    internal class EnglishCourseFactory : LanguageCourseFactory
    {
        public Teacher ContractTeacher()
        {
            Console.WriteLine("Contract English teacher");

            return new EnglishTeacher();
        }

        public Book PublishBook()
        {
            Console.WriteLine("Publishing English book");

            return new EnglishBook();
        }

        public SupplementaryMaterial CreateSupplementaryMaterial()
        {
            Console.WriteLine("Creating English supplermentary material");

            return new EnglishSupplementaryMaterial();
        }
    }
}
