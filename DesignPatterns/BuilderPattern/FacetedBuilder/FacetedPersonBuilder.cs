using DesignPatterns.BuilderPattern.FacetedBuilder.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.BuilderPattern.FacetedBuilder
{
    public class FacetedPersonBuilder
    {
        protected Person person = new Person();

        public PersonJobBuilder Works => new PersonJobBuilder(person);
            public PersonAddressBuilder Lives => new PersonAddressBuilder(person);
    
            public Person Build() => person;
    }
}
