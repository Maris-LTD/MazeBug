using UnityEngine;
using UnityEngine.UI;

namespace Game{
    public class CountdownBar : MonoBehaviour{
        [SerializeField] private Image fillImage;

        public void SetFillAmount(float amount){
            fillImage.fillAmount = amount;
        }
    }
}