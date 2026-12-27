using System;
using Sharpmake;

public class TargetTypes
{
    public static Target[] GetCSharpTarget(Optimization optimization = Optimization.Debug | Optimization.Release)
    {
        return new Target[]
        {
            new Target(
                Platform.anycpu,
                DevEnv.vs2026,
                optimization)
            {
                Framework = DotNetFramework.net10_0
            }
        };
    }
}