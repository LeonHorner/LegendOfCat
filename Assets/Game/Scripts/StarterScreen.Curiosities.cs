using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using UnityEngine;

// Curiosity collection page and the short in-run notice when a curiosity is found.
public sealed partial class StarterScreen
{
    const float CuriosityNoticeSeconds = 3;
    string curiosityNotice = "";
    float curiosityNoticeUntil;
    GUIStyle curiosityNoticeStyle;
    // Curiosities that were new when the page was opened keep their marker while it stays open.
    readonly HashSet<string> curiositiesNewOnOpen = new HashSet<string>(StringComparer.Ordinal);

    // A find is pending: the notice must not present it as permanently collected.
    void ShowCuriosityFound(CuriosityDefinition curiosity)
    {
        curiosityNotice = "Curiosity found: " + curiosity.Name + "\nFinish the level to keep it.";
        curiosityNoticeUntil = Time.unscaledTime + CuriosityNoticeSeconds;
    }

    static string CuriosityName(string levelId, string curiosityId) =>
        CuriosityCatalog.ForLevel(levelId).FirstOrDefault(k => k.Id == curiosityId)?.Name ?? curiosityId;

    int CollectedCuriosities() => campaign == null ? 0 :
        CuriosityCatalog.Levels.Sum(level => level.Curiosities.Count(k => campaign.Curiosities(level.Id).Contains(k.Id)));

    void DrawCuriosityNotice()
    {
        if (Event.current.type != EventType.Repaint || Time.unscaledTime >= curiosityNoticeUntil || curiosityNotice.Length == 0) return;
        if (curiosityNoticeStyle == null)
        {
            curiosityNoticeStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = 18,
                fontStyle = FontStyle.Bold,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(16, 16, 8, 8)
            };
            curiosityNoticeStyle.normal.textColor = Ink;
        }
        var viewport = MenuLayout.Letterbox16By9(Screen.width, Screen.height);
        var content = new GUIContent(curiosityNotice);
        var size = curiosityNoticeStyle.CalcSize(content);
        float centerX = (viewport.x + viewport.width / 2) * Screen.width;
        float bottom = (1 - viewport.y) * Screen.height;
        var rect = new Rect(centerX - size.x / 2, bottom - size.y - 40, size.x, size.y);
        float fade = Mathf.Clamp01((curiosityNoticeUntil - Time.unscaledTime) / .4f);
        GUI.DrawTexture(rect, Texture2D.whiteTexture, ScaleMode.StretchToFill, true, 0,
            new Color(.045f, .105f, .11f, .88f * fade), 0, 6);
        var previous = GUI.color;
        GUI.color = new Color(1, 1, 1, fade);
        GUI.Label(rect, content, curiosityNoticeStyle);
        GUI.color = previous;
    }

    string CuriositiesButtonLabel() =>
        "Curiosities  " + CollectedCuriosities() + "/" + CuriosityCatalog.Count + (campaign != null && campaign.HasNewCuriosities ? " - New" : "");

    // Opening the page counts as seeing every new curiosity; the markers show until the page closes.
    void OpenCuriosities()
    {
        curiositiesNewOnOpen.Clear();
        if (campaign != null)
        {
            foreach (var level in CuriosityCatalog.Levels)
                foreach (var curiosity in level.Curiosities)
                    if (campaign.IsCuriosityNew(level.Id, curiosity.Id)) curiositiesNewOnOpen.Add(level.Id + "/" + curiosity.Id);
            campaign.MarkCuriositiesSeen();
        }
        page = "curiosities";
    }

    // Found dates use the player's local calendar day, written in English: 15 Dec 2026.
    static string FoundOn(DateTime utc) =>
        "Found " + utc.ToLocalTime().ToString("d MMM yyyy", CultureInfo.InvariantCulture);

    // Collected curiosities with their names; missing ones as a gray silhouette with a hint.
    void DrawCuriosityCollection()
    {
        Label("Curiosities", headingStyle);
        Label("Curious finds along the way. A curiosity is kept once you finish the level where you found it.");
        foreach (var level in CuriosityCatalog.Levels)
        {
            var saved = campaign != null ? campaign.Curiosities(level.Id) : new string[0];
            GUILayout.Space(12);
            Label(level.Title + "  " + level.Curiosities.Count(k => saved.Contains(k.Id)) + "/" + level.Curiosities.Count, textStyle);
            foreach (var curiosity in level.Curiosities)
            {
                bool collected = saved.Contains(curiosity.Id);
                GUILayout.BeginHorizontal();
                var icon = GUILayoutUtility.GetRect(44, 44, GUILayout.Width(44), GUILayout.Height(44));
                if (Event.current.type == EventType.Repaint)
                    GUI.DrawTexture(icon, CuriosityPickup.TextureFor(curiosity.Id), ScaleMode.ScaleToFit, true, 0,
                        collected ? Color.white : new Color(.3f, .3f, .3f, .9f), 0, 0);
                GUILayout.Space(10);
                GUILayout.BeginVertical();
                bool isNew = collected && curiositiesNewOnOpen.Contains(level.Id + "/" + curiosity.Id);
                Label(collected ? curiosity.Name + (isNew ? "  - New" : "") : "Not found yet", textStyle);
                Label(curiosity.Hint, smallStyle);
                var foundAt = collected ? campaign.CuriosityFoundAt(level.Id, curiosity.Id) : null;
                if (foundAt.HasValue) Label(FoundOn(foundAt.Value), smallStyle);
                GUILayout.EndVertical();
                GUILayout.EndHorizontal();
            }
        }
        if (campaign != null && !campaign.Available) Label("Saved curiosities could not be read. " + campaign.Warning, smallStyle);
        GUILayout.Space(12);
        if (Button("Back to menu")) page = "menu";
    }
}
