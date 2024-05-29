using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

namespace WaWaWW
{
    public class DataWriter : MonoBehaviour
    {
        static string fileName = "/save.json";
        List<GameData> gameDataList = null;

        void Update()
        {
            if (UnityEngine.Input.GetKeyDown(KeyCode.Space))
                PrintFile();
            if (UnityEngine.Input.GetKeyDown(KeyCode.O))
                WriteToFile(new GameData(1f, "Teuvo", 0));
            if (UnityEngine.Input.GetKeyDown(KeyCode.M))
                WriteToFile(new GameData(1f, "Hmmm", 0));
        }

        public void WriteToFile(GameData data)
        {
            string fullPath = Application.persistentDataPath + fileName;
            string dataString = JsonUtility.ToJson(data, true);

            try
            {
                Directory.CreateDirectory(Path.GetDirectoryName(fullPath));

                using (FileStream stream = new FileStream(fullPath, FileMode.Create))
                {
                    using (StreamWriter writer = new StreamWriter(stream))
                    {
                        writer.Write(dataString);
                    }
                }
            }
            catch
            {
                Debug.LogError("Something went wrong when trying to save data to file: " + fullPath);
            }


            // BinaryFormatter bf = new BinaryFormatter();
            // bf.Serialize(file, data);
            // file.Close();
        }
        public GameData LoadFile()
        {
            string fullPath = Application.persistentDataPath + fileName;
            GameData loadedData = null;
            if (File.Exists(fullPath))
            {
                try
                {
                    string dataToLoad = StringifyJson(fullPath);
                    loadedData = JsonUtility.FromJson<GameData>(dataToLoad);
                }
                catch
                {
                    Debug.LogError("Error while attempting to load data from file: " + fullPath);
                }
            }
            return loadedData;
        }

        public void PrintFile()
        {
            GameData data = LoadFile();
            Debug.Log("data.finishTime = " + data.finishTime);
            Debug.Log("data.name = " + data.name);
            Debug.Log("data.score = " + data.score);
        }

        string StringifyJson(string fullPath)
        {
            string dataToLoad = "";
            using (FileStream stream = new FileStream(fullPath, FileMode.Open))
            {
                using (StreamReader reader = new StreamReader(stream))
                {
                    dataToLoad = reader.ReadToEnd();
                }
            }
            return dataToLoad;
        }


    }
}
