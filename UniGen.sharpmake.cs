using System.Linq;
using Sharpmake;

[module: Sharpmake.Include(@"Engine/Build/TargetTypes.sharpmake.cs")]
[module: Sharpmake.Include(@"Engine/Engine.sharpmake.cs")]
[module: Sharpmake.Include(@"Engine/Editor/Editor.sharpmake.cs")]

[Sharpmake.Generate]
public class UniGenSolution : Sharpmake.Solution
{
    public UniGenSolution()
    {
        Name = "MEX";
        Format = SolutionFormat.Slnx;
        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));
        IsFileNameToLower = false;
    }

    [Configure()]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFileName = "[solution.Name]";
        conf.SolutionPath = @"[solution.SharpmakeCsPath]";
        conf.AddProject<EngineProject>(target);
        // C# projects have no Retail configuration, so Retail builds them as Release.
        var optimization = target.Optimization == Optimization.Retail ? Optimization.Release : target.Optimization;
        conf.AddProject<EditorProject>(TargetTypes.GetCSharpTarget(optimization).Single(t => t.DevEnv == target.DevEnv));
    }
}

public static class Main
{
    [Sharpmake.Main]
    public static void SharpmakeMain(Sharpmake.Arguments arguments)
    {
        KitsRootPaths.SetUseKitsRootForDevEnv(DevEnv.vs2026, KitsRootEnum.KitsRoot10, Options.Vc.General.WindowsTargetPlatformVersion.Latest);
        arguments.Generate<UniGenSolution>();
    }
}