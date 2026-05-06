using DesignPatterns.BuilderPattern.ClassicBuilder.Interfaces;
using DesignPatterns.BuilderPattern.ClassicBuilder.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace DesignPatterns.BuilderPattern.ClassicBuilder
{
    public class SportsCarBuilder : CarBuilder
    {
        public override void BuildEngine()
        {
            car.Engine = "V8 Engine";
        }

        public override void BuildWheels()
        {
            car.Wheels = 4;
        }

        public override void BuildGPS()
        {
            car.GPS = true;
        }
    }
}
