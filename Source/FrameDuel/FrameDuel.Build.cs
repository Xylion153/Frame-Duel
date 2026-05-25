// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class FrameDuel : ModuleRules
{
	public FrameDuel(ReadOnlyTargetRules Target) : base(Target)
	{
		PCHUsage = PCHUsageMode.UseExplicitOrSharedPCHs;

		PublicDependencyModuleNames.AddRange(new string[] {
			"Core",
			"CoreUObject",
			"Engine",
			"InputCore",
			"EnhancedInput",
			"AIModule",
			"StateTreeModule",
			"GameplayStateTreeModule",
			"UMG",
			"Slate"
		});

		PrivateDependencyModuleNames.AddRange(new string[] { });

		PublicIncludePaths.AddRange(new string[] {
			"FrameDuel",
			"FrameDuel/Variant_Platforming",
			"FrameDuel/Variant_Platforming/Animation",
			"FrameDuel/Variant_Combat",
			"FrameDuel/Variant_Combat/AI",
			"FrameDuel/Variant_Combat/Animation",
			"FrameDuel/Variant_Combat/Gameplay",
			"FrameDuel/Variant_Combat/Interfaces",
			"FrameDuel/Variant_Combat/UI",
			"FrameDuel/Variant_SideScrolling",
			"FrameDuel/Variant_SideScrolling/AI",
			"FrameDuel/Variant_SideScrolling/Gameplay",
			"FrameDuel/Variant_SideScrolling/Interfaces",
			"FrameDuel/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
