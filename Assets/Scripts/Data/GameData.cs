using System.Diagnostics;

namespace WaWaWW
{
    [System.Serializable]
    public class GameData
    {
        public float finishTime;
        public string name;
        public int score;

        public GameData(float finishTimeF, string nameStr, int scoreInt)
        {
            finishTime = finishTimeF;
            name = nameStr;
            score = scoreInt;
        }
        public override string ToString()
        {
            return $"Gamedata: finishTime={finishTime}, name={name}, score={score}";
        }

    }
}