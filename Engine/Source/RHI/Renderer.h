#pragma once

#include <memory>

class GraphicFactory;

class Renderer
{
public:
	Renderer();
	~Renderer();

	void Initialize();
	void UnInitialize();

	// Start the rendering and clear the previous frame. Betwwen BeginRender and EndRender, we populate the commandlist.
	void BeginRender();
	// Close the command recording and execute the command list
	void EndRender();
	// Display the current frame
	void Present();
	// Flip the screen from back-buffer to front buffer
	void Flip();

	void DrawTriangle();

protected:
	void InitializeFactory();
	std::unique_ptr<GraphicFactory> m_GraphicFactory;
};