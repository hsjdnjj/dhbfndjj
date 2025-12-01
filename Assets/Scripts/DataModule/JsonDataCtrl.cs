using Newtonsoft.Json;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JsonDataCtrl 
{

    public T ReadJsonInfo<T>(string tempPath)
    {

        var strJson = GetJsonStr(tempPath);
        if (strJson.IsNull())
        {
            return default(T);
        }
        return JsonConvert.DeserializeObject<T>(strJson);
    }

    public List<T> ReadJsonInfoList<T>(string tempPath)
    {
        var strJson = GetJsonStr(tempPath);
        if (strJson.IsNull())
        {
            return null;
        }
        return JsonConvert.DeserializeObject<List<T>>(strJson);
    }

    private string GetJsonStr(string tempPath) => AssetsManager.Instance.LoadAssetImmediate<TextAsset>(tempPath)?.text;
}
