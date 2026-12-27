#include "Window.h"

Window::Window(const WindowSpecification& specification)
	: m_Specification(specification)
{
}

Window::~Window()
{
	Uninitialize();
}

bool Window::Initialize()
{
	if (!SDL_Init(SDL_INIT_VIDEO))
	{
		SDL_LogError(SDL_LOG_CATEGORY_ERROR, "Could not initialize SDL: %s", SDL_GetError());
		return false;
	}
	m_SdlInitialized = true;

	return CreateNativeWindow();
}

void Window::Tick(float DeltaTime)
{
	SDL_Event Event;
	while (SDL_PollEvent(&Event))
	{
		if (Event.type == SDL_EVENT_QUIT || Event.type == SDL_EVENT_WINDOW_CLOSE_REQUESTED)
		{
			m_ShouldClose = true;
		}
	}
}

void Window::Uninitialize()
{
	Close();
	if (m_SdlInitialized)
	{
		SDL_Quit();
		m_SdlInitialized = false;
	}
}

void Window::Close()
{
	if (m_Window)
	{
		SDL_DestroyWindow(m_Window);
		m_Window = nullptr;
	}
}

HWND Window::GetWindowHWND(SDL_Window* window)
{
	SDL_PropertiesID props = SDL_GetWindowProperties(window);
	if (!props) {
		return nullptr;
	}

	return static_cast<HWND>(
		SDL_GetPointerProperty(props, SDL_PROP_WINDOW_WIN32_HWND_POINTER, nullptr)
		);
}

bool Window::CreateNativeWindow()
{
	SDL_WindowFlags Flags = m_Specification.Flags;
	if (m_Specification.bIsFullScreen)
	{
		Flags |= SDL_WINDOW_FULLSCREEN;
	}
	if (m_Specification.bIsBorderless)
	{
		Flags |= SDL_WINDOW_BORDERLESS;
	}
	if (m_Specification.bIsMinimized)
	{
		Flags |= SDL_WINDOW_MINIMIZED;
	}
	if (m_Specification.bIsMaximized)
	{
		Flags |= SDL_WINDOW_MAXIMIZED;
	}

	m_Window = SDL_CreateWindow(m_Specification.Title, m_Specification.Width, m_Specification.Height, Flags);
	if (!m_Window)
	{
		SDL_LogError(SDL_LOG_CATEGORY_ERROR, "Could not create window: %s", SDL_GetError());
		return false;
	}
	return true;
}
