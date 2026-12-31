using System;
using System.Reflection;
using UnityEngine;

namespace KindergartenAccess
{
    /// <summary>
    /// Says the item the game has selected in a menu, with its position in the list.
    ///
    /// Kindergarten draws its menus as ordinary Unity UI objects, and the highlight moving from one
    /// item to the next does not change any text on screen. The screen scanner therefore has nothing
    /// new to say while a player walks a menu, which is exactly what the first tester reported: F7
    /// reads the screen, but moving says nothing. Coromon had the same fault from the other side:
    /// its lists are built through one function that can be wrapped, so there the fix was a hook.
    /// Here there is no such function to wrap, so the selection is read from Unity's own EventSystem
    /// instead, which is the thing the game moves when a menu is walked.
    ///
    /// Everything is looked up by name through reflection, as the scanner does, so the plugin does
    /// not depend on which assembly a game ships EventSystem in. A game with no EventSystem says so
    /// in the log once and the watcher then stays silent rather than guessing at a selection.
    /// </summary>
    public sealed class SelectionWatcher
    {
        private readonly Action<string> log;
        private readonly MenuSpeech.Tracker tracker = new MenuSpeech.Tracker();

        private bool looked;
        private PropertyInfo currentProperty;
        private PropertyInfo selectedProperty;

        private bool saidNothingSelected;
        private float firstPollAt = -1f;

        public SelectionWatcher(Action<string> log)
        {
            this.log = log;
        }

        /// <summary>The item to say now, or "" when the selection has not moved.</summary>
        public string Poll(float now)
        {
            if (firstPollAt < 0f)
            {
                firstPollAt = now;
            }
            if (!Look())
            {
                return "";
            }

            var selected = Current();
            if (selected == null)
            {
                if (!saidNothingSelected && now - firstPollAt > 3f)
                {
                    saidNothingSelected = true;
                    log("selection watcher: the game has an EventSystem but nothing selected, so menus will not announce as they move until it selects something");
                }
                return "";
            }

            var label = ScreenScanner.TextOf(selected);
            if (label.Length == 0)
            {
                return "";
            }

            int count;
            int index = ScreenScanner.PositionOf(selected.transform, out count);
            return tracker.Update(label, index, count);
        }

        private bool Look()
        {
            if (looked)
            {
                return currentProperty != null && selectedProperty != null;
            }
            looked = true;

            var type = ScreenScanner.FindType("UnityEngine.EventSystems.EventSystem");
            if (type == null)
            {
                log("selection watcher: this game has no EventSystem, so a menu cannot be followed as it is walked; the reader will only say what is drawn on the screen");
                return false;
            }

            currentProperty = type.GetProperty("current", BindingFlags.Public | BindingFlags.Static);
            selectedProperty = type.GetProperty("currentSelectedGameObject", BindingFlags.Public | BindingFlags.Instance);
            if (currentProperty == null || selectedProperty == null)
            {
                log("selection watcher: EventSystem is present but its selection cannot be read on this Unity version");
                currentProperty = null;
                selectedProperty = null;
                return false;
            }

            log("selection watcher: reading the selected item from EventSystem");
            return true;
        }

        private GameObject Current()
        {
            try
            {
                var system = currentProperty.GetValue(null, null);
                if (system == null)
                {
                    return null;
                }
                return selectedProperty.GetValue(system, null) as GameObject;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
