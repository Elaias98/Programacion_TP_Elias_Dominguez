// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class TrabajoPractico1 : ModuleRules
{
	public TrabajoPractico1(ReadOnlyTargetRules Target) : base(Target)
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
			"TrabajoPractico1",
			"TrabajoPractico1/Variant_Platforming",
			"TrabajoPractico1/Variant_Platforming/Animation",
			"TrabajoPractico1/Variant_Combat",
			"TrabajoPractico1/Variant_Combat/AI",
			"TrabajoPractico1/Variant_Combat/Animation",
			"TrabajoPractico1/Variant_Combat/Gameplay",
			"TrabajoPractico1/Variant_Combat/Interfaces",
			"TrabajoPractico1/Variant_Combat/UI",
			"TrabajoPractico1/Variant_SideScrolling",
			"TrabajoPractico1/Variant_SideScrolling/AI",
			"TrabajoPractico1/Variant_SideScrolling/Gameplay",
			"TrabajoPractico1/Variant_SideScrolling/Interfaces",
			"TrabajoPractico1/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
