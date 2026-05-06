using DesignPatterns.BuilderPattern.ClassicBuilder.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.BuilderPattern.ClassicBuilder.Interfaces
{
    public abstract class CarBuilder
    {
        protected Car car = new Car();
        public abstract void BuildEngine();
        public abstract void BuildWheels();
        public abstract void BuildGPS();
        public Car GetCar() => car;
    }
}
