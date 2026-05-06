using DesignPatterns.BuilderPattern.FacetedBuilder;

namespace DesignPatternTests.BuilderPattern.FacetedBuilder
{
    public class FacetedPersonBuilderTests
    {
        [Fact]
        public void BuildPerson_ShouldReturnPerson()
        {
            // Arrange
            var builder = new FacetedPersonBuilder();
            // Act
            var person = builder
                .Lives.At("123 Main St").In("Anytown")
                .Works.At("Tech Company").As("Developer")
                .Build();
            // Assert
            Assert.Equal("123 Main St", person.Address);
            Assert.Equal("Anytown", person.City);
            Assert.Equal("Tech Company", person.Company);
            Assert.Equal("Developer", person.Job);
        }
    }
}
