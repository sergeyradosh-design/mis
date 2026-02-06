// See https://aka.ms/new-console-template for more information
using System;
using System.Collections.Generic;

class AppConfig
{
    private static AppConfig instance;
    private Dictionary<string, string> settings;
    private AppConfig()
    {
        settings = new Dictionary<string, string>();
    }
    public static AppConfig Instance
    {
        get
        {
            if (instance == null)
                instance = new AppConfig();
            return instance;
        }
    }
    public void SetSetting(string key, string value)
    {
        settings[key] = value;
    }
    public string GetSetting(string key)
    {
        if (settings.ContainsKey(key))
            return settings[key];
        return "Not found";
    }
}
class Program
{
    static void Main()
    {
        AppConfig config = AppConfig.Instance;
        config.SetSetting("Theme", "Dark");
        config.SetSetting("Language", "English");
        Console.WriteLine(config.GetSetting("Theme"));     
        Console.WriteLine(config.GetSetting("Language"));  
        AppConfig config2 = AppConfig.Instance;
        Console.WriteLine(Object.ReferenceEquals(config, config2)); 
    }
}

