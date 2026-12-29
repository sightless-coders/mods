using System;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using UnityEngine;

namespace Kindergarten1Access
{
    /// <summary>
    /// Presses the thing the player picked, by whichever route the game reacts to. Both routes are
    /// tried and the one that worked is reported, so a tester's log says what this game actually
    /// uses.
    /// </summary>
    public static class ClickInvoker
    {
        public static bool Activate(ClickTarget target, Action<string> log, out string how)
        {
            return Activate(target, true, log, out how);
        }

        /// <summary>
        /// <paramref name="allowRealMouse"/> is the player's setting: a target that needs a real
        /// click is refused, rather than clicked, when it is off.
        /// </summary>
        public static bool Activate(ClickTarget target, bool allowRealMouse, Action<string> log, out string how)
        {
            how = "";
            if (target == null)
            {
                how = "no target";
                return false;
            }

            var component = target.Source as Component;
            if (component == null)
            {
                how = "the target is gone";
                return false;
            }

            if (target.Kind == TargetKind.World)
            {
                if (target.SimulateMouse)
                {
                    if (!allowRealMouse)
                    {
                        how = "needs a real mouse click, which is turned off in the config";
                        return false;
                    }
                    return SimulateMouseClick(component, log, out how);
                }

                if (MouseMessage(component, log, out how))
                {
                    return true;
                }

                // The handler was there but would not run. A real click is the last resort.
                if (!allowRealMouse)
                {
                    return false;
                }
                return SimulateMouseClick(component, log, out how);
            }

            return PointerClick(component, log, out how);
        }

        [DllImport("user32.dll")]
        private static extern bool SetCursorPos(int x, int y);

        [DllImport("user32.dll")]
        private static extern void mouse_event(uint flags, uint dx, uint dy, uint data, UIntPtr extraInfo);

        private const uint LeftDown = 0x0002;
        private const uint LeftUp = 0x0004;

        /// <summary>
        /// The last resort, for a game that hit-tests the mouse itself: put the cursor where the
        /// thing is and click, which is exactly what a sighted player does. It needs a collider to
        /// work out where the thing is, and it moves the real cursor, so it is only used when the
        /// object offers no handler at all.
        /// </summary>
        private static bool SimulateMouseClick(Component component, Action<string> log, out string how)
        {
            how = "";

            var collider = component as Collider;
            if (collider == null)
            {
                how = "no collider to aim at";
                return false;
            }

            Vector3 point;
            try
            {
                var camera = Camera.main;
                if (camera == null)
                {
                    how = "no camera to project through";
                    return false;
                }

                point = camera.WorldToScreenPoint(collider.bounds.center);
                if (point.z < 0f)
                {
                    how = "the object is behind the camera";
                    return false;
                }
            }
            catch (Exception error)
            {
                how = "could not find it on screen: " + Unwrap(error).Message;
                if (log != null) log(how);
                return false;
            }

            try
            {
                // Unity counts screen pixels from the bottom left; the cursor counts from the top.
                int x = (int)point.x;
                int y = Screen.height - (int)point.y;
                SetCursorPos(x, y);
                Thread.Sleep(40);
                mouse_event(LeftDown, 0, 0, 0, UIntPtr.Zero);
                Thread.Sleep(40);
                mouse_event(LeftUp, 0, 0, 0, UIntPtr.Zero);
                how = "real mouse click at " + x + "," + y;
                return true;
            }
            catch (Exception error)
            {
                how = "the mouse click would not go through: " + Unwrap(error).Message;
                if (log != null) log(how);
                return false;
            }
        }

