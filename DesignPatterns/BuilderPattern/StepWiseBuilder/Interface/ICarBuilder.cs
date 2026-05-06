using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.BuilderPattern.StepWiseBuilder.Interface
{
    public interface ICarBuilder
    {
        IEngineBuilder Start();
    }
}
