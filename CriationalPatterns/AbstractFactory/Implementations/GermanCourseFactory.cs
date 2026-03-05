using DesignPatternsSamples.CriationalPatterns.AbstractFactory.Interfaces;

namespace DesignPatternsSamples.CriationalPatterns.AbstractFactory.Implementations
{
    internal class GermanCourseFactory : LanguageCourseFactory
    {
        public Teacher ContractTeacher()
        {
            Console.WriteLine("Contracting German Teacher");

            return new GermanTeacher();
        }

        public Book PublishBook()
        {
            Console.WriteLine("Publishing German book");

            return new GermanBook();
        }

        public SupplementaryMaterial CreateSupplementaryMaterial()
        {
            Console.WriteLine("Creating German supplementary material");

            return new GermanSupplementaryMaterial();
        }
    }
}
