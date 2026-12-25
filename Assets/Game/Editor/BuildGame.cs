using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class BuildGame
{
    const string ScenePath = "Assets/Game/Scenes/Main.unity";

    static void ValidatePlayableResources(BuildReport report)
    {
        if (report.packedAssets.SelectMany(asset => asset.contents)
            .Any(asset => asset.sourceAssetPath.Replace('\\', '/').EndsWith("/MovementCourse.prefab", StringComparison.Ordinal)))
            throw new BuildFailedException("Player package contains the retired movement fixture.");
        Debug.Log("Packed playable content verified: retired movement fixture excluded.");
    }

    public static void ConfigureDesktop()
    {
        PlayerSettings.resizableWindow = true;
        PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
        PlayerSettings.defaultScreenWidth = 1280;
        PlayerSettings.defaultScreenHeight = 720;
        PlayerSettings.allowFullscreenSwitch = false;
        var icon = AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Game/Branding/icon.png");
        if (icon == null) throw new BuildFailedException("Missing generated application icon.");
        var importer = (TextureImporter)AssetImporter.GetAtPath("Assets/Game/Branding/icon.png");
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
        PlayerSettings.SetIcons(NamedBuildTarget.Unknown, new[] { icon }, IconKind.Any);
        var sizes = PlayerSettings.GetIconSizes(NamedBuildTarget.Standalone, IconKind.Any);
        PlayerSettings.SetIcons(NamedBuildTarget.Standalone, sizes.Select(_ => icon).ToArray(), IconKind.Any);
    }

    [MenuItem("LegendOfCat/Create starter scene")]
    public static void CreateStarterScene()
    {
        if (!File.Exists(ScenePath))
        {
            Directory.CreateDirectory("Assets/Game/Scenes");
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            var camera = new GameObject("Camera").AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 5;
            camera.transform.position = new Vector3(0, 0, -10);
            camera.backgroundColor = new Color(0.08f, 0.1f, 0.16f);
            camera.clearFlags = CameraClearFlags.SolidColor;
            new GameObject("Game").AddComponent<StarterScreen>();
            EditorSceneManager.SaveScene(scene, ScenePath);
        }
        EditorBuildSettings.scenes = new[] { new EditorBuildSettingsScene(ScenePath, true) };
        EditorSceneManager.OpenScene(ScenePath);
    }

    public static void Build()
    {
        CreateStarterScene();
        ConfigureDesktop();
        PlayerSettings.companyName = "LeonHorner";
        PlayerSettings.productName = "LegendOfCat";
        PlayerSettings.bundleVersion = Argument("-releaseVersion");
        var output = Argument("-releaseOutput");
        // Release builds pass the planned notes; validation builds have no published notes.
        var notes = ReadReleaseNotes(OptionalArgument("-releaseNotes"), PlayerSettings.bundleVersion);
        Directory.CreateDirectory(Path.GetDirectoryName(output));
        var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            target = EditorUserBuildSettings.activeBuildTarget,
            locationPathName = output,
            // A fresh asset pack makes the packed-art audit complete, including cached resources.
            options = BuildOptions.CleanBuildCache | BuildOptions.DetailedBuildReport
        });
        if (report.summary.result != BuildResult.Succeeded)
            throw new BuildFailedException("Unity player build failed.");
        BuildScenery.ValidatePackedArt(report);
        GoldenRiverAudioImport.ValidatePackedAudio(report);
        ValidatePlayableResources(report);
        if (notes != null) BundleReleaseNotes(notes, output, PlayerSettings.bundleVersion);
        // GameCI CLI requires this exact success marker for custom build methods.
        // Report success only after Unity and the packed-asset audit have passed.
        Debug.Log("Build succeeded!");
    }

    // Local UI inspection only. No installer, update feed or release publication is produced.
    public static void BuildLinuxCavePreview()
    {
        CaveTerrainImport.BakeMasks();
        BuildPreviewFor(BuildTarget.StandaloneLinux64, caveStart: true);
    }
    public static void BuildPreview() => BuildPreviewFor(BuildTarget.StandaloneWindows64);

    static void BuildPreviewFor(BuildTarget target, bool caveStart = false)
    {
        CreateStarterScene();
        ConfigureDesktop();
        var company = PlayerSettings.companyName;
        var product = PlayerSettings.productName;
        var version = PlayerSettings.bundleVersion;
        var fullscreen = PlayerSettings.fullScreenMode;
        var width = PlayerSettings.defaultScreenWidth;
        var height = PlayerSettings.defaultScreenHeight;
        try
        {
            PlayerSettings.companyName = "LeonHorner";
            PlayerSettings.productName = "LegendOfCat Preview";
            PlayerSettings.bundleVersion = "0.0.0-preview";
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            var output = Argument("-previewOutput");
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            var report = BuildPipeline.BuildPlayer(new BuildPlayerOptions
            {
                scenes = new[] { ScenePath },
                target = target,
                locationPathName = output,
                options = BuildOptions.Development | BuildOptions.CleanBuildCache | BuildOptions.DetailedBuildReport,
                extraScriptingDefines = caveStart
                    ? new[] { "LEGEND_OF_CAT_PREVIEW", "LEGEND_OF_CAT_CAVE_START" }
                    : new[] { "LEGEND_OF_CAT_PREVIEW" }
            });
            if (report.summary.result != BuildResult.Succeeded)
                throw new BuildFailedException(target + " preview build failed.");
            BuildScenery.ValidatePackedArt(report);
            GoldenRiverAudioImport.ValidatePackedAudio(report);
            ValidatePlayableResources(report);
        }
        finally
        {
            PlayerSettings.companyName = company;
            PlayerSettings.productName = product;
            PlayerSettings.bundleVersion = version;
            PlayerSettings.fullScreenMode = fullscreen;
            PlayerSettings.defaultScreenWidth = width;
            PlayerSettings.defaultScreenHeight = height;
        }
    }

    // Fail before building when the planned notes describe another release.
    static string ReadReleaseNotes(string path, string version)
    {
        if (path == null) return null;
        try
        {
            var json = File.ReadAllText(path);
            ReleaseHistory.ParseBundled(json, version);
            return json;
        }
        catch (Exception error)
        {
            throw new BuildFailedException("Release notes for " + version + " are missing or do not match: " + error.Message);
        }
    }

    // <Player>_Data/StreamingAssets is read-only installed content on Windows and Linux.
    static void BundleReleaseNotes(string json, string output, string version)
    {
        var directory = Path.Combine(Path.GetDirectoryName(output),
            Path.GetFileNameWithoutExtension(output) + "_Data", "StreamingAssets");
        Directory.CreateDirectory(directory);
        var target = Path.Combine(directory, ReleaseHistory.BundledFileName);
        File.WriteAllText(target, json, new System.Text.UTF8Encoding(false));
        try { ReleaseHistory.ParseBundled(File.ReadAllText(target), version); }
        catch (Exception error) { throw new BuildFailedException("Bundled release notes could not be verified: " + error.Message); }
    }

    static string OptionalArgument(string key)
    {
        var args = Environment.GetCommandLineArgs();
        var index = Array.IndexOf(args, key);
        if (index < 0) return null;
        if (index + 1 >= args.Length) throw new BuildFailedException("Missing value for " + key);
        return args[index + 1];
    }

    static string Argument(string key)
    {
        var args = Environment.GetCommandLineArgs();
        var index = Array.IndexOf(args, key);
        if (index < 0 || index + 1 >= args.Length) throw new BuildFailedException("Missing " + key);
        return args[index + 1];
    }
}
