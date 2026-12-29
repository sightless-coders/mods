using System;
using System.Collections.Generic;
using Kindergarten1Access;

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

    private static ClickTarget At(string label, float x, float y)
    {
        return new ClickTarget { Key = label, Label = label, X = x, Y = y };
    }

    private static string Labels(List<ClickTarget> targets)
    {
        var parts = new List<string>();
        foreach (var target in targets) parts.Add(target.Label);
        return string.Join("|", parts);
    }

    private static int Main()
    {
        QueueChecks();
        OrderChecks();
        NavigationChecks();

        if (failures == 0)
        {
            Console.WriteLine("All checks passed");
            return 0;
        }
        Console.WriteLine(failures + " check(s) failed");
        return 1;
    }

    private static void QueueChecks()
    {
        // A line is not said until it has stopped changing: this is the typewriter.
        var queue = new ScreenTextQueue(0.35);
        queue.Observe("a", "Hel", 0.0);
        Check(queue.Take(0.1, 5).Count == 0, "nothing is said while the text is still being typed");
        queue.Observe("a", "Hello", 0.2);
        Check(queue.Take(0.3, 5).Count == 0, "still typing, still quiet");
        var ready = queue.Take(0.6, 5);
        Check(ready.Count == 1 && ready[0].Text == "Hello", "the finished line is said, got: " + Texts(ready));

        Check(queue.Take(1.0, 5).Count == 0, "a line already said is not said again");
        queue.Observe("a", "Hello there", 1.2);
        Check(queue.Take(1.7, 5).Count == 1, "a changed line is said");

        var duplicate = new ScreenTextQueue(0.1);
        duplicate.Observe("a", "Yes", 0.0);
        duplicate.Observe("b", "Yes", 0.0);
        Check(duplicate.Take(1.0, 5).Count == 1, "the same words twice in a row are said once");

        var ignored = new ScreenTextQueue(0.1);
        ignored.IgnoredPhrases.Add("Press");
        ignored.Observe("hint", "Press E to continue", 0.0);
        ignored.Observe("line", "You found a key.", 0.01);
        var kept = ignored.Take(1.0, 5);
        Check(kept.Count == 1 && kept[0].Text == "You found a key.", "ignored text is skipped, got: " + Texts(kept));

        var reread = new ScreenTextQueue(0.1);
        reread.Observe("a", "Line one", 0.0);
        reread.Take(1.0, 5);
        Check(reread.Take(2.0, 5).Count == 0, "nothing new to say");
        reread.ResetSpoken();
        Check(reread.Take(2.0, 5).Count == 1, "after a reset the screen can be read again");
    }

    private static void OrderChecks()
    {
        // Three rows: two on top, one in the middle, one at the bottom. Reading order is
        // top to bottom, and left to right inside a row.
        var targets = new List<ClickTarget>
        {
            At("bottom", 0f, 0f),
            At("top right", 10f, 10.2f),
            At("middle", 5f, 5f),
            At("top left", 0f, 10f),
        };

        var ordered = TargetOrder.Reading(targets, 1f);
        Check(Labels(ordered) == "top left|top right|middle|bottom",
            "reading order is down the rows then across, got: " + Labels(ordered));

        // A row tolerance wider than the gap puts those two on one row, and a tolerance narrower
        // than the gap splits them.
        var tight = TargetOrder.Reading(targets, 0.1f);
        Check(Labels(tight) == "top right|top left|middle|bottom",
            "with no row tolerance the higher one comes first even though it is on the right, got: " + Labels(tight));

        // Nothing in, nothing out, and no crash.
        Check(TargetOrder.Reading(new List<ClickTarget>(), 1f).Count == 0, "an empty screen stays empty");
        Check(TargetOrder.Reading(null, 1f).Count == 0, "a null list does not throw");
    }

    private static void NavigationChecks()
    {
        // A 2 by 2 menu.
        var menu = TargetOrder.Reading(new List<ClickTarget>
        {
            At("a", 0f, 10f),
            At("b", 10f, 10f),
            At("c", 0f, 0f),
            At("d", 10f, 0f),
        }, 1f);

        Check(Labels(menu) == "a|b|c|d", "the menu reads a, b, c, d, got: " + Labels(menu));

        Check(TargetOrder.Next(menu, 0, Direction.Right) == 1, "right from a is b");
        Check(TargetOrder.Next(menu, 1, Direction.Left) == 0, "left from b is a");
        Check(TargetOrder.Next(menu, 0, Direction.Down) == 2, "down from a is c");
        Check(TargetOrder.Next(menu, 2, Direction.Up) == 0, "up from c is a");
        Check(TargetOrder.Next(menu, 1, Direction.Down) == 3, "down from b is d");

        // The edge of the screen holds, rather than wrapping to the far side.
        Check(TargetOrder.Next(menu, 0, Direction.Left) == 0, "left from the leftmost stays put");
        Check(TargetOrder.Next(menu, 2, Direction.Down) == 2, "down from the bottom row stays put");

        // Nothing selected yet: the first press starts at the top of the reading order.
        Check(TargetOrder.Next(menu, -1, Direction.Right) == 0, "the first move starts at the first target");

        // A row of three across the middle, with one item far below: down from the middle item
        // must land on the near one, not the one across the screen.
        var wide = TargetOrder.Reading(new List<ClickTarget>
        {
            At("left", 0f, 10f),
            At("middle", 50f, 10f),
            At("right", 100f, 10f),
            At("below middle", 52f, 0f),
        }, 1f);

        int fromMiddle = 1;
        Check(TargetOrder.Next(wide, fromMiddle, Direction.Down) == 3, "down goes to the nearest, not the first");

        // What the reader says.
        Check(TargetOrder.Describe(menu[0], 0, 4) == "a, 1 of 4", "the announcement counts position");
        Check(TargetOrder.Describe(new ClickTarget { Label = "" }, 2, 4) == "unlabelled, 3 of 4",
            "an unlabelled thing still says where it is");
        Check(TargetOrder.Describe(null, 0, 0) == "", "nothing to describe is silent");
    }
}
