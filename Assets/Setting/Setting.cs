using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Setting : MonoBehaviour
{

    public Button confirmButton;
    public Button backButton;
    public TMP_InputField llmInputField;
    public TMP_InputField ttsInputField;
    public TMP_Text prompt;
    // Start is called before the first frame update
    void Start()
    {
        prompt.text = "";
        llmInputField.text = GlobalSetting.Instance.llmUrl;
        ttsInputField.text = GlobalSetting.Instance.ttsUrl;
        confirmButton.onClick.AddListener(Confirm);
        backButton.onClick.AddListener(Back);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void Confirm()
    {
        string llmUrl = llmInputField.text;
        string ttsUrl = ttsInputField.text;
        GlobalSetting.Instance.llmUrl = llmUrl;
        GlobalSetting.Instance.ttsUrl = ttsUrl;
        prompt.text = "Config Saved!";
        //UnityEngine.SceneManagement.SceneManager.LoadScene("Menu");
    }

    public void Back()
    {
        UnityEngine.SceneManagement.SceneManager.LoadScene("Start");
    }
}
