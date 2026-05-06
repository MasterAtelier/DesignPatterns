using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.BuilderPattern.FluentBuilderWithRecursiveGenerics
{
    public class EmployeeBuilder : FluentBuilderWithRecursiveGenericsPersonBuilder<EmployeeBuilder>
    {
        public EmployeeBuilder WorkAs(string position)
        {
            person.position = position;
            return this;
        }
    }
}
