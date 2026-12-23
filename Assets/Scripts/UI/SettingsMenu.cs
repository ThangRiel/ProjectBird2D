using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class SettingsMenu : MonoBehaviour
{
    public Slider volumeSlider;
    public Toggle fullscreenToggle;
    public GameObject gameObject;
    private void Start()
    {
        PlayerPrefs.DeleteKey("MasterVolume");
        // Load lại cấu hình cũ khi mở menu
        LoadSettings();
        gameObject.SetActive(false);
        // Lắng nghe sự kiện đổi giá trị trên UI
        volumeSlider.onValueChanged.AddListener(SetVolume);
        fullscreenToggle.onValueChanged.AddListener(SetFullscreen);
    }
    private void Update()
{
    if (Input.GetMouseButtonDown(0))
    {
        var pointer = new PointerEventData(EventSystem.current);
        pointer.position = Input.mousePosition;

        var results = new List<RaycastResult>();
        EventSystem.current.RaycastAll(pointer, results);

        if (results.Count > 0)
        {
            Debug.Log("Bạn đang click vào: " + results[0].gameObject.name,
                results[0].gameObject);
        }
    }
}

    public void SetVolume(float volume)
    {
        AudioListener.volume = volume;
    }

    public void SetFullscreen(bool isFullscreen)
    {
        Screen.fullScreen = isFullscreen;
        PlayerPrefs.SetInt("Fullscreen", isFullscreen ? 1 : 0);
    }

    // ! TÁCH RIÊNG MasterVolume VỚI HÀM SetVolume
    // KHI NÀO NGUỜI CHƠI ẤN SAVE MỚI LƯU
    // CHỨ HIỆN TẠI KHI NGƯỜI CHƠI KÉO THANH SLIDER (VALUE CHANGE) LÀ ĐÃ LƯU RỒI
    public void SaveAndClose()
    {
        PlayerPrefs.SetFloat("MasterVolume", volumeSlider.value);
        PlayerPrefs.SetInt("Fullscreen", fullscreenToggle.isOn ? 1 : 0);
        PlayerPrefs.Save(); // Lưu cứng vào máy

        Time.timeScale = 1f;
        gameObject.SetActive(false); // Ẩn menu đi
    }

    public void JustClose()
    {
        Debug.Log("Đã bấm nút Cancel");

        LoadSettings();
        Time.timeScale = 1f;
        gameObject.SetActive(false); // Ẩn menu đi
    }

    public void OpenSetting()
    {
        LoadSettings();
        Debug.Log("load");
        gameObject.SetActive(true);
        Debug.Log("da bam");
        Time.timeScale = 0f;
    }

    private void LoadSettings()
    {
        // Load âm lượng (mặc định là 100%)
        float savedVolume = PlayerPrefs.GetFloat("MasterVolume", 1f);
        
        volumeSlider.SetValueWithoutNotify(savedVolume);
        AudioListener.volume = savedVolume;

        // Load chế độ màn hình (mặc định theo hệ thống)
        int savedFullscreen = PlayerPrefs.GetInt("Fullscreen", Screen.fullScreen ? 1 : 0);

        fullscreenToggle.SetIsOnWithoutNotify(savedFullscreen == 1);
        Screen.fullScreen = (savedFullscreen == 1);
    }
}