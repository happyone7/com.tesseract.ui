using UnityEngine;
using UnityEngine.EventSystems;

namespace Tesseract.UI
{
    public class MovableUI : UIPanel, IPointerDownHandler, IPointerUpHandler, IDragHandler
    {
        public RectTransform rectTransform;

        [SerializeField] protected bool clampToScreen = false;
        [SerializeField] protected Vector2 screenSize = new Vector2(1920, 1080);

        private Vector2 originalPosition;
        protected Vector2 distanceFromCenter;
        private bool isMoving = false;

        protected override void Awake()
        {
            base.Awake();
            if (rectTransform == null)
                rectTransform = GetComponent<RectTransform>();
        }

        public virtual void InitView()
        {
            UpdateClampedPosition();
        }

        public void SetScreenSize(Vector2 size)
        {
            screenSize = size;
            UpdateClampedPosition();
        }

        protected virtual void InitPosition(Vector2 pos)
        {
            rectTransform.anchoredPosition = pos;
        }

        public void OnPointerDown(PointerEventData eventData)
        {
            isMoving = true;
            originalPosition = rectTransform.anchoredPosition;
            distanceFromCenter = eventData.position - (Vector2)rectTransform.anchoredPosition;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!isMoving) return;

            Vector2 deltaMove = (eventData.position - distanceFromCenter) - originalPosition;
            Vector2 newPosition = originalPosition + deltaMove;

            rectTransform.anchoredPosition = clampToScreen ? ClampPosition(newPosition) : newPosition;
        }

        public virtual void OnPointerUp(PointerEventData eventData)
        {
            isMoving = false;
        }

        public void UpdateClampedPosition()
        {
            if (clampToScreen)
                rectTransform.anchoredPosition = ClampPosition(rectTransform.anchoredPosition);
        }

        protected virtual void Save() { }
        protected virtual void Load() { }

        private Vector2 ClampPosition(Vector2 targetPosition)
        {
            Vector2 halfSize = rectTransform.sizeDelta / 2f;

            float minX = -screenSize.x + halfSize.x;
            float maxX = -halfSize.x;
            float minY = halfSize.y;
            float maxY = screenSize.y - halfSize.y;

            return new Vector2(
                Mathf.Clamp(targetPosition.x, minX, maxX),
                Mathf.Clamp(targetPosition.y, minY, maxY)
            );
        }
    }
}
