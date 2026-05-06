using DesignPatterns.BuilderPattern.FacetedBuilder.Model;

namespace DesignPatterns.BuilderPattern.FacetedBuilder
{
    public class PersonAddressBuilder : FacetedPersonBuilder
    {
        public PersonAddressBuilder(Person person)
        {
            this.person = person;
        }
        public PersonAddressBuilder At(string streetAddress)
        {
            person.Address = streetAddress;
            return this;
        }
        public PersonAddressBuilder In(string city)
        {
            person.City = city;
            return this;
        }

    }
}