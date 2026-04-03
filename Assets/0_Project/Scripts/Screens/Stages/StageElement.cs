using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Game
{
    public class StageElement : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text stageText;
        [SerializeField] private GameObject[] stars;
        [SerializeField] private GameObject lockObject;
        [SerializeField] private GameObject tutorialObject;

        [SerializeField] private GameObject horizontalConnected;
        [SerializeField] private GameObject verticalConnected;

        private int _stage;
        private IGameEvent _gameEvent;

        public void Construct(IGameEvent gameEvent)
        {
            _gameEvent = gameEvent;
        }

        public void SetUp(int stage, bool isLocked, int starCount, bool isTutorial, bool isConnectedHorizontal, bool isConnectedVertical)
        {
            gameObject.SetActive(true);
            _stage = stage;
            stageText.text = stage.ToString();
            lockObject.SetActive(isLocked);
            tutorialObject.SetActive(isTutorial);
            horizontalConnected.SetActive(isConnectedHorizontal);
            verticalConnected.SetActive(isConnectedVertical);

            for (int i = 0; i < stars.Length; i++)
                stars[i].SetActive(i < starCount);

            button.interactable = !isLocked;
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnButtonClick);
        }

        public void SetDisabled()
        {
            gameObject.SetActive(false);
        }

        private void OnButtonClick()
        {
            Debug.Log("Stage " + _stage + " clicked");
            _gameEvent.Trigger(new StageClickedEvent{ Stage = _stage });
        }
    }
}
