using System.Collections.Generic;
using System.IO;
using System.Runtime.CompilerServices;
using System.Runtime.Serialization.Formatters.Binary;
using TMPro.SpriteAssetUtilities;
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
        }

        public void WriteToFile(GameData data)
        {
            string fullPath = Application.persistentDataPath + fileName;
            string dataString;
            GameData[] dataArray;
            // Get current data from file and add the new data
            // This is kinda shit code
            if (File.Exists(fullPath))
            {
                dataArray = JsonHelper.FromJson<GameData>(ReadJson(fullPath));
                gameDataList = new List<GameData>(dataArray);
                gameDataList.Add(data);
                dataArray = gameDataList.ToArray();
                dataString = JsonHelper.ToJson(dataArray, true);
            }
            else
            {
                GameData[] firstArray = { data };
                dataString = JsonHelper.ToJson(firstArray, true);
            }

            //Write changed data to file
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
        }
        public GameData[] LoadFile()
        {
            string fullPath = Application.persistentDataPath + fileName;
            GameData[] loadedData = null;
            if (File.Exists(fullPath))
            {
                try
                {
                    string dataToLoad = ReadJson(fullPath);
                    loadedData = JsonHelper.FromJson<GameData>(ReadJson(fullPath));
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
            GameData[] data = LoadFile();
            foreach (GameData d in data)
            {
                Debug.Log(d.ToString());
            }

        }

        string ReadJson(string fullPath)
        {
            string returnedJson = "";
            using (FileStream stream = new FileStream(fullPath, FileMode.Open))
            {
                using (StreamReader reader = new StreamReader(stream))
                {
                    returnedJson = reader.ReadToEnd();
                }
            }
            return returnedJson;
        }

        public void ClearData()
        {
            string fullpath = Application.persistentDataPath + fileName;
            File.Delete(fullpath);
        }

    }
}