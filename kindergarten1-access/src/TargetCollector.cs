using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace Kindergarten1Access
{
    /// <summary>What one look at the game found, and what it could not find.</summary>
    public class ProbeResult
    {
        public List<ClickTarget> Targets = new List<ClickTarget>();

        /// <summary>Components that implement a click interface (uGUI).</summary>
        public int UiComponents;

        /// <summary>Colliders whose object handles OnMouseDown (the older Unity input path).</summary>
        public int WorldComponents;

        /// <summary>Colliders that only react to the pointer being over them, so not clickable.</summary>
        public int HoverOnly;

        /// <summary>Colliders that carry no click handler, used only when nothing else was found.</summary>
        public int ColliderOnly;

        public float RowTolerance;

        public string Summary()
        {
            return "Keyboard mode probe: " + UiComponents + " interface clickables, "
                + WorldComponents + " clickable objects, " + HoverOnly + " hover only, "
                + ColliderOnly + " plain colliders, "
                + Targets.Count + " reachable.";
        }
    }

    /// <summary>
    /// Finds everything the player could click, by both routes a Unity game can use, without
    /// assuming either. Nothing here is specific to Kindergarten 1: the game's own code is never
    /// read, only the components it has already put in the scene.
    /// </summary>
    public static class TargetCollector
    {
        public const string PointerClick = "UnityEngine.EventSystems.IPointerClickHandler";
        public const string SubmitHandler = "UnityEngine.EventSystems.ISubmitHandler";

        private static readonly string[] TextTypeNames = { "UnityEngine.UI.Text", "TMPro.TMP_Text" };

        public static ProbeResult Collect()
        {
            var result = new ProbeResult();
            var seen = new HashSet<string>();
            var textTypes = TextTypes();
            var plainColliders = new List<ClickTarget>();

            foreach (var behaviour in AllBehaviours())
            {
                try
                {
                    if (behaviour == null)
                    {
                        continue;
                    }

                    var go = behaviour.gameObject;
                    if (go == null || !go.activeInHierarchy || !behaviour.enabled)
                    {
                        continue;
                    }

                    if (!Handles(behaviour.GetType(), PointerClick, SubmitHandler))
                    {
                        continue;
                    }

                    result.UiComponents++;
                    var position = behaviour.transform.position;
                    Add(result, seen, new ClickTarget
                    {
                        Key = "ui:" + behaviour.GetInstanceID(),
                        Label = LabelFor(go, textTypes),
                        X = position.x,
                        Y = position.y,
                        Kind = TargetKind.Ui,
                        Source = behaviour,
                    });
                }
                catch (Exception)
                {
                    // one unreadable component is not a reason to stop looking
                }
            }

            foreach (var collider in AllColliders())
            {
                try
                {
                    if (collider == null)
                    {
                        continue;
                    }

                    var go = collider.gameObject;
                    if (go == null || !go.activeInHierarchy)
                    {
                        continue;
                    }

                    var handler = FindMouseHandler(go, "OnMouseDown");
                    if (handler == null)
                    {
                        if (FindMouseHandler(go, "OnMouseEnter") != null)
                        {
                            result.HoverOnly++;
                        }

                        // No handler to call, but the object is still something a mouse can hit.
                        // Kept aside: it is only used when the game offers nothing better, so a
                        // menu full of working buttons does not fill up with scenery.
                        result.ColliderOnly++;
                        plainColliders.Add(new ClickTarget
                        {
                            Key = "collider:" + collider.GetInstanceID(),
                            Label = LabelFor(go, textTypes),
                            X = collider.bounds.center.x,
                            Y = collider.bounds.center.y,
                            Kind = TargetKind.World,
                            Source = collider,
                            SimulateMouse = true,
                        });
                        continue;
                    }

                    result.WorldComponents++;
                    var centre = collider.bounds.center;
                    Add(result, seen, new ClickTarget
                    {
                        Key = "world:" + handler.GetInstanceID(),
                        Label = LabelFor(go, textTypes),
                        X = centre.x,
                        Y = centre.y,
                        Kind = TargetKind.World,
                        Source = handler,
                    });
                }
                catch (Exception)
                {
                    // as above: skip it, keep going
                }
            }

            if (result.Targets.Count == 0 && plainColliders.Count > 0)
            {
                foreach (var candidate in plainColliders)
                {
                    Add(result, seen, candidate);
                }
            }

            result.RowTolerance = Tolerance(result.Targets);
            result.Targets = TargetOrder.Reading(result.Targets, result.RowTolerance);
            return result;
        }

        private static void Add(ProbeResult result, HashSet<string> seen, ClickTarget target)
        {
            if (string.IsNullOrEmpty(target.Label))
            {
                return;
            }

            if (!seen.Add(target.Key))
            {
                return;
            }

            // The same thing can be reachable by both routes. Same words in the same place is one
            // target, not two, or the player hears it twice and the count is wrong.
            var place = target.Label + "@" + Math.Round(target.X, 1) + "," + Math.Round(target.Y, 1);
            if (!seen.Add(place))
            {
                return;
            }

            result.Targets.Add(target);
        }

        private static float Tolerance(List<ClickTarget> targets)
        {
            if (targets.Count < 2)
            {
                return 0.1f;
            }

            float min = targets[0].Y;
            float max = targets[0].Y;
            foreach (var target in targets)
            {
                if (target.Y < min) min = target.Y;
                if (target.Y > max) max = target.Y;
            }

            // A row is a small fraction of the height things are spread over, so a menu laid out
            // with slightly uneven heights still reads down its list and not across it.
            float spread = max - min;
            return Math.Max(0.05f, spread * 0.03f);
        }

        private static MonoBehaviour[] AllBehaviours()
        {
            try
            {
                return UnityEngine.Object.FindObjectsOfType<MonoBehaviour>();
            }
            catch (Exception)
            {
                return new MonoBehaviour[0];
            }
        }

        private static Collider[] AllColliders()
        {
            try
            {
                return UnityEngine.Object.FindObjectsOfType<Collider>();
            }
            catch (Exception)
            {
                return new Collider[0];
            }
        }

        private static bool Handles(Type type, params string[] interfaceNames)
        {
            foreach (var contract in type.GetInterfaces())
            {
                foreach (var name in interfaceNames)
                {
                    if (contract.FullName == name)
                    {
                        return true;
                    }
                }
            }
            return false;
        }

        /// <summary>
        /// The component that handles a mouse message for this object, on the object itself or a
        /// parent (Unity sends the message to the whole hierarchy). Private methods count: Unity
        /// calls them by name whatever their access.
        /// </summary>
        private static Component FindMouseHandler(GameObject go, string methodName)
        {
            var current = go.transform;
            for (int level = 0; level < 4 && current != null; level++)
            {
                Component[] components;
                try
                {
                    components = current.GetComponents<Component>();
                }
                catch (Exception)
                {
                    return null;
                }

                foreach (var component in components)
                {
                    var behaviour = component as MonoBehaviour;
                    if (behaviour == null || !behaviour.enabled)
                    {
                        continue;
                    }

                    var method = behaviour.GetType().GetMethod(
                        methodName,
                        BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                        null,
                        Type.EmptyTypes,
                        null);

                    if (method != null)
                    {
                        return behaviour;
                    }
                }

                current = current.parent;
            }
            return null;
        }

        /// <summary>The words on this object or under it, or its name if it has none.</summary>
        private static string LabelFor(GameObject go, Type[] textTypes)
        {
            foreach (var type in textTypes)
            {
                Component[] texts;
                try
                {
                    texts = go.GetComponentsInChildren(type, false);
                }
                catch (Exception)
                {
                    continue;
                }

                var property = type.GetProperty("text");
                if (property == null)
                {
                    continue;
                }

                foreach (var text in texts)
                {
                    try
                    {
                        var words = ScreenScanner.Clean(property.GetValue(text, null) as string);
                        if (words.Length > 0)
                        {
                            return words;
                        }
                    }
                    catch (Exception)
                    {
                        // a text component that will not read is skipped
                    }
                }
            }

            var name = ScreenScanner.Clean(go.name);
            if (name.StartsWith("New Game Object", StringComparison.OrdinalIgnoreCase))
            {
                return "";
            }
            return name;
        }

        private static Type[] TextTypes()
        {
            var found = new List<Type>();
            foreach (var name in TextTypeNames)
            {
                var type = FindType(name);
                if (type != null)
                {
                    found.Add(type);
                }
            }
            return found.ToArray();
        }

        public static Type FindType(string name)
        {
            var type = Type.GetType(name);
            if (type != null)
            {
                return type;
            }

            foreach (var assembly in AppDomain.CurrentDomain.GetAssemblies())
            {
                try
                {
                    type = assembly.GetType(name, false);
                    if (type != null)
                    {
                        return type;
                    }
                }
                catch (Exception)
                {
                    // an assembly that will not be inspected is not a reason to stop
                }
            }
            return null;
        }
    }
}
