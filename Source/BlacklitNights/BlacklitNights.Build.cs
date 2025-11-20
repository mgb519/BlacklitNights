// Copyright Epic Games, Inc. All Rights Reserved.

using UnrealBuildTool;

public class BlacklitNights : ModuleRules
{
	public BlacklitNights(ReadOnlyTargetRules Target) : base(Target)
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
			"BlacklitNights",
			"BlacklitNights/Variant_Platforming",
			"BlacklitNights/Variant_Platforming/Animation",
			"BlacklitNights/Variant_Combat",
			"BlacklitNights/Variant_Combat/AI",
			"BlacklitNights/Variant_Combat/Animation",
			"BlacklitNights/Variant_Combat/Gameplay",
			"BlacklitNights/Variant_Combat/Interfaces",
			"BlacklitNights/Variant_Combat/UI",
			"BlacklitNights/Variant_SideScrolling",
			"BlacklitNights/Variant_SideScrolling/AI",
			"BlacklitNights/Variant_SideScrolling/Gameplay",
			"BlacklitNights/Variant_SideScrolling/Interfaces",
			"BlacklitNights/Variant_SideScrolling/UI"
		});

		// Uncomment if you are using Slate UI
		// PrivateDependencyModuleNames.AddRange(new string[] { "Slate", "SlateCore" });

		// Uncomment if you are using online features
		// PrivateDependencyModuleNames.Add("OnlineSubsystem");

		// To include OnlineSubsystemSteam, add it to the plugins section in your uproject file with the Enabled attribute set to true
	}
}
