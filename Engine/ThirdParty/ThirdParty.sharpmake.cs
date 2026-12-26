using Sharpmake;

[Sharpmake.Generate]
public class GlfwProject : Project
{
    public GlfwProject()
    {
        Name = "glfw";
        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));

        SourceRootPath = @"[project.SharpmakeCsPath]\glfw\src";
        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;

        SourceFilesExclude.Add(
            "cocoa_init.m", "cocoa_joystick.m", "cocoa_monitor.m", "cocoa_window.m", "nsgl_context.m",
            "cocoa_time.c",
            "linux_joystick.c", "posix_module.c", "posix_poll.c", "posix_thread.c", "posix_time.c", "macos_time.c",
            "wl_init.c", "wl_monitor.c", "wl_window.c",
            "x11_init.c", "x11_monitor.c", "x11_window.c", "xkb_unicode.c", "glx_context.c"
        );
    }

    [Configure()]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "ThirdParty";
        conf.ProjectFileName = "[project.Name]_[target.Platform]";
        conf.ProjectPath = @"[project.SharpmakeCsPath]\..\Intermediate\ProjectFiles";
        conf.TargetPath = @"[project.SharpmakeCsPath]\..\Binaries\[target.Platform]\[conf.Name]";
        conf.IntermediatePath = @"[project.SharpmakeCsPath]\..\Intermediate\Build\[project.Name]\[target.Platform]\[conf.Name]";

        conf.Output = Configuration.OutputType.Lib;

        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\glfw\include");
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\glfw\src");

        conf.Defines.Add("_GLFW_WIN32");
        conf.Defines.Add("UNICODE");
        conf.Defines.Add("_UNICODE");
        conf.Defines.Add("_CRT_SECURE_NO_WARNINGS");

        conf.LibraryFiles.Add("gdi32.lib");
        conf.LibraryFiles.Add("user32.lib");
        conf.LibraryFiles.Add("shell32.lib");

        conf.Options.Add(Options.Vc.General.PlatformToolset.v145);
    }
}

[Export]
public class DirectX12Project : Project
{
    public DirectX12Project()
    {
        Name = "DirectX12";

        SourceFilesExtensions.Clear();
        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;

        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));
    }

    [Configure]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "ThirdParty";
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\..\..\packages\Microsoft.Direct3D.D3D12.1.621.0\build\native\include");

        conf.LibraryFiles.Add("d3d12.lib");
        conf.LibraryFiles.Add("dxgi.lib");
        conf.LibraryFiles.Add("dxguid.lib");
        conf.LibraryFiles.Add("d3dcompiler.lib");
    }
}