using System.IO;
using System.Runtime.InteropServices;
using UnityEngine;

public class MainManager : MonoBehaviour
{
    private static MainManager instance;
    public static MainManager GetInstance()
    {
        return instance;
    }

    private void Awake()
    {
        if (instance != null)
        {
            Destroy(gameObject);
            return;
        }
        instance = this;
        DontDestroyOnLoad(gameObject);
        LoadColor();
    }

    public Color TeamColor = Color.white;

    [System.Serializable]
    class SaveData
    {
        public Color TeamColor;
        public string MyName;
    }

    public void SaveColor()
    {
        string folder = Application.persistentDataPath;//"C:\\Users\\Administrator\\Desktop";
        string fileName = "saveData.Json";
        string fullath = Path.Combine(folder, fileName);

        SaveData data = new SaveData();
        data.TeamColor = TeamColor;
        data.MyName = "Big";
        string  j = JsonUtility.ToJson(data);
        PlayerPrefs.SetString("saveData", j);

        File.WriteAllText(fullath, j);
        /*PlayerPrefs.SetFloat("TeamColor", TeamColor.r);
        PlayerPrefs.SetFloat("TeamColor", TeamColor.g);
        PlayerPrefs.SetFloat("TeamColor", TeamColor.b);
        PlayerPrefs.SetFloat("TeamColor", TeamColor.a);*/
    }

    public void LoadColor()
    {
        string folder = Application.persistentDataPath; //"C:\\Users\\Administrator\\Desktop";
        string fileName = "saveData.Json";
        string fullath = Path.Combine(folder, fileName);

        string j = PlayerPrefs.GetString("saveData");
        var data = JsonUtility.FromJson<SaveData>(j);
        TeamColor = data.TeamColor;
        

        /*TeamColor.r = PlayerPrefs.GetFloat("TeamColor.r");
        TeamColor.g = PlayerPrefs.GetFloat("TeamColor.g");
        TeamColor.b = PlayerPrefs.GetFloat("TeamColor.b");
        TeamColor.a = PlayerPrefs.GetFloat("TeamColor.a");*/
    }
}
