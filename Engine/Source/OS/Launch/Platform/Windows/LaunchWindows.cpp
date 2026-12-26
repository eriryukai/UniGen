// Copyright (c) CreationArt. All Rights Reserved.

#ifdef MORTAR_PLATFORM_WINDOWS

#include <windows.h>
#include "Application.h"

int WINAPI WinMain(_In_ HINSTANCE hInstance, _In_opt_ HINSTANCE hPrevInstance, _In_ LPSTR lpCmdLine, _In_ int nCmdShow)
{
	(void)hInstance;
	(void)hPrevInstance;
	(void)lpCmdLine;
	(void)nCmdShow;

	ApplicationSpecification Spec;
	Spec.WindowHeight = 720;
	Spec.WindowWidth = 1280;
	Spec.WindowTitle = "UniGen";
	Application* App = new Application(Spec);
	if (!App)
	{
		return 1;
	}

	App->Initialize();
	App->Tick();
	App->Uninitialize();
	delete App;
	return 0;
}

#endif // MORTAR_PLATFORM_WINDOWS
