using System;
using System.Collections.Generic;
using KindergartenAccess;

internal static class Program
{
    private static int failures;

    private static void Check(bool condition, string message)
    {
        if (!condition)
        {
            failures++;
            Console.WriteLine("FAIL: " + message);
        }
    }

    private static string Texts(List<ScreenLine> lines)
    {
        var parts = new List<string>();
        foreach (var line in lines) parts.Add(line.Text);
        return string.Join("|", parts);
    }

    private static int Main()
    {
        // A line is not said until it has stopped changing: this is the typewriter.
        var queue = new ScreenTextQueue(0.35);
        queue.Observe("a", "Hel", 0.0);
        Check(queue.Take(0.1, 5).Count == 0, "nothing is said while the text is still being typed");
        queue.Observe("a", "Hello", 0.2);
        Check(queue.Take(0.3, 5).Count == 0, "still typing, still quiet");
        var ready = queue.Take(0.6, 5);
        Check(ready.Count == 1 && ready[0].Text == "Hello", "the finished line is said, got: " + Texts(ready));

        // Said once, then quiet until it changes.
        Check(queue.Take(1.0, 5).Count == 0, "a line already said is not said again");
        queue.Observe("a", "Hello there", 1.2);
        Check(queue.Take(1.7, 5).Count == 1, "a changed line is said");

        // The same words on two parts of the screen are said once.
        var duplicate = new ScreenTextQueue(0.1);
        duplicate.Observe("a", "Yes", 0.0);
        duplicate.Observe("b", "Yes", 0.0);
        var once = duplicate.Take(1.0, 5);
        Check(once.Count == 1, "the same words twice in a row are said once, got " + once.Count);

        // Order follows when the text appeared, and the limit is respected.
        var ordered = new ScreenTextQueue(0.1);
        ordered.Observe("b", "second", 0.0);
        ordered.Observe("a", "first", 0.2);
        var both = ordered.Take(1.0, 5);
        Check(Texts(both) == "second|first", "lines come in the order they appeared, got: " + Texts(both));

        var limited = new ScreenTextQueue(0.1);
        for (int i = 0; i < 6; i++) limited.Observe("k" + i, "line " + i, i * 0.01);
        Check(limited.Take(1.0, 3).Count == 3, "no more than the limit per scan");
        Check(limited.Take(1.0, 3).Count == 3, "the rest wait for the next scan");

        // Empty text and a component going away.
        var going = new ScreenTextQueue(0.1);
        going.Observe("x", "Something", 0.0);
        going.Observe("x", "", 0.1);
        Check(going.Take(1.0, 5).Count == 0, "a cleared line is not said");
        Check(going.Count == 0, "a cleared line is forgotten");

        going.Observe("y", "Here", 0.0);
        going.Forget("y");
        Check(going.Take(1.0, 5).Count == 0, "a forgotten component is not said");
        going.Observe("y", "Here", 1.0);
        Check(going.Take(2.0, 5).Count == 1, "it speaks again when it comes back");

        // An ignored phrase is never said, and does not block the lines after it.
        var ignored = new ScreenTextQueue(0.1);
        ignored.IgnoredPhrases.Add("Press");
        ignored.Observe("hint", "Press E to continue", 0.0);
        ignored.Observe("line", "You found a key.", 0.01);
        var kept = ignored.Take(1.0, 5);
        Check(kept.Count == 1 && kept[0].Text == "You found a key.", "ignored text is skipped, got: " + Texts(kept));
        Check(ignored.Take(2.0, 5).Count == 0, "the ignored line is not retried forever");

        // Read the screen again: everything is offered again.
        var reread = new ScreenTextQueue(0.1);
        reread.Observe("a", "Line one", 0.0);
        reread.Take(1.0, 5);
        Check(reread.Take(2.0, 5).Count == 0, "nothing new to say");
        reread.ResetSpoken();
        Check(reread.Take(2.0, 5).Count == 1, "after a reset the screen can be read again");

        // A menu item is said with its position, and only when the selection moves.
        Check(MenuSpeech.Format("Continue", 2, 5) == "Continue, 2 of 5", "a menu item is said with its position");
        Check(MenuSpeech.Format("Continue", 0, 0) == "Continue", "an item with no position is said alone");
        Check(MenuSpeech.Format("Continue", 1, 1) == "Continue", "one item is not said as 1 of 1");
        Check(MenuSpeech.Format("", 2, 5) == "", "an item with no readable label says nothing");
        Check(MenuSpeech.Format("  Save  ", 1, 3) == "Save, 1 of 3", "surrounding space is dropped");

        var menu = new MenuSpeech.Tracker();
        Check(menu.Update("Continue", 2, 5) == "Continue, 2 of 5", "the first selection is said");
        Check(menu.Update("Continue", 2, 5) == "", "standing still says nothing");
        Check(menu.Update("Load", 3, 5) == "Load, 3 of 5", "moving to another item says it");
        Check(menu.Update("Load", 3, 5) == "", "and not twice");
        menu.Forget();
        Check(menu.Update("Load", 3, 5) == "Load, 3 of 5", "after a reset the same item can be said again");

        if (failures == 0)
        {
            Console.WriteLine("All checks passed");
            return 0;
        }
        Console.WriteLine(failures + " check(s) failed");
        return 1;
    }
}
