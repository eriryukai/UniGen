using System;
using Sharpmake;

[module: Sharpmake.Include("ThirdParty/ThirdParty.sharpmake.cs")]

[Sharpmake.Generate]
public class EngineProject : Project
{
    public EngineProject()
    {
        Name = "Engine";
        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));
        SourceRootPath = @"[project.SharpmakeCsPath]\Source";

        // Added for c++20 module support. Currently, sharpmake doesnt properly support c++20 modules. So at least, this will recognize the module extensions
        SourceFilesExtensions.Add(".ixx");
        SourceFilesCompileExtensions.Add(".ixx");
        // "All Modules Are Public" from the VC++ Directories project page
        CustomProperties.Add("AllProjectBMIsArePublic", "false");
        // PublicModuleDirectories: "Public C++ Module Directories" from the VC++ Directories project page
        CustomProperties.Add("PublicModuleDirectories", @"$(ProjectDir)..\Public");

        // Shader sources under Source/Shaders are listed in Solution Explorer (Sharpmake mirrors disk folders).
        SourceFilesExtensions.Add(".hlsl");
        SourceFilesExtensions.Add(".hlsli");
        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;
    }

    [Configure()]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "Engine";
        conf.ProjectFileName = "[project.Name]_[target.Platform]";
        conf.AllowUpperPath = true;
        conf.ProjectPath = @"[project.SharpmakeCsPath]\Intermediate\ProjectFiles";
        conf.TargetPath = @"[project.SharpmakeCsPath]\Binaries\[target.Platform]\[conf.Name]";
        conf.IntermediatePath = @"[project.SharpmakeCsPath]\Intermediate\Build\[project.Name]\[target.Platform]\[conf.Name]";

        if (target.Platform == Platform.win64)
            conf.Options.Add(Options.Vc.Linker.SubSystem.Windows);
            conf.Defines.Add("UNICODE");
            conf.Defines.Add("_UNICODE");

        // Nuget Dependencies
        conf.ReferencesByNuGetPackage.Add("Microsoft.Direct3D.D3D12", "1.621.0");

        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\Source");
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\ThirdParty\SDL\include");
        conf.AddPrivateDependency<SDL3Project>(target);
        conf.LibraryFiles.Add("user32.lib", "gdi32.lib", "winmm.lib", "imm32.lib", "ole32.lib", "oleaut32.lib", "version.lib", "setupapi.lib", "advapi32.lib", "shell32.lib", "gameinput.lib");
        conf.AddPrivateDependency<DirectX12Project>(target);
        conf.AddPrivateDependency<ChocProject>(target);
        conf.AddPrivateDependency<NFDExtendedProject>(target);
        conf.AddPrivateDependency<GLMProject>(target);
        conf.AddPrivateDependency<YamlCppProject>(target);

        // Platform defines for the multi-platform entry point (Launch.cpp).
        if (target.Platform == Platform.win64)
        {
            conf.Defines.Add("MORTAR_PLATFORM_WINDOWS");
            conf.ExportDefines.Add("MORTAR_PLATFORM_WINDOWS");
        }

        //@TODO: Build a shader compilation pipeline. Currently, we hardcoded the shader to compile as a post build step.
        conf.EventPostBuild.Add(@"fxc /nologo /T vs_5_0 /E VSMain /Fo ""$(OutDir)shaders_VSMain.cso"" ""[project.SharpmakeCsPath]\Source\Shaders\shaders.hlsl""");
        conf.EventPostBuild.Add(@"fxc /nologo /T ps_5_0 /E PSMain /Fo ""$(OutDir)shaders_PSMain.cso"" ""[project.SharpmakeCsPath]\Source\Shaders\shaders.hlsl""");

        conf.Options.Add(Options.Vc.General.PlatformToolset.v145);
        conf.Options.Add(Options.Vc.Compiler.CppLanguageStandard.Latest);
    }
}