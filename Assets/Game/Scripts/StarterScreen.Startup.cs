using System;
using System.Collections;
using System.IO;
using UnityEngine;

public sealed partial class StarterScreen
{
    string startupDirectory;
    bool backgroundBeforeStartup;

    void Awake()
    {
#if !UNITY_EDITOR && !LEGEND_OF_CAT_PREVIEW
        startupDirectory = Environment.GetEnvironmentVariable("LEGENDOFCAT_STARTUP_DIRECTORY");
        if (string.IsNullOrEmpty(startupDirectory)) return;
        backgroundBeforeStartup = Application.runInBackground;
        Application.runInBackground = true;
        PublishStartupSignal(startupDirectory, "runtime");
#endif
    }

    void SignalLauncherAfterMenuRepaint()
    {
#if !UNITY_EDITOR && !LEGEND_OF_CAT_PREVIEW
        if (string.IsNullOrEmpty(startupDirectory) || page != "menu" || Event.current.type != EventType.Repaint) return;
        var directory = startupDirectory;
        startupDirectory = null;
        StartCoroutine(SignalMenuFrame(directory));
#endif
    }

    IEnumerator SignalMenuFrame(string directory)
    {
        yield return new WaitForEndOfFrame();
        PublishStartupSignal(directory, "menu");
        Application.runInBackground = backgroundBeforeStartup;
    }

    static void PublishStartupSignal(string directory, string stage)
    {
        try
        {
            var temporary = Path.Combine(directory, stage + ".tmp");
            File.WriteAllText(temporary, "ready");
            File.Move(temporary, Path.Combine(directory, stage + ".ready"));
        }
        catch (Exception error)
        {
            Debug.LogWarning("Could not signal menu readiness to launcher: " + error.Message);
        }
    }
}
