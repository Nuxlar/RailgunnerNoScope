using RoR2.HudOverlay;
using UnityEngine;

namespace RailgunnerNoScope
{
    public class WeakspotController : MonoBehaviour
    {
        public GameObject scopeOverlayPrefab = Main.hudOverlay;
        private OverlayController overlayController;

        public void Start()
        {
            this.overlayController = HudOverlayManager.AddOverlay(this.gameObject, new OverlayCreationParams()
            {
                prefab = this.scopeOverlayPrefab,
                childLocatorEntry = "ScopeContainer"
            });
        }

        public void OnDisable()
        {
            this.RemoveOverlay(0.0f);
        }


        protected void RemoveOverlay(float transitionDuration)
        {
            if (this.overlayController == null)
                return;
            HudOverlayManager.RemoveOverlay(this.overlayController);
            this.overlayController = null;
        }
    }
}