        /// <summary>The older path: Unity calls OnMouseDown on the object the pointer is over.</summary>
        private static bool MouseMessage(Component component, Action<string> log, out string how)
        {
            how = "";
            var down = Method(component.GetType(), "OnMouseDown");
            if (down == null)
            {
                how = "no OnMouseDown on " + component.GetType().Name;
                return false;
            }

            try
            {
                down.Invoke(component, null);
                how = "OnMouseDown";
            }
            catch (Exception error)
            {
                how = "OnMouseDown threw " + Unwrap(error).GetType().Name;
                if (log != null) log(how + ": " + Unwrap(error).Message);
                return false;
            }

            // Unity sends the matching up as well, and some games only act on that.
            var up = Method(component.GetType(), "OnMouseUp");
            if (up != null)
            {
                try
                {
                    up.Invoke(component, null);
                }
                catch (Exception error)
                {
                    if (log != null) log("OnMouseUp threw: " + Unwrap(error).Message);
                }
            }

            return true;
        }

        /// <summary>
        /// The newer path: hand the click to the event system, exactly as a mouse would. Falls back
        /// to calling the handler on the component when the event system is missing or refuses.
        /// </summary>
        private static bool PointerClick(Component component, Action<string> log, out string how)
        {
            how = "";

            var eventData = NewPointerEventData(log);
            var executed = ExecuteThroughEventSystem(component.gameObject, eventData, log);
            if (executed)
            {
                how = "interface click";
                return true;
            }

            var handler = Method(component.GetType(), "OnPointerClick", 1);
            if (handler == null)
            {
                how = "no OnPointerClick on " + component.GetType().Name;
                return false;
            }

            try
            {
                handler.Invoke(component, new[] { eventData });
                how = "direct pointer click";
                return true;
            }
            catch (Exception error)
            {
                how = "OnPointerClick threw " + Unwrap(error).GetType().Name;
                if (log != null) log(how + ": " + Unwrap(error).Message);
                return false;
            }
        }

        private static bool ExecuteThroughEventSystem(GameObject go, object eventData, Action<string> log)
        {
            try
            {
                var executeEvents = TargetCollector.FindType("UnityEngine.EventSystems.ExecuteEvents");
                var handlerType = TargetCollector.FindType(TargetCollector.PointerClick);
                if (executeEvents == null || handlerType == null)
                {
                    return false;
                }

                MethodInfo execute = null;
                foreach (var method in executeEvents.GetMethods(BindingFlags.Public | BindingFlags.Static))
                {
                    if (method.Name == "Execute" && method.IsGenericMethodDefinition && method.GetParameters().Length == 3)
                    {
                        execute = method;
                        break;
                    }
                }

                if (execute == null)
                {
                    return false;
                }

                execute.MakeGenericMethod(handlerType).Invoke(null, new[] { (object)go, eventData, null });
                return true;
            }
            catch (Exception error)
            {
                if (log != null) log("event system click did not run: " + Unwrap(error).Message);
                return false;
            }
        }

        private static object NewPointerEventData(Action<string> log)
        {
            try
            {
                var pointerType = TargetCollector.FindType("UnityEngine.EventSystems.PointerEventData");
                if (pointerType == null)
                {
                    return null;
                }

                object eventSystem = null;
                var eventSystemType = TargetCollector.FindType("UnityEngine.EventSystems.EventSystem");
                if (eventSystemType != null)
                {
                    var current = eventSystemType.GetProperty("current", BindingFlags.Public | BindingFlags.Static);
                    if (current != null)
                    {
                        eventSystem = current.GetValue(null, null);
                    }
                }

                return Activator.CreateInstance(pointerType, new[] { eventSystem });
            }
            catch (Exception error)
            {
                if (log != null) log("could not build a pointer event: " + Unwrap(error).Message);
                return null;
            }
        }

        private static MethodInfo Method(Type type, string name, int arguments = 0)
        {
            var parameters = arguments == 0 ? Type.EmptyTypes : new Type[arguments];
            if (arguments > 0)
            {
                // OnPointerClick takes one BaseEventData. Any single-argument overload is the one.
                foreach (var method in type.GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic))
                {
                    if (method.Name == name && method.GetParameters().Length == arguments)
                    {
                        return method;
                    }
                }
                return null;
            }

            return type.GetMethod(
                name,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                null,
                parameters,
                null);
        }

        private static Exception Unwrap(Exception error)
        {
            var target = error as TargetInvocationException;
            return target != null && target.InnerException != null ? target.InnerException : error;
        }
    }
}
