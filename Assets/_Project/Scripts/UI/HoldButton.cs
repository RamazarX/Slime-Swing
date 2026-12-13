using UnityEngine;
using UnityEngine.EventSystems;

namespace SlimeSwing.UI
{
    public enum MobileAction
    {
        Left,
        Right,
        Grapple
    }

    public class HoldButton : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private MobileAction action;

        public static bool LeftPressed { get; private set; }
        public static bool RightPressed { get; private set; }
        public static bool GrapplePressed { get; private set; }

        public void SetAction(MobileAction newAction) => action = newAction;

        public void OnPointerDown(PointerEventData eventData) => SetState(true);
        public void OnPointerUp(PointerEventData eventData) => SetState(false);

        private void OnDisable() => SetState(false);

        private void SetState(bool state)
        {
            switch (action)
            {
                case MobileAction.Left: LeftPressed = state; break;
                case MobileAction.Right: RightPressed = state; break;
                case MobileAction.Grapple: GrapplePressed = state; break;
            }
        }
    }
}
