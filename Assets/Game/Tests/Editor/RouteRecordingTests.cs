using System;
using System.Linq;
using NUnit.Framework;

public sealed class RouteRecordingTests
{
    const string Valid = "level golden-river\nfrom upper route\nto finale\nexpect checkpoint 1 at 40\nexpect finish at 90\n"
        + "0 move 1\n12 jump\n15 release\n15 move -0.25\n";

    [Test]
    public void ReadingAndWritingKeepsEveryLine()
    {
        var recording = RouteRecording.Parse("# A comment\r\n\r\n" + Valid.Replace("\n", "\r\n"));
        Assert.That(recording.From, Is.EqualTo("upper route"));
        Assert.That(recording.Expected.Select(expected => expected.Name + "/" + expected.Step), Is.EqualTo(new[] { "checkpoint 1/40", "finish/90" }));
        Assert.That(recording.Inputs.Last().Axis, Is.EqualTo(-.25f));
        Assert.That(recording.ToString(), Is.EqualTo(Valid));
    }

    [TestCase("jump", TestName = "InputWithoutAStep")]
    [TestCase("20 fly", TestName = "UnknownInput")]
    [TestCase("20 move", TestName = "MoveWithoutAnAxis")]
    [TestCase("20 move 1.5", TestName = "MoveBeyondFullTilt")]
    [TestCase("20 jump 1", TestName = "JumpWithAValue")]
    [TestCase("14 jump", TestName = "InputBeforeTheLineAbove")]
    [TestCase("expect finish", TestName = "ExpectationWithoutAStep")]
    [TestCase("expect finish at 89", TestName = "ExpectationBeforeTheLineAbove")]
    public void AnInvalidLineIsNamed(string line)
    {
        var error = Assert.Throws<FormatException>(() => RouteRecording.Parse(Valid + line));
        Assert.That(error.Message, Is.EqualTo("Line 10 is not valid: " + line));
    }

    [TestCase("level golden-river\nfrom cave\nexpect exit at 5\n", TestName = "MissingEnd")]
    [TestCase("level golden-river\nfrom cave\nto cave\n", TestName = "NothingExpected")]
    public void AnIncompleteRecordingIsRejected(string text) => Assert.Throws<FormatException>(() => RouteRecording.Parse(text));
}
