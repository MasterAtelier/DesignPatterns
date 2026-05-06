using DesignPatterns.BuilderPattern.FluentBuilderWithRecursiveGenerics;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatternTests.BuilderPattern.FluentBuilderWithRecursiveGenerics
{
    public class FluentBuilderWithRecursiveGenericsTest
    {
        [Fact]
        public void BuildEmployee_ShouldReturnEmployee()
        {
            // Arrange
            var builder = new EmployeeBuilder();
            // Act
            var employee = builder.Called("Alice").WorkAs("Manager").Build();
            // Assert
            Assert.Equal("Alice", employee.Name);
            Assert.Equal("Manager", employee.position);
        }
    }
}
