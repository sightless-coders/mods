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
        RowChecks();
        ScreenChangeChecks();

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

    private static void RowChecks()
    {
        // Overlapping rows: three things at slightly different heights, close enough to be one row.
        // Reading order must go across, not down, or a menu reads as nonsense.
        var overlapping = TargetOrder.Reading(new List<ClickTarget>
        {
            At("third", 20f, 9.9f),
            At("first", 0f, 10.2f),
            At("second", 10f, 10.05f),
        }, 0.5f);

        Check(Labels(overlapping) == "first|second|third",
            "things within the row tolerance read left to right, got: " + Labels(overlapping));

        // The same three with a tolerance too small for them are three rows, so height wins.
        var split = TargetOrder.Reading(new List<ClickTarget>
        {
            At("third", 20f, 9.9f),
            At("first", 0f, 10.2f),
            At("second", 10f, 10.05f),
        }, 0.01f);

        Check(Labels(split) == "first|second|third",
            "with a tiny tolerance the highest comes first, got: " + Labels(split));

        // A row of one: the only thing on the screen is a target, and it is still reachable.
        var alone = TargetOrder.Reading(new List<ClickTarget> { At("only", 5f, 5f) }, 0.5f);
        Check(alone.Count == 1 && alone[0].Label == "only", "a single target survives reading order");
        Check(TargetOrder.Next(alone, 0, Direction.Left) == 0, "a single target has nowhere to go left");
        Check(TargetOrder.Next(alone, 0, Direction.Down) == 0, "a single target has nowhere to go down");
        Check(TargetOrder.Describe(alone[0], 0, 1) == "only, 1 of 1", "a single target says 1 of 1");

        // A row of one inside a bigger screen: a lone item on its own line is not merged into the
        // row above it when the tolerance says it is a line of its own.
        var loneRow = TargetOrder.Reading(new List<ClickTarget>
        {
            At("top left", 0f, 10f),
            At("top right", 10f, 10f),
            At("lonely", 5f, 4f),
        }, 0.5f);
        Check(Labels(loneRow) == "top left|top right|lonely",
            "a lone item on its own line comes after the row above, got: " + Labels(loneRow));

        // Two things in exactly the same place must not make navigation flip back and forth.
        var stacked = new List<ClickTarget> { At("one", 5f, 5f), At("two", 5f, 5f) };
        Check(TargetOrder.Next(stacked, 0, Direction.Right) == 0, "nothing to the right of a stack stays put");
        Check(TargetOrder.Next(stacked, 1, Direction.Up) == 1, "nothing above a stack stays put");
    }

    private static void ScreenChangeChecks()
    {
        // The screen only grows: the same thing is still there, one further down the list, and the
        // cursor must follow it rather than stay at the number it was on.
        var before = TargetOrder.Reading(new List<ClickTarget>
        {
            At("back", 0f, 10f),
            At("play", 0f, 5f),
        }, 0.5f);

        var after = TargetOrder.Reading(new List<ClickTarget>
        {
            At("new top", 0f, 20f),
            At("back", 0f, 10f),
            At("play", 0f, 5f),
            At("new bottom", 0f, 0f),
        }, 0.5f);

        Check(TargetOrder.RestoreIndex(after, "play", 1) == 2,
            "the cursor follows the same thing when the list grows, got: " + TargetOrder.RestoreIndex(after, "play", 1));

        // The screen scrolls: same things, different positions, so the reading order changes. Focus
        // still belongs to the thing it was on.
        var scrolled = TargetOrder.Reading(new List<ClickTarget>
        {
            At("back", 0f, 2f),
            At("play", 0f, -3f),
            At("new top", 0f, 12f),
        }, 0.5f);

        Check(TargetOrder.RestoreIndex(scrolled, "play", 1) == 2, "focus follows the thing when the screen scrolls, got: " + TargetOrder.RestoreIndex(scrolled, "play", 1));
        Check(Labels(scrolled) == "new top|back|play", "the scrolled screen reads in its new order, got: " + Labels(scrolled));

        // The thing the cursor was on has gone: fall back to the same place, inside the list.
        var shorter = TargetOrder.Reading(new List<ClickTarget>
        {
            At("back", 0f, 10f),
            At("quit", 0f, 0f),
        }, 0.5f);

        Check(TargetOrder.RestoreIndex(shorter, "play", 1) == 1, "a gone target leaves the cursor at its old place");
        Check(TargetOrder.RestoreIndex(shorter, "play", 9) == 1, "an out of range old place is pulled into the list");
        Check(TargetOrder.RestoreIndex(shorter, "play", -1) == 0, "with nothing remembered the cursor starts at the top");
        Check(TargetOrder.RestoreIndex(new List<ClickTarget>(), "play", 1) == -1, "an empty screen has no cursor");

        // Looking a key up directly.
        Check(TargetOrder.IndexOfKey(after, "play") == 2, "a key is found where it is");
        Check(TargetOrder.IndexOfKey(after, "missing") == -1, "a missing key is -1");
        Check(TargetOrder.IndexOfKey(after, null) == -1, "a null key is -1");
        Check(TargetOrder.IndexOfKey(null, "play") == -1, "a null list has no keys");
    }
}
