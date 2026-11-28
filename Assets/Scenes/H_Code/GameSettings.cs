using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// เก็บ/โหลดค่าตั้งค่า (เสียง, ความละเอียดจอ, เต็มจอ) ด้วย PlayerPrefs
/// ไม่ต้องใส่ใน GameObject ใด ๆ  — โหลดค่าที่บันทึกไว้ให้อัตโนมัติตอนเปิดเกม
/// </summary>
public static class GameSettings
{
    const string VolumeKey = "settings_volume";
    const string ResolutionKey = "settings_resolution";
    const string FullscreenKey = "settings_fullscreen";

    // ---------- เสียง ----------
    public static float Volume
    {
        get => PlayerPrefs.GetFloat(VolumeKey, 1f);
        set
        {
            float v = Mathf.Clamp01(value);
            AudioListener.volume = v;
            PlayerPrefs.SetFloat(VolumeKey, v);
            PlayerPrefs.Save();
        }
    }

    // ---------- เต็มจอ ----------
    public static bool Fullscreen
    {
        get => PlayerPrefs.HasKey(FullscreenKey) ? PlayerPrefs.GetInt(FullscreenKey) == 1 : Screen.fullScreen;
        set
        {
            PlayerPrefs.SetInt(FullscreenKey, value ? 1 : 0);
            PlayerPrefs.Save();
            Screen.fullScreenMode = value ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        }
    }

    // ---------- ความละเอียดจอ ----------
    static Resolution[] resolutions;

    /// <summary>รายการความละเอียดที่จอรองรับ (ไม่ซ้ำ เรียงจากเล็กไปใหญ่)</summary>
    public static Resolution[] Resolutions
    {
        get
        {
            if (resolutions == null)
            {
                var list = new List<Resolution>();
                var seen = new HashSet<long>();
                foreach (var r in Screen.resolutions)
                {
                    long key = (long)r.width * 100000 + r.height;
                    if (seen.Add(key)) list.Add(r);
                }
                list.Sort((a, b) => a.width != b.width ? a.width.CompareTo(b.width) : a.height.CompareTo(b.height));
                resolutions = list.ToArray();
            }
            return resolutions;
        }
    }

    /// <summary>ลำดับของความละเอียดปัจจุบันในรายการ</summary>
    public static int CurrentResolutionIndex
    {
        get
        {
            var res = Resolutions;
            int saved = PlayerPrefs.GetInt(ResolutionKey, -1);
            if (saved >= 0 && saved < res.Length) return saved;
            for (int i = 0; i < res.Length; i++)
                if (res[i].width == Screen.width && res[i].height == Screen.height) return i;
            return res.Length - 1;
        }
    }

    public static void SetResolution(int index)
    {
        var res = Resolutions;
        if (index < 0 || index >= res.Length) return;
        PlayerPrefs.SetInt(ResolutionKey, index);
        PlayerPrefs.Save();
        ApplyResolution(res[index]);
    }

    static void ApplyResolution(Resolution r)
    {
        var mode = Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
        Screen.SetResolution(r.width, r.height, mode);
    }

    /// <summary>มือถือไม่ต้องปรับความละเอียด/เต็มจอ</summary>
    public static bool SupportsScreenSettings => !Application.isMobilePlatform;

    // โหลดค่าที่บันทึกไว้ทุกครั้งที่เปิดเกม
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
    static void ApplySaved()
    {
        AudioListener.volume = Volume;

        if (!SupportsScreenSettings || Application.isEditor) return;
        int saved = PlayerPrefs.GetInt(ResolutionKey, -1);
        var res = Resolutions;
        if (saved >= 0 && saved < res.Length) ApplyResolution(res[saved]);
        else Screen.fullScreenMode = Fullscreen ? FullScreenMode.FullScreenWindow : FullScreenMode.Windowed;
    }
}
