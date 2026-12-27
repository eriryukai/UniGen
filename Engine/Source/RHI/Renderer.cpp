#include "Renderer.h"
#include "GraphicFactory.h"

#include <d3d12.h>
#include <dxgi1_6.h>
#include <D3Dcompiler.h>
#include <DirectXMath.h>
#include "include/d3dx12/d3dx12.h"

#include "DXSampleHelper.h"

Renderer::Renderer()
{
}

Renderer::~Renderer()
{
}

void Renderer::Initialize()
{
	m_GraphicFactory = std::make_unique<GraphicFactory>();
	if (!m_GraphicFactory) return;
	m_GraphicFactory->InitializeRHI();
}

void Renderer::UnInitialize()
{
	// Ensure that the GPU is no longer referencing resources that are about to be
	// cleaned up by the destructor.
	m_GraphicFactory->WaitForPreviousFrame();

	CloseHandle(m_GraphicFactory->m_fenceEvent);
}

void Renderer::BeginRender()
{
}

void Renderer::EndRender()
{
	// Execute the command list.
	ID3D12CommandList* ppCommandLists[] = { m_GraphicFactory->m_commandList.Get() };
	m_GraphicFactory->m_commandQueue->ExecuteCommandLists(_countof(ppCommandLists), ppCommandLists);
}

void Renderer::Present()
{
	// Present the frame.
	ThrowIfFailed(m_GraphicFactory->m_swapChain->Present(1, 0));
}

void Renderer::Flip()
{
	m_GraphicFactory->WaitForPreviousFrame();
}

void Renderer::DrawTriangle()
{
	// Record all the commands we need to render the scene into the command list.
	//@TODO: This will be remove as we hardcoded to see triangle. CommandList will be
	//		 populated by our scene system later
	m_GraphicFactory->PopulateCommandList();
}

void Renderer::InitializeFactory()
{
	m_GraphicFactory = std::make_unique<GraphicFactory>();
	if (m_GraphicFactory)
	{
		m_GraphicFactory->InitializeRHI();
	}
}
