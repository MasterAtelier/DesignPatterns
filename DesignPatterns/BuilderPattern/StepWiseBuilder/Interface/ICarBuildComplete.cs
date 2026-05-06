using DesignPatterns.BuilderPattern.StepWiseBuilder.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.BuilderPattern.StepWiseBuilder.Interface
{
    public interface ICarBuildComplete
    {
        Car Build();
    }
}
