using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Cysharp.Threading.Tasks;
using Newtonsoft.Json;
using UnityEngine;

public static class SaveLoad
{
    public static Action CompleteSave;
    public static Action<UserData> CompleteLoad;
    public static Action FailedProcess;
    
    private const string FileName = "save.json";
    private static string DirectoryPath => Path.Combine(Application.persistentDataPath, "Saves");

    /// <summary>
    /// UserData Save 비동기 함수
    /// 상황 확인을 위해 Callback Chain 필요
    /// </summary>
    /// <param name="data"></param>
    public static void Save(UserData data) => SaveDataAsync(data).Forget();
    /// <summary>
    /// UserData Load 비동기 함수
    /// 상황 확인을 위해 Callback Chain 필요
    /// </summary>
    public static void Load() => LoadDataAsync().Forget();

    
    #region Save & Load Async Func
    
    private static async UniTaskVoid SaveDataAsync(UserData data)
    {
        string filePath = Path.Combine(DirectoryPath, FileName);
        
        CheckDirectory();

        try
        {
            string json = JsonConvert.SerializeObject(data);

            await File.WriteAllTextAsync(filePath, json, Encoding.UTF8);
        }
        catch (Exception e)
        {
            Debug.Log($"<color=red>Save Failed : {e}</color>");
            FailedProcess?.Invoke();
            return;
        }
        
        CompleteSave?.Invoke();
    }
    private static async UniTaskVoid LoadDataAsync()
    {
        string filePath = Path.Combine(DirectoryPath, FileName);

        UserData data;
        
        try
        {
            string json = await File.ReadAllTextAsync(filePath, Encoding.UTF8);
            data = JsonConvert.DeserializeObject<UserData>(json);
        }
        catch (Exception e)
        {
            Debug.Log($"<color=red>Load Failed : {e}</color>");
            FailedProcess?.Invoke();
            return;
        }
        
        CompleteLoad?.Invoke(data);
    }
    private static void CheckDirectory()
    {
        if (Directory.Exists(DirectoryPath)) return;
        
        Directory.CreateDirectory(DirectoryPath);
    }
    
    #endregion
}
