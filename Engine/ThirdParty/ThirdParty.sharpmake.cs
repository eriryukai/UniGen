using Sharpmake;

[Sharpmake.Generate]
public class SDL3Project : Project
{
    public SDL3Project()
    {
        Name = "SDL3";
        AddTargets(new Target(
            Platform.win64,
            DevEnv.vs2026,
            Optimization.Debug | Optimization.Release | Optimization.Retail
        ));

        SourceRootPath = @"[project.SharpmakeCsPath]\SDL\src";
        IsFileNameToLower = false;
        IsTargetFileNameToLower = false;

        // Only Windows sources are compiled. Apple (.m/.mm), precompiled-header stubs and the
        // SDL_test helper library are left out.
        SourceFilesExcludeRegex.Add(
            @"\.mm?$",
            @"[/\\]pch(_cpp)?\.c(pp)?$",
            @"[/\\]audio[/\\]aaudio[/\\]",
            @"[/\\]audio[/\\]alsa[/\\]",
            @"[/\\]audio[/\\]coreaudio[/\\]",
            @"[/\\]audio[/\\]dos[/\\]",
            @"[/\\]audio[/\\]dsp[/\\]",
            @"[/\\]audio[/\\]emscripten[/\\]",
            @"[/\\]audio[/\\]haiku[/\\]",
            @"[/\\]audio[/\\]jack[/\\]",
            @"[/\\]audio[/\\]n3ds[/\\]",
            @"[/\\]audio[/\\]netbsd[/\\]",
            @"[/\\]audio[/\\]ngage[/\\]",
            @"[/\\]audio[/\\]ohaudio[/\\]",
            @"[/\\]audio[/\\]openslES[/\\]",
            @"[/\\]audio[/\\]pipewire[/\\]",
            @"[/\\]audio[/\\]ps2[/\\]",
            @"[/\\]audio[/\\]psp[/\\]",
            @"[/\\]audio[/\\]pulseaudio[/\\]",
            @"[/\\]audio[/\\]qnx[/\\]",
            @"[/\\]audio[/\\]sndio[/\\]",
            @"[/\\]audio[/\\]vita[/\\]",
            @"[/\\]camera[/\\]android[/\\]",
            @"[/\\]camera[/\\]coremedia[/\\]",
            @"[/\\]camera[/\\]emscripten[/\\]",
            @"[/\\]camera[/\\]openharmony[/\\]",
            @"[/\\]camera[/\\]pipewire[/\\]",
            @"[/\\]camera[/\\]v4l2[/\\]",
            @"[/\\]camera[/\\]vita[/\\]",
            @"[/\\]core[/\\]android[/\\]",
            @"[/\\]core[/\\]dos[/\\]",
            @"[/\\]core[/\\]freebsd[/\\]",
            @"[/\\]core[/\\]gdk[/\\]",
            @"[/\\]core[/\\]haiku[/\\]",
            @"[/\\]core[/\\]linux[/\\]",
            @"[/\\]core[/\\]macos[/\\]",
            @"[/\\]core[/\\]ngage[/\\]",
            @"[/\\]core[/\\]openbsd[/\\]",
            @"[/\\]core[/\\]openharmony[/\\]",
            @"[/\\]core[/\\]unix[/\\]",
            @"[/\\]dialog[/\\]android[/\\]",
            @"[/\\]dialog[/\\]cocoa[/\\]",
            @"[/\\]dialog[/\\]dummy[/\\]",
            @"[/\\]dialog[/\\]emscripten[/\\]",
            @"[/\\]dialog[/\\]haiku[/\\]",
            @"[/\\]dialog[/\\]unix[/\\]",
            @"[/\\]filesystem[/\\]android[/\\]",
            @"[/\\]filesystem[/\\]cocoa[/\\]",
            @"[/\\]filesystem[/\\]dos[/\\]",
            @"[/\\]filesystem[/\\]dummy[/\\]",
            @"[/\\]filesystem[/\\]emscripten[/\\]",
            @"[/\\]filesystem[/\\]gdk[/\\]",
            @"[/\\]filesystem[/\\]haiku[/\\]",
            @"[/\\]filesystem[/\\]n3ds[/\\]",
            @"[/\\]filesystem[/\\]ngage[/\\]",
            @"[/\\]filesystem[/\\]openharmony[/\\]",
            @"[/\\]filesystem[/\\]posix[/\\]",
            @"[/\\]filesystem[/\\]ps2[/\\]",
            @"[/\\]filesystem[/\\]psp[/\\]",
            @"[/\\]filesystem[/\\]riscos[/\\]",
            @"[/\\]filesystem[/\\]unix[/\\]",
            @"[/\\]filesystem[/\\]vita[/\\]",
            @"[/\\]gpu[/\\]metal[/\\]",
            @"[/\\]gpu[/\\]webgpu[/\\]",
            @"[/\\]haptic[/\\]android[/\\]",
            @"[/\\]haptic[/\\]darwin[/\\]",
            @"[/\\]haptic[/\\]linux[/\\]",
            @"[/\\]hidapi[/\\]android[/\\]",
            @"[/\\]hidapi[/\\]dist[/\\]",
            @"[/\\]hidapi[/\\]documentation[/\\]",
            @"[/\\]hidapi[/\\]doxygen[/\\]",
            @"[/\\]hidapi[/\\]hidapi[/\\]",
            @"[/\\]hidapi[/\\]hidtest[/\\]",
            @"[/\\]hidapi[/\\]ios[/\\]",
            @"[/\\]hidapi[/\\]libusb[/\\]",
            @"[/\\]hidapi[/\\]linux[/\\]",
            @"[/\\]hidapi[/\\]m4[/\\]",
            @"[/\\]hidapi[/\\]mac[/\\]",
            @"[/\\]hidapi[/\\]netbsd[/\\]",
            @"[/\\]hidapi[/\\]pc[/\\]",
            @"[/\\]hidapi[/\\]src[/\\]",
            @"[/\\]hidapi[/\\]subprojects[/\\]",
            @"[/\\]hidapi[/\\]testgui[/\\]",
            @"[/\\]hidapi[/\\]udev[/\\]",
            @"[/\\]hidapi[/\\]windows[/\\]",
            @"[/\\]io[/\\]io_uring[/\\]",
            @"[/\\]io[/\\]n3ds[/\\]",
            @"[/\\]joystick[/\\]android[/\\]",
            @"[/\\]joystick[/\\]apple[/\\]",
            @"[/\\]joystick[/\\]bsd[/\\]",
            @"[/\\]joystick[/\\]darwin[/\\]",
            @"[/\\]joystick[/\\]dos[/\\]",
            @"[/\\]joystick[/\\]emscripten[/\\]",
            @"[/\\]joystick[/\\]haiku[/\\]",
            @"[/\\]joystick[/\\]hidapi[/\\]steam[/\\]",
            @"[/\\]joystick[/\\]linux[/\\]",
            @"[/\\]joystick[/\\]n3ds[/\\]",
            @"[/\\]joystick[/\\]ps2[/\\]",
            @"[/\\]joystick[/\\]psp[/\\]",
            @"[/\\]joystick[/\\]vita[/\\]",
            @"[/\\]loadso[/\\]dlopen[/\\]",
            @"[/\\]loadso[/\\]dummy[/\\]",
            @"[/\\]locale[/\\]android[/\\]",
            @"[/\\]locale[/\\]dummy[/\\]",
            @"[/\\]locale[/\\]emscripten[/\\]",
            @"[/\\]locale[/\\]haiku[/\\]",
            @"[/\\]locale[/\\]macos[/\\]",
            @"[/\\]locale[/\\]n3ds[/\\]",
            @"[/\\]locale[/\\]ngage[/\\]",
            @"[/\\]locale[/\\]openharmony[/\\]",
            @"[/\\]locale[/\\]psp[/\\]",
            @"[/\\]locale[/\\]unix[/\\]",
            @"[/\\]locale[/\\]vita[/\\]",
            @"[/\\]main[/\\]dos[/\\]",
            @"[/\\]main[/\\]emscripten[/\\]",
            @"[/\\]main[/\\]gdk[/\\]",
            @"[/\\]main[/\\]ios[/\\]",
            @"[/\\]main[/\\]n3ds[/\\]",
            @"[/\\]main[/\\]ngage[/\\]",
            @"[/\\]main[/\\]openharmony[/\\]",
            @"[/\\]main[/\\]ps2[/\\]",
            @"[/\\]main[/\\]psp[/\\]",
            @"[/\\]misc[/\\]android[/\\]",
            @"[/\\]misc[/\\]dummy[/\\]",
            @"[/\\]misc[/\\]emscripten[/\\]",
            @"[/\\]misc[/\\]haiku[/\\]",
            @"[/\\]misc[/\\]ios[/\\]",
            @"[/\\]misc[/\\]macos[/\\]",
            @"[/\\]misc[/\\]openharmony[/\\]",
            @"[/\\]misc[/\\]riscos[/\\]",
            @"[/\\]misc[/\\]unix[/\\]",
            @"[/\\]misc[/\\]vita[/\\]",
            @"[/\\]notification[/\\]cocoa[/\\]",
            @"[/\\]notification[/\\]dummy[/\\]",
            @"[/\\]notification[/\\]unix[/\\]",
            @"[/\\]power[/\\]android[/\\]",
            @"[/\\]power[/\\]emscripten[/\\]",
            @"[/\\]power[/\\]haiku[/\\]",
            @"[/\\]power[/\\]linux[/\\]",
            @"[/\\]power[/\\]macos[/\\]",
            @"[/\\]power[/\\]n3ds[/\\]",
            @"[/\\]power[/\\]openharmony[/\\]",
            @"[/\\]power[/\\]psp[/\\]",
            @"[/\\]power[/\\]uikit[/\\]",
            @"[/\\]power[/\\]vita[/\\]",
            @"[/\\]process[/\\]dummy[/\\]",
            @"[/\\]process[/\\]posix[/\\]",
            @"[/\\]render[/\\]gpu[/\\]shaders[/\\]",
            @"[/\\]render[/\\]metal[/\\]",
            @"[/\\]render[/\\]ngage[/\\]",
            @"[/\\]render[/\\]opengles[/\\]",
            @"[/\\]render[/\\]ps2[/\\]",
            @"[/\\]render[/\\]psp[/\\]",
            @"[/\\]render[/\\]vitagxm[/\\]",
            @"[/\\]sensor[/\\]android[/\\]",
            @"[/\\]sensor[/\\]coremotion[/\\]",
            @"[/\\]sensor[/\\]emscripten[/\\]",
            @"[/\\]sensor[/\\]n3ds[/\\]",
            @"[/\\]sensor[/\\]vita[/\\]",
            @"[/\\]test[/\\]",
            @"[/\\]thread[/\\]dos[/\\]",
            @"[/\\]thread[/\\]n3ds[/\\]",
            @"[/\\]thread[/\\]ps2[/\\]",
            @"[/\\]thread[/\\]psp[/\\]",
            @"[/\\]thread[/\\]pthread[/\\]",
            @"[/\\]thread[/\\]vita[/\\]",
            @"[/\\]time[/\\]dummy[/\\]",
            @"[/\\]time[/\\]n3ds[/\\]",
            @"[/\\]time[/\\]ngage[/\\]",
            @"[/\\]time[/\\]psp[/\\]",
            @"[/\\]time[/\\]unix[/\\]",
            @"[/\\]time[/\\]vita[/\\]",
            @"[/\\]timer[/\\]dos[/\\]",
            @"[/\\]timer[/\\]haiku[/\\]",
            @"[/\\]timer[/\\]n3ds[/\\]",
            @"[/\\]timer[/\\]ngage[/\\]",
            @"[/\\]timer[/\\]ps2[/\\]",
            @"[/\\]timer[/\\]psp[/\\]",
            @"[/\\]timer[/\\]unix[/\\]",
            @"[/\\]timer[/\\]vita[/\\]",
            @"[/\\]tray[/\\]cocoa[/\\]",
            @"[/\\]tray[/\\]dummy[/\\]",
            @"[/\\]tray[/\\]unix[/\\]",
            @"[/\\]video[/\\]android[/\\]",
            @"[/\\]video[/\\]arm[/\\]",
            @"[/\\]video[/\\]cocoa[/\\]",
            @"[/\\]video[/\\]directx[/\\]",
            @"[/\\]video[/\\]dos[/\\]",
            @"[/\\]video[/\\]emscripten[/\\]",
            @"[/\\]video[/\\]gdk[/\\]",
            @"[/\\]video[/\\]haiku[/\\]",
            @"[/\\]video[/\\]khronos[/\\]",
            @"[/\\]video[/\\]kmsdrm[/\\]",
            @"[/\\]video[/\\]n3ds[/\\]",
            @"[/\\]video[/\\]ngage[/\\]",
            @"[/\\]video[/\\]openharmony[/\\]",
            @"[/\\]video[/\\]ps2[/\\]",
            @"[/\\]video[/\\]psp[/\\]",
            @"[/\\]video[/\\]qnx[/\\]",
            @"[/\\]video[/\\]raspberry[/\\]",
            @"[/\\]video[/\\]riscos[/\\]",
            @"[/\\]video[/\\]uikit[/\\]",
            @"[/\\]video[/\\]vita[/\\]",
            @"[/\\]video[/\\]vivante[/\\]",
            @"[/\\]video[/\\]wayland[/\\]",
            @"[/\\]video[/\\]x11[/\\]"
        );
    }

