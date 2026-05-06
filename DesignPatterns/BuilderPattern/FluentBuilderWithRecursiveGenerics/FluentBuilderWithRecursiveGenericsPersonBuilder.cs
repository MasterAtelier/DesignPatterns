using DesignPatterns.BuilderPattern.FluentBuilderWithRecursiveGenerics.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.BuilderPattern.FluentBuilderWithRecursiveGenerics
{
    public class FluentBuilderWithRecursiveGenericsPersonBuilder<SELF> where SELF : FluentBuilderWithRecursiveGenericsPersonBuilder<SELF>
    {
        protected Person person = new Person();
        public SELF Called(string name)
        {
            person.Name = name;
            return (SELF)this;
        }
        public Person Build() => person;
    }
   
}
