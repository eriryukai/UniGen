#pragma once
#include "Core/Types/ComPtr.h"
#include <d3d12.h>
#include <dxgi1_6.h>
#include <D3Dcompiler.h>
#include "include/d3dx12/d3dx12.h"

#include <glm/glm.hpp>

class GraphicFactory
{
public:
	GraphicFactory();
	~GraphicFactory();

	void InitializeRHI();

	////////////////////
	///
	/// Helper
	///
	///////////////////
	
	/* Helper function for acquiring the first available hardware adapter that supports Direct3D 12.
	 *  If no such adapter can be found, *ppAdapter will be set to nullptr.
	 */
	void GetHardwareAdapter(_In_ IDXGIFactory1* pFactory,
							_Outptr_result_maybenull_ IDXGIAdapter1** ppAdapter,
							bool requestHighPerformanceAdapter = false);

    static const UINT FrameCount = 2;

    struct Vertex
    {
        //@TODO: Replace with GLM
        glm::vec3 position;
        glm::vec4 color;
    };

    // Pipeline objects.
    CD3DX12_VIEWPORT m_viewport;
    CD3DX12_RECT m_scissorRect;
    TComPtr<IDXGISwapChain3> m_swapChain;
    TComPtr<ID3D12Device> m_device;
    TComPtr<ID3D12Resource> m_renderTargets[FrameCount];
    TComPtr<ID3D12CommandAllocator> m_commandAllocator;
    TComPtr<ID3D12CommandQueue> m_commandQueue;
    TComPtr<ID3D12RootSignature> m_rootSignature;
    TComPtr<ID3D12DescriptorHeap> m_rtvHeap;
    TComPtr<ID3D12PipelineState> m_pipelineState;
    TComPtr<ID3D12GraphicsCommandList> m_commandList;
    UINT m_rtvDescriptorSize;

    // App resources.
    TComPtr<ID3D12Resource> m_vertexBuffer;
    D3D12_VERTEX_BUFFER_VIEW m_vertexBufferView;

    // Synchronization objects.
    UINT m_frameIndex;
    HANDLE m_fenceEvent;
    TComPtr<ID3D12Fence> m_fence;
    UINT64 m_fenceValue;

    // Helper function for resolving the full path of assets.
    std::wstring GetAssetFullPath(LPCWSTR assetName);

    void LoadPipeline();
    void LoadAssets();
    void PopulateCommandList();
    void WaitForPreviousFrame();

    // Viewport dimensions.
    UINT m_width;
    UINT m_height;
    float m_aspectRatio;

    // Adapter info.
    bool m_useWarpDevice;

private:
    // Root assets path.
    std::wstring m_assetsPath;
};

