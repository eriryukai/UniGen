#include "Application.h"
#include "OS/Window/Window.h"
#include "RHI/Renderer.h"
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
}

void Application::Close()
{
	bIsApplicationRunning = false;
}
