using UnityEngine;

namespace Game
{
    public abstract class ABasePopup : MonoBehaviour
    {
        public void Show() => gameObject.SetActive(true);
        public void Hide() => gameObject.SetActive(false);
    }
}
