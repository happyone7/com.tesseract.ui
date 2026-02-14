using System;
using UnityEngine;

namespace Tesseract.UI
{
    public class UIPanel : MonoBehaviour
    {
        public Action OnShow;
        public Action OnHide;

        [SerializeField] protected bool useAnimation = true;
        [SerializeField] protected Animator anim;

        protected virtual void Awake()
        {
            if (useAnimation && anim == null)
                anim = GetComponent<Animator>();
        }

        public virtual void Toggle()
        {
            if (gameObject.activeInHierarchy)
                Hide();
            else
                Show();
        }

        public void Toggle(bool show)
        {
            if (show) Show();
            else Hide();
        }

        public virtual void Show()
        {
            gameObject.SetActive(true);
            if (useAnimation && anim != null)
                anim.SetTrigger("Show");
            OnShow?.Invoke();
        }

        public virtual void Hide()
        {
            if (useAnimation && anim != null)
                anim.SetTrigger("Hide");
            else
                gameObject.SetActive(false);
            OnHide?.Invoke();
        }

        /// <summary>
        /// Called by animation event at the end of Show animation.
        /// </summary>
        public virtual void ShowEvent()
        {
            gameObject.SetActive(true);
        }

        /// <summary>
        /// Called by animation event at the end of Hide animation.
        /// </summary>
        public virtual void HideEvent()
        {
            gameObject.SetActive(false);
        }
    }
}
