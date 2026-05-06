using DesignPatterns.BuilderPattern.FluentBuilder;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatternTests.BuilderPattern.FluentBuilder
{
    public class FluentBuilderTests
    {
        [Fact]
        public void BuildPerson_ShouldReturnPerson()
        {
            // Arrange
            var builder = new FluentPersonBuilder();
            // Act
            var person = builder.Called("John").WorksAs("Developer").Build();
            // Assert
            Assert.Equal("John", person.Name);
            Assert.Equal("Developer", person.Position);
        }
    }
}
