using DesignPatterns.BuilderPattern.FacetedBuilder.Model;

namespace DesignPatterns.BuilderPattern.FacetedBuilder
{
    public class PersonJobBuilder : FacetedPersonBuilder
    {
        public PersonJobBuilder(Person person)
        {
            this.person = person;
        }
        public PersonJobBuilder At(string company)
        {
            person.Company = company;
            return this;
        }
        public PersonJobBuilder As(string job)
        {
            person.Job = job;
            return this;
        }
    }
}