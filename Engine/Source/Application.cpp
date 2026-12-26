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
	}
}

void Application::Uninitialize()
{
}

void Application::Close()
{
	bIsApplicationRunning = false;
}
