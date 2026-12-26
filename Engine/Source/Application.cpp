#include "Application.h"
#include <chrono>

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
	}
}

void Application::Uninitialize()
{
	m_Window.reset();
}

void Application::Close()
{
	bIsApplicationRunning = false;
}
