using System;
using System.Linq;
using NUnit.Framework;
using UnityEngine;

public class MenuPresentationTests
{
    static Type RuntimeType(string name) => AppDomain.CurrentDomain.GetAssemblies()
        .Select(assembly => assembly.GetType(name)).First(type => type != null);
    [TestCase(1280, 720, 0, 0, 1280, 720)]
    [TestCase(640, 480, 30, 20, 580, 440)]
    [TestCase(390, 844, 0, 34, 390, 763)]
    [TestCase(2560, 1080, 100, 0, 2360, 1080)]
    public void ContentStaysInsideSafeArea(int width, int height, int x, int y, int safeWidth, int safeHeight)
    {
        var region = (Rect)RuntimeType("MenuLayout").GetMethod("ContentRegion").Invoke(null, new object[] { width, height, new Rect(x, y, safeWidth, safeHeight) });
        Assert.That(region.xMin, Is.EqualTo(x));
        Assert.That(region.yMin, Is.EqualTo(height - y - safeHeight));
        Assert.That(region.width, Is.EqualTo(safeWidth));
        Assert.That(region.height, Is.EqualTo(safeHeight));
        float scale = (float)RuntimeType("MenuLayout").GetMethod("Scale").Invoke(null, new object[] { region });
        Assert.That(scale, Is.InRange(0.85f, 1.2f));
        // At inspected sizes the scrollable panel retains readable text and usable controls.
        Assert.That(region.width / scale, Is.GreaterThanOrEqualTo(390));
    }

    [TestCase(1280, 720)]
    [TestCase(960, 540)]
    [TestCase(2560, 1080)]
    [TestCase(800, 1200)]
    public void GameplayViewportMaintainsSixteenByNine(int width, int height)
    {
        var rect = (Rect)RuntimeType("MenuLayout").GetMethod("Letterbox16By9")
            .Invoke(null, new object[] { width, height });
        Assert.That(rect.xMin, Is.GreaterThanOrEqualTo(0));
        Assert.That(rect.yMin, Is.GreaterThanOrEqualTo(0));
        Assert.That(rect.xMax, Is.LessThanOrEqualTo(1));
        Assert.That(rect.yMax, Is.LessThanOrEqualTo(1));
        Assert.That(width * rect.width / (height * rect.height), Is.EqualTo(16f / 9f).Within(0.001f));
    }

    [Test]
    public void UnsupportedServiceHasNoMessagesOrDesktopSideEffects()
    {
        var service = Activator.CreateInstance(RuntimeType("UnavailableMenuPlatformService"));
        using ((IDisposable)service)
        {
            var type = service.GetType();
            Assert.That(type.GetProperty("SupportsUpdates").GetValue(service), Is.False);
            foreach (var command in new[] { "check", "download", "apply" })
                type.GetMethod("Send").Invoke(service, new object[] { command });
            var args = new object[] { null };
            Assert.That(type.GetMethod("TryReceive").Invoke(service, args), Is.False);
            Assert.That(args[0], Is.Null);
            type.GetMethod("CompleteApply").Invoke(service, null);
        }
    }

    [Test]
    public void EditorDoesNotStartDesktopUpdater()
    {
        var service = RuntimeType("DesktopMenuPlatformService").GetMethod("Create").Invoke(null, new object[] { false });
        using ((IDisposable)service)
            Assert.That(service.GetType().GetProperty("SupportsUpdates").GetValue(service), Is.False);
    }

    static readonly string[] UpdatesPage = { "Back to settings", "Check for updates", "View on GitHub" };
    static string Next(string focused, KeyCode key, bool shift = false, string[] controls = null)
        => (string)RuntimeType("MenuFocus").GetMethod("Next").Invoke(null, new object[] { controls ?? UpdatesPage, focused, key, shift });

    [Test]
    public void TabAndArrowsCycleThroughControlsInBothDirections()
    {
        Assert.That(Next("Back to settings", KeyCode.Tab), Is.EqualTo("Check for updates"));
        Assert.That(Next("Check for updates", KeyCode.DownArrow), Is.EqualTo("View on GitHub"));
        Assert.That(Next("View on GitHub", KeyCode.Tab), Is.EqualTo("Back to settings"), "Forward wraps to the first control.");
        Assert.That(Next("Back to settings", KeyCode.UpArrow), Is.EqualTo("View on GitHub"), "Backward wraps to the last control.");
        Assert.That(Next("View on GitHub", KeyCode.Tab, shift: true), Is.EqualTo("Check for updates"));
    }

    [Test]
    public void WithoutFocusForwardStartsAtTheFirstAndBackwardAtTheLastControl()
    {
        Assert.That(Next("", KeyCode.Tab), Is.EqualTo("Back to settings"));
        Assert.That(Next("", KeyCode.DownArrow), Is.EqualTo("Back to settings"));
        Assert.That(Next("", KeyCode.UpArrow), Is.EqualTo("View on GitHub"));
        Assert.That(Next("a control from the previous page", KeyCode.Tab, shift: true), Is.EqualTo("View on GitHub"));
    }

    [Test]
    public void OtherKeysAndEmptyPagesDoNotMoveFocus()
    {
        foreach (var key in new[] { KeyCode.Return, KeyCode.Space, KeyCode.LeftArrow, KeyCode.Escape, KeyCode.A })
            Assert.That(Next("Check for updates", key), Is.Null, key.ToString());
        Assert.That(Next("", KeyCode.Tab, controls: new string[0]), Is.Null);
        Assert.That(Next("Only", KeyCode.Tab, controls: new[] { "Only" }), Is.EqualTo("Only"));
    }

    [TestCase(KeyCode.Return, false, true)]
    [TestCase(KeyCode.KeypadEnter, false, true)]
    [TestCase(KeyCode.Return, true, false)]
    [TestCase(KeyCode.KeypadEnter, true, false)]
    [TestCase(KeyCode.Space, false, false)]
    [TestCase(KeyCode.Tab, false, false)]
    public void EnterActivatesButAltEnterIsKeptForFullscreen(KeyCode key, bool alt, bool expected)
        => Assert.That(RuntimeType("MenuFocus").GetMethod("Activates").Invoke(null, new object[] { key, alt }), Is.EqualTo(expected));

    static float Reveal(float scroll, float top, bool pinned)
        => (float)RuntimeType("MenuFocus").GetMethod("Reveal").Invoke(null, new object[] { scroll, top, pinned });

    [Test]
    public void FocusingAControlScrollsItIntoViewButPinnedControlsKeepTheContentInPlace()
    {
        Assert.That(Reveal(0, 900, pinned: false), Is.EqualTo(820), "Scrolls down, keeping a margin above the control.");
        Assert.That(Reveal(820, 300, pinned: false), Is.EqualTo(220), "Scrolls back up to an earlier control.");
        Assert.That(Reveal(500, 40, pinned: false), Is.EqualTo(0), "Never scrolls above the top.");
        // Back to settings and the pause buttons sit outside the scroll view: wrapping to them
        // from the bottom of a long release history must not jump the history to the top.
        Assert.That(Reveal(2400, 0, pinned: true), Is.EqualTo(2400));
    }
}