    [Configure()]
    public void ConfigureAll(Configuration conf, Target target)
    {
        conf.SolutionFolder = "ThirdParty";
        conf.ProjectFileName = "[project.Name]_[target.Platform]";
        conf.AllowUpperPath = true;
        conf.ProjectPath = @"[project.SharpmakeCsPath]\..\Intermediate\ProjectFiles";
        conf.TargetPath = @"[project.SharpmakeCsPath]\..\Binaries\[target.Platform]\[conf.Name]";
        conf.IntermediatePath = @"[project.SharpmakeCsPath]\..\Intermediate\Build\[project.Name]\[target.Platform]\[conf.Name]";

        conf.Output = Configuration.OutputType.Lib;

        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\SDL\include");
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\SDL\include\build_config");
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\SDL\src");

        conf.Defines.Add("_CRT_SECURE_NO_WARNINGS");
        conf.Defines.Add("UNICODE");
        conf.Defines.Add("_UNICODE");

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

[Export]
public class ChocProject : Project
{
    public ChocProject()
    {
        Name = "Choc";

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
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]");
    }
}

[Generate]
public class NFDExtendedProject : Project
{
    public NFDExtendedProject()
    {
        Name = "NFD-Extended";
        SourceRootPath = @"[project.SharpmakeCsPath]\nativefiledialog-extended\src";
        SourceFilesExtensions.Clear();
        SourceFiles.AddRange(new[]
        {
            @"nfd_win.cpp",
            @"include\nfd.h", @"include\nfd.hpp"
        });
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
        conf.ProjectFileName = "[project.Name]_[target.Platform]";
        conf.AllowUpperPath = true;
        conf.ProjectPath = @"[project.SharpmakeCsPath]\..\Intermediate\ProjectFiles";
        conf.TargetPath = @"[project.SharpmakeCsPath]\..\Binaries\[target.Platform]\[conf.Name]";
        conf.IntermediatePath = @"[project.SharpmakeCsPath]\..\Intermediate\Build\[project.Name]\[target.Platform]\[conf.Name]";
        conf.SolutionFolder = "ThirdParty";
        conf.Output = Configuration.OutputType.Lib;

        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\nativefiledialog-extended\src\include");

        conf.Options.Add(Options.Vc.Compiler.CppLanguageStandard.Latest);
        conf.Options.Add(Options.Vc.Compiler.Exceptions.Enable);
        conf.Defines.Add("WIN32_LEAN_AND_MEAN");
        conf.Defines.Add("NOMINMAX");
    }
}

[Export]
public class GLMProject : Project
{
    public GLMProject()
    {
        Name = "GLM";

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
        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\glm");
    }
}

[Generate]
public class YamlCppProject : Project
{
    public YamlCppProject()
    {
        Name = "yaml-cpp";
        SourceRootPath = @"[project.SharpmakeCsPath]\yaml-cpp\src";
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
        conf.ProjectFileName = "[project.Name]_[target.Platform]";
        conf.AllowUpperPath = true;
        conf.ProjectPath = @"[project.SharpmakeCsPath]\..\Intermediate\ProjectFiles";
        conf.TargetPath = @"[project.SharpmakeCsPath]\..\Binaries\[target.Platform]\[conf.Name]";
        conf.IntermediatePath = @"[project.SharpmakeCsPath]\..\Intermediate\Build\[project.Name]\[target.Platform]\[conf.Name]";

        conf.Output = Configuration.OutputType.Lib;

        conf.IncludePaths.Add(@"[project.SharpmakeCsPath]\yaml-cpp\include");

        conf.Defines.Add("YAML_CPP_STATIC_DEFINE");
        conf.ExportDefines.Add("YAML_CPP_STATIC_DEFINE");

        // yaml-cpp reports malformed documents and missing keys by throwing.
        conf.Options.Add(Options.Vc.Compiler.Exceptions.Enable);
        conf.Options.Add(Options.Vc.Compiler.CppLanguageStandard.CPP20);
        conf.Options.Add(Options.Vc.General.WarningLevel.Level3);
        conf.Options.Add(Options.Vc.General.PlatformToolset.v145);
        conf.Defines.Add("_CRT_SECURE_NO_WARNINGS");
    }
}