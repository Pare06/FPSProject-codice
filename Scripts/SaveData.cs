using System;
using System.IO;
using Newtonsoft.Json;

public class SaveData
{
    [JsonIgnore]
    public static readonly string Location = $@"C:\Users\{Environment.UserName}\AppData\Local\temp_game_data\data.sav";

    public static SaveData Load()
    {
        string saveJson = File.ReadAllText(Location);

        return JsonConvert.DeserializeObject<SaveData>(saveJson);
    }

    public static void Save(SaveData save)
    {
        string saveJson = JsonConvert.SerializeObject(save);

        File.WriteAllText(Location, saveJson);
    }
}