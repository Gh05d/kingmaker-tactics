using HarmonyLib;
using Kingmaker.View;

namespace KingmakerTactics.UI {
    /// <summary>
    /// Keeps the world camera still while the Tactics panel is open. The game's edge scrolling
    /// (CameraRig.GetCameraScrollShiftByMouse) only compares the mouse with the screen borders and
    /// never asks whether the cursor is over UI. Patching the rig covers both callers
    /// (CameraController and KingdomCameraController) and holds no state that could outlive the panel.
    /// </summary>
    static class CameraInputBlock {
        [HarmonyPatch(typeof(CameraRig), nameof(CameraRig.TickScroll))]
        static class TickScrollPatch {
            // A scripted scroll or a middle-mouse drag that was already running still needs its
            // tick to finish, otherwise the rig keeps the stale routine / drag anchor.
            static bool Prefix(CameraRig __instance) =>
                !TacticsPanel.IsOpen || __instance.m_ScrollRoutine != null || __instance.m_BaseMousePoint.HasValue;
        }

        [HarmonyPatch(typeof(CameraZoom), nameof(CameraZoom.UpdateInputFromMouse))]
        static class ZoomInputPatch {
            static bool Prefix() => !TacticsPanel.IsOpen;
        }
    }
}
