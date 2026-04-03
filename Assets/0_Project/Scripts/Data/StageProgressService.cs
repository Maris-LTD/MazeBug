using UnityEngine;

namespace Game
{
    public class StageProgressService : IStageProgressService
    {
        private const string StarKey = "Stage_Stars_";
        private const string InitialKey = "Initial_Progress";
        private const string LastUnlockedKey = "Last_Unlocked_Stage";

        public StageProgressService()
        {
            RandomizeInitialProgress();
        }

        private void RandomizeInitialProgress()
        {
            if (PlayerPrefs.HasKey(InitialKey)) return;
            PlayerPrefs.SetInt(InitialKey, 1);
            var randomInitial = Random.Range(4, 10);

            for (int i = 1; i <= randomInitial; i++)
            {
                SetStarCount(i, Random.Range(0, 4));
            }
            PlayerPrefs.Save();
        }

        public int GetLastUnlockedStage()
        {
            return PlayerPrefs.GetInt(LastUnlockedKey, 0);
        }

        public int GetStarCount(int stage)
        {
            return PlayerPrefs.GetInt(StarKey + stage, 0);
        }

        public void SetStarCount(int stage, int stars)
        {
            if (stage > GetLastUnlockedStage())
            {
                PlayerPrefs.SetInt(LastUnlockedKey, stage);
            }
            PlayerPrefs.SetInt(StarKey + stage, Mathf.Clamp(stars, 0, 3));
            PlayerPrefs.Save();
        }

        public bool IsUnlocked(int stage)
        {
            if (stage <= 1) return true;
            return GetStarCount(stage - 1) > 0;
        }

        public void ResetProgress()
        {
            for (int i = 1; i <= 999; i++)
            {
                PlayerPrefs.DeleteKey(StarKey + i);
            }
        }
    }
}
