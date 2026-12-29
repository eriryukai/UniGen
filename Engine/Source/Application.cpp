#include "Application.h"
#include "OS/Window/Window.h"
#include "Core/FileSystem.h"
#include "RHI/Renderer.h"
#include <chrono>
#include "Project/Project.h"
#include "Project/ProjectSerializer.h"
#include <cstdio>
#include <filesystem>
#include <format>
#include <print>

// Project path specified as root directory of project (Hardcoded to Samples/Blank)
std::string_view projectPath = "Blank";

Application* Application::s_Instance = nullptr;

Application::Application(const ApplicationSpecification& specification)
	: m_Specification(specification)
{
	s_Instance = this;
}

Application::~Application()
{
	if (s_Instance == this)
	{
		s_Instance = nullptr;
	}
}

void Application::Initialize()
{
	OpenProject();

	WindowSpecification WindowSpec;
	WindowSpec.Title = GetSpecification().WindowTitle;
	WindowSpec.Width = GetSpecification().WindowWidth;
	WindowSpec.Height = GetSpecification().WindowHeight;
	WindowSpec.Flags = SDL_WINDOW_RESIZABLE;
	m_Window = std::make_unique<Window>(WindowSpec);
	if (!m_Window->Initialize())
	{
		Close();
	}

	m_Renderer = std::make_unique<Renderer>();
	if (!m_Renderer)
	{
		return;
	}
	m_Renderer->Initialize();
}

void Application::Tick()
{
	using Clock = std::chrono::steady_clock;
	Clock::time_point LastFrameTime = Clock::now();

	while (bIsApplicationRunning)
	{
		const Clock::time_point Now = Clock::now();
		const float DeltaTime = std::chrono::duration<float>(Now - LastFrameTime).count();
		LastFrameTime = Now;

		m_Window->Tick(DeltaTime);
		if (m_Window->ShouldClose())
		{
			Close();
		}

		m_Renderer->BeginRender();
		m_Renderer->DrawTriangle();
		m_Renderer->EndRender();
		m_Renderer->Present();
		m_Renderer->Flip();
	}
}

void Application::Uninitialize()
{
	m_Renderer.reset();
	m_Window.reset();
	Project::SetActive(nullptr);
}

void Application::Close()
{
	bIsApplicationRunning = false;
}

void Application::OpenProject()
{
	std::shared_ptr<Project> project = std::make_shared<Project>();
	//@TODO: Find project on runtime mode(package) and editor mode(.ugproject). By default, the engine opens the blank project

	// Hardcoded the searching to Samples/Blank/Blank.mproj
	std::filesystem::path projectFile;
	if (const char* basePath = SDL_GetBasePath())
	{
		std::filesystem::path directory = reinterpret_cast<const char8_t*>(basePath);
		for (; directory != directory.parent_path(); directory = directory.parent_path())
		{
			const std::filesystem::path candidate = directory / "Samples" / projectPath / std::format("{}.mproj", projectPath);
			if (FileSystem::Exists(candidate))
			{
				projectFile = candidate;
				break;
			}
		}
	}

	ProjectSerializer serializer(project);
	if (!projectFile.empty() && serializer.Deserialize(projectFile))
	{
		std::println("Opened project '{}'", project->GetConfig().Name);
	}
	else
	{
		std::println("Could not open project '{}', using an empty project", projectPath);
	}
	std::fflush(stdout);

	Project::SetActive(project);
}
