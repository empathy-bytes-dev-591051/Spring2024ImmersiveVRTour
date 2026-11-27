using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using UnityEngine;

[Serializable]
public class ImageInfo
{
    public string file;
    public string license;
    public string licenseUrl;
    public string credit;
    public string filePage;
    public bool attributionRequired;
}

[Serializable]
public class BuildingInfo
{
    public string name;
    public string description;
    public string tagline;
    public string wikiUrl;
    public List<ImageInfo> images = new();
}

public class BuildingDatabase : MonoBehaviour
{
    [SerializeField]
    private TextAsset buildingsInfo;

    private static BuildingDatabase instance;

    private void Awake() => instance = this;

    private static Dictionary<string, BuildingInfo> map;

    public static bool TryGet(string osmId, out BuildingInfo info)
    {
        map ??= JsonConvert.DeserializeObject<Dictionary<string, BuildingInfo>>(
            instance.buildingsInfo.text
        );

        info = null;
        return !string.IsNullOrEmpty(osmId) && map.TryGetValue(osmId, out info);
    }
}
