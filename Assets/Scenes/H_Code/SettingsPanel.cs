using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// หน้าตั้งค่า: ปรับเสียง + ขนาดหน้าจอ + เต็มจอ
/// ใส่ที่ Panel ตั้งค่า (ใช้ได้ทั้งในฉากเมนูและฉากเกม)
/// ปุ่ม "กลับ" ให้ผูกกับ MainMenu.ShowMain (หน้าเมนู) หรือ PauseMenu.CloseSettings (ตอนหยุดเกม)
/// </summary>
public class SettingsPanel : MonoBehaviour
{
    [Header("เสียง")]
    public Slider volumeSlider;          // Min 0, Max 1
    public TMP_Text volumeValueText;     // ไม่บังคับ แสดง 0-100%

    [Header("หน้าจอ (ซ่อนอัตโนมัติบนมือถือ)")]
    public TMP_Dropdown resolutionDropdown;
    public Toggle fullscreenToggle;

    bool hooked;

    void OnEnable()
    {
        Hook();
        Refresh();
    }

    void Hook()
    {
        if (hooked) return;
        hooked = true;

        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0f;
            volumeSlider.maxValue = 1f;
            volumeSlider.onValueChanged.AddListener(OnVolumeChanged);
        }

        if (resolutionDropdown != null)
        {
            resolutionDropdown.ClearOptions();
            var options = new List<string>();
            foreach (var r in GameSettings.Resolutions) options.Add(r.width + " x " + r.height);
            resolutionDropdown.AddOptions(options);
            resolutionDropdown.onValueChanged.AddListener(GameSettings.SetResolution);
        }

        if (fullscreenToggle != null)
            fullscreenToggle.onValueChanged.AddListener(v => GameSettings.Fullscreen = v);

        if (!GameSettings.SupportsScreenSettings)
        {
            if (resolutionDropdown != null) resolutionDropdown.gameObject.SetActive(false);
            if (fullscreenToggle != null) fullscreenToggle.gameObject.SetActive(false);
        }
    }

    /// <summary>ดึงค่าปัจจุบันมาแสดงทุกครั้งที่เปิดหน้านี้</summary>
    void Refresh()
    {
        if (volumeSlider != null) volumeSlider.SetValueWithoutNotify(GameSettings.Volume);
        UpdateVolumeText(GameSettings.Volume);

        if (resolutionDropdown != null)
        {
            resolutionDropdown.SetValueWithoutNotify(GameSettings.CurrentResolutionIndex);
            resolutionDropdown.RefreshShownValue();
        }

        if (fullscreenToggle != null) fullscreenToggle.SetIsOnWithoutNotify(GameSettings.Fullscreen);
    }

    void OnVolumeChanged(float v)
    {
        GameSettings.Volume = v;
        UpdateVolumeText(v);
    }

    void UpdateVolumeText(float v)
    {
        if (volumeValueText != null) volumeValueText.text = Mathf.RoundToInt(v * 100f) + "%";
    }
}
