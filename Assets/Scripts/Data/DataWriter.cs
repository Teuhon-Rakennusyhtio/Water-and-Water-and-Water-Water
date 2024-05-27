using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace WaWaWW
{
    public class DataWriter : MonoBehaviour
    {
        static string filePath;

        public void WriteToFile(float finalTime, string playerName, int score) 
        {
            filePath = Application.persistentDataPath + "/save.dat";
            FileStream file;

            if(File.Exists(filePath)) file = File.OpenWrite(filePath);
            else file = File.Create(filePath);

            GameData data = new GameData(finishTimeF: finalTime, nameStr: playerName, scoreInt: score );
            BinaryFormatter bf = new BinaryFormatter();
            bf.Serialize(file, data);
            file.Close();
        }
        public GameData ReturnFile()
        {
            filePath = Application.persistentDataPath + "/save.dat";
            FileStream file;

            if(File.Exists(filePath)) file = File.OpenRead(filePath);
            else
            {
                Debug.LogError("File not found");
                return null;
            }

            BinaryFormatter bf = new BinaryFormatter();
            GameData data = (GameData) bf.Deserialize(file);
            file.Close();

            return data;
        }
        public void PrintFile()
        {
            GameData data = ReturnFile();
            Debug.Log("data.finishTime = " + data.finishTime);
            Debug.Log("data.name = " + data.name);
            Debug.Log("data.score = " + data.score);
        }
        

    }
}
