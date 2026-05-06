using DesignPatterns.BuilderPattern.StepWiseBuilder;

namespace DesignPatternTests.BuilderPattern.StepWiseBuilder
{
    public class CarBuilderTest
    {
        [Fact]
        public void BuildCar_ShouldReturnCar()
        {
            // Arrange
            var builder = new CarBuilder();
            // Act
            var car = builder.WithEngine("V6").WithWheels(4).Build();
            // Assert
            Assert.Equal("V6", car.Engine);
            Assert.Equal(4, car.Wheels);
        }
    }
}
