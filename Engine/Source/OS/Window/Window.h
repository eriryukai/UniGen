#pragma once

#include <SDL3/SDL.h>
#include <Windows.h>

struct WindowSpecification
{
	const char* Title = "";
	int Width;
	int Height;
	bool bIsFullScreen = false;
	bool bIsBorderless = false;
	bool bIsMinimized = false;
	bool bIsMaximized = false;
	SDL_WindowFlags Flags = SDL_WINDOW_RESIZABLE;
};

class Window
{
public:
	explicit Window(const WindowSpecification& specification = {});
	~Window();

	bool Initialize();
	void Tick(float DeltaTime);
	void Uninitialize();

	bool ShouldClose() const { return m_ShouldClose; }
	SDL_Window* GetNativeWindow() const { return m_Window; }
	const WindowSpecification& GetSpecification() const { return m_Specification; }

	HWND GetWindowHWND(SDL_Window* window);

private:
	bool CreateNativeWindow();
	void Close();

	WindowSpecification m_Specification;
	SDL_Window* m_Window = nullptr;
	bool m_SdlInitialized = false;
	bool m_ShouldClose = false;
};
