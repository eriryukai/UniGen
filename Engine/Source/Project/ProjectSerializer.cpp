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
	std::ifstream stream(filepath);
	if (!stream)
	{
		std::print("[ProjectSerializer] Failed to open project file.\n");
		return false;
	}
	try
	{
		const YAML::Node data = YAML::Load(stream);
		if (!data.IsMap() || !data["Project"] || !data["Project"]["Name"])
			return false;

		const YAML::Node projectNode = data["Project"];
		ProjectConfig& config = m_Project->m_Config;
		config.Name = projectNode["Name"].as<std::string>();
		config.AssetDirectory = projectNode["AssetDirectory"].as<std::string>(config.AssetDirectory);
		config.ProjectFileName = filepath.filename().string();
		config.ProjectDirectory = filepath.parent_path().string();
	}
	catch (const YAML::Exception& exception)
	{
		std::print("[ProjectSerializer] Failed to parse project file: {}\n", exception.what());
		return false;
	}

	m_Project->OnDeserialized();
	return true;
}
