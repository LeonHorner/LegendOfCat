using System;
using System.Linq;
using UnityEngine;

// Keepsake collection page and the short in-run notice when a keepsake is found.
public sealed partial class StarterScreen
{
    const float KeepsakeNoticeSeconds = 3;
    string keepsakeNotice = "";
    float keepsakeNoticeUntil;
    GUIStyle keepsakeNoticeStyle;

    // A find is pending: the notice must not present it as permanently collected.
    void ShowKeepsakeFound(KeepsakeDefinition keepsake)
    {
        keepsakeNotice = "Keepsake found: " + keepsake.Name + "\nFinish the level to keep it.";
        keepsakeNoticeUntil = Time.unscaledTime + KeepsakeNoticeSeconds;
    }

    static string KeepsakeName(string levelId, string keepsakeId) =>
        KeepsakeCatalog.ForLevel(levelId).FirstOrDefault(k => k.Id == keepsakeId)?.Name ?? keepsakeId;

    int CollectedKeepsakes() => campaign == null ? 0 :
        KeepsakeCatalog.Levels.Sum(level => level.Keepsakes.Count(k => campaign.Keepsakes(level.Id).Contains(k.Id)));

    void DrawKeepsakeNotice()
    {
        if (Event.current.type != EventType.Repaint || Time.unscaledTime >= keepsakeNoticeUntil || keepsakeNotice.Length == 0) return;
        if (keepsakeNoticeStyle == null) {
            keepsakeNoticeStyle = new GUIStyle(GUI.skin.label) {
                fontSize = 18, fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(16, 16, 8, 8)
            };
            keepsakeNoticeStyle.normal.textColor = Ink;
        }
        var viewport = MenuLayout.Letterbox16By9(Screen.width, Screen.height);
        var content = new GUIContent(keepsakeNotice);
        var size = keepsakeNoticeStyle.CalcSize(content);
        float centerX = (viewport.x + viewport.width / 2) * Screen.width;
        float bottom = (1 - viewport.y) * Screen.height;
        var rect = new Rect(centerX - size.x / 2, bottom - size.y - 40, size.x, size.y);
        float fade = Mathf.Clamp01((keepsakeNoticeUntil - Time.unscaledTime) / .4f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0,
            new Color(.045f, .105f, .11f, .88f * fade), 0, 6);
        var previous = GUI.color;
        GUI.color = new Color(1, 1, 1, fade);
        GUI.Label(rect, content, keepsakeNoticeStyle);
        GUI.color = previous;
    }

    // Collected keepsakes with their names; missing ones as a gray silhouette with a hint.
    void DrawKeepsakeCollection()
    {
        Label("Keepsakes", headingStyle);
        Label("Optional finds along the way. A keepsake is kept once you finish the level where you found it.");
        foreach (var level in KeepsakeCatalog.Levels) {
            var saved = campaign != null ? campaign.Keepsakes(level.Id) : new string[0];
            GUILayout.Space(12);
            Label(level.Title + "  " + level.Keepsakes.Count(k => saved.Contains(k.Id)) + "/" + level.Keepsakes.Count, textStyle);
            foreach (var keepsake in level.Keepsakes) {
                bool collected = saved.Contains(keepsake.Id);
                GUILayout.BeginHorizontal();
                var icon = GUILayoutUtility.GetRect(44, 44, GUILayout.Width(44), GUILayout.Height(44));
                if (Event.current.type == EventType.Repaint)
                    GUI.DrawTexture(icon, KeepsakePickup.TextureFor(keepsake.Id), ScaleMode.ScaleToFit, true, 0,
                        collected ? Color.white : new Color(.3f, .3f, .3f, .9f), 0, 0);
                GUILayout.Space(10);
                GUILayout.BeginVertical();
                Label(collected ? keepsake.Name : "Not found yet", textStyle);
                Label(keepsake.Hint, smallStyle);
                GUILayout.EndVertical();
                GUILayout.EndHorizontal();
            }
        }
        if (campaign != null && !campaign.Available) Label("Saved keepsakes could not be read. " + campaign.Warning, smallStyle);
        GUILayout.Space(12);
        if (Button("Back to menu")) page = "menu";
    }
}
