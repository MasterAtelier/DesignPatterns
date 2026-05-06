using DesignPatterns.BuilderPattern.ClassicBuilder;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatternTests.BuilderPattern.ClassicBuilder
{
    public class SportsCarBuilderTest
    {
        [Fact]
        public void BuildSportsCar_ShouldReturnSportsCar()
        {
            // Arrange
            var builder = new SportsCarBuilder();
            // Act
            builder.BuildEngine();
            builder.BuildWheels();
            builder.BuildGPS();
            var car = builder.GetCar();
            // Assert
            Assert.Equal("V8 Engine", car.Engine);
            Assert.Equal(4, car.Wheels);
            Assert.True(car.GPS);
        }
    }
}
