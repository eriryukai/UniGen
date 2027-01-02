using System;
using Sharpmake;

[module: Sharpmake.Include(@"../Build/TargetTypes.sharpmake.cs")]

[Sharpmake.Generate]
public class EditorProject : CSharpProject
{
    public EditorProject()
    {
        Name = "Editor";
        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;

        AddTargets(TargetTypes.GetCSharpTarget());

        RootPath = @"[project.SharpmakeCsPath]";
        SourceRootPath = @"[project.SharpmakeCsPath]\Source";
    }

    [Configure()]
    public virtual void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "Editor";
        conf.ProjectFileName = "[project.Name]";
        conf.AllowUpperPath = true;
        conf.ProjectPath = @"[project.SharpmakeCsPath]\..\Intermediate\ProjectFiles";
        conf.TargetPath = @"[project.SharpmakeCsPath]\..\Binaries\[target.Platform]\[conf.Name]";
        conf.IntermediatePath = @"[project.SharpmakeCsPath]\..\Intermediate\Build\[project.Name]\[target.Platform]\[conf.Name]";
        conf.Output = Configuration.OutputType.DotNetConsoleApp;

        conf.CustomProperties.Add("CustomOptimizationProperty", $"Custom-{target.Optimization}");
        conf.Options.Add(Sharpmake.Options.CSharp.TreatWarningsAsErrors.Enabled);
    }
}