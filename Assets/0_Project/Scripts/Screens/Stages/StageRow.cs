namespace Game
{
    using UnityEngine;

    public class StageRow : MonoBehaviour
    {
        [SerializeField] private StageElement[] stageElements;

        private bool _isConstructed = false;

        public void Construct(IGameEvent gameEvent)
        {
            if (_isConstructed) return;
            _isConstructed = true;

            for (int i = 0; i < stageElements.Length; i++)
            {
                stageElements[i].Construct(gameEvent);
            }
        }

        public void SetUp(int rowIndex, int totalStages, IStageProgressService progressService, bool isFromLeft = false)
        {
            var startIndex = rowIndex * stageElements.Length;

            if (isFromLeft)
            {
                for (int i = stageElements.Length - 1; i >= 0; i--)
                {
                    var index = stageElements.Length - i;
                    var stage = startIndex + index;

                    if (stage > totalStages)
                    {
                        stageElements[i].SetDisabled();
                        continue;
                    }

                    var isLocked = !progressService.IsUnlocked(stage);
                    var starCount = progressService.GetStarCount(stage);
                    var isConnectedH = index != 1 && stage + 1 <= totalStages;
                    var isConnectedV = index == stageElements.Length && stage < totalStages;

                    stageElements[i].SetUp(stage, isLocked, starCount, IsTutorialStage(stage), isConnectedH, isConnectedV);
                }
            }
            else
            {
                for (int i = 0; i < stageElements.Length; i++)
                {
                    var index = i + 1;
                    var stage = startIndex + index;

                    if (stage > totalStages)
                    {
                        stageElements[i].SetDisabled();
                        continue;
                    }

                    var isLocked = !progressService.IsUnlocked(stage);
                    var starCount = progressService.GetStarCount(stage);
                    var isConnectedH = index != stageElements.Length && stage + 1 <= totalStages;
                    var isConnectedV = index == stageElements.Length && stage < totalStages;

                    stageElements[i].SetUp(stage, isLocked, starCount, IsTutorialStage(stage), isConnectedH, isConnectedV);
                }
            }
        }

        private bool IsTutorialStage(int stage)
        {
            return stage == 1;
        }
    }
}
