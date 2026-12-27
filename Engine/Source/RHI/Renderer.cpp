#include "Renderer.h"
#include "GraphicFactory.h"

Renderer::Renderer()
{
}

Renderer::~Renderer()
{
}

void Renderer::Initialize()
{
}

void Renderer::UnInitialize()
{
}

void Renderer::BeginRender()
{
}

void Renderer::EndRender()
{
}

void Renderer::Present()
{
}

void Renderer::Flip()
{
}

void Renderer::DrawTriangle()
{
}

void Renderer::InitializeFactory()
{
	m_GraphicFactory = std::make_unique<GraphicFactory>();
	if (m_GraphicFactory)
	{
		m_GraphicFactory->InitializeRHI();
	}
}
