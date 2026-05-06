using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.BuilderPattern.StepWiseBuilder.Interface
{
    public interface IWheelsBuilder
    {
        ICarBuildComplete WithWheels(int wheels);
    }
}
