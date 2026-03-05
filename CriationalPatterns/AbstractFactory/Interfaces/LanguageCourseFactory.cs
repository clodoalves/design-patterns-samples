using System;
namespace DesignPatternsSamples.CriationalPatterns.AbstractFactory.Interfaces
{
    internal interface LanguageCourseFactory
    {
        Teacher ContractTeacher();
        Book PublishBook();
        SupplementaryMaterial CreateSupplementaryMaterial();
    }
}