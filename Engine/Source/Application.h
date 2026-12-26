#pragma once
#include <memory>

struct ApplicationSpecification
{
};

class Application
{
public:
	Application(const ApplicationSpecification& specification);
	virtual ~Application();

	static inline Application& Get() { return *s_Instance; }
	static Application* GetInstance() { return s_Instance; }

	const ApplicationSpecification& GetSpecification() const { return m_Specification; }

	virtual void Initialize();
	virtual void Tick();
	virtual void Uninitialize();

	void Close();
private:
	ApplicationSpecification m_Specification;
	static Application* s_Instance;
	bool bIsApplicationRunning = true;
};