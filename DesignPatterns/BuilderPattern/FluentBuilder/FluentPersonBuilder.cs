using DesignPatterns.BuilderPattern.FluentBuilder.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.BuilderPattern.FluentBuilder
{
    public class FluentPersonBuilder
    {
        protected Person person = new Person();
        
        public FluentPersonBuilder Called(string name)
        {
            person.Name = name;
            return this;
        }

        public FluentPersonBuilder WorksAs(string position)
        {
            person.Position = position;
            return this;
        }

        public Person Build()
        {
            return person;
        }
    }
}
