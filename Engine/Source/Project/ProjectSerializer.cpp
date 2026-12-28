#include "ProjectSerializer.h"
#include "yaml-cpp/yaml.h"
#include <filesystem>
#include <fstream>
#include <print>
#include <sstream>

ProjectSerializer::ProjectSerializer(std::shared_ptr<Project> project)
	: m_Project(project)
{
}

void ProjectSerializer::Serialize(const std::filesystem::path& filepath)
{
	m_Project->OnSerialized();
}

bool ProjectSerializer::Deserialize(const std::filesystem::path& filepath)
{
	m_Project->OnDeserialized();
	return true;
}