using DesignPatterns.BuilderPattern.StepWiseBuilder.Model;
using DesignPatterns.BuilderPattern.StepWiseBuilder.Interface;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.BuilderPattern.StepWiseBuilder
{
    public class CarBuilder : ICarBuilder, IEngineBuilder, IWheelsBuilder, ICarBuildComplete
    {
        private Car car = new Car();

        public IEngineBuilder Start() => this;

        public IWheelsBuilder WithEngine(string engine)
        {
            car.Engine = engine;
            return this;
        }

        public ICarBuildComplete WithWheels(int wheels)
        {
            car.Wheels = wheels;
            return this;
        }

        public Car Build()
        {
            return car;
        }
    }
}
