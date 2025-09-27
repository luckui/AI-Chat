using SimpleJSON;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;

//public class MyCertificateHandler : CertificateHandler
//{
//    // 这里返回 true 表示我们信任所有证书
//    protected override bool ValidateCertificate(byte[] certificateData)
//    {
//        return true; // 始终信任证书
//    }
//}

public class DialogSystem : MonoBehaviour
{
    //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
    public TMP_Text question;
    public TMP_Text answer;
    public TMP_InputField inputField;
    public AudioSource audioSource; // 新增：用于播放语音
    void Start()
    {
        //ServicePointManager.SecurityProtocol = SecurityProtocolType.Tls12;
        ServicePointManager.ServerCertificateValidationCallback =
            (sender, certificate, chain, sslPolicyErrors) => true;
        //WavUtility.ToAudioClip(new byte[0], 0, "test"); // 确保WavUtility类被引用
        question.text = "";
        answer.text = "";
        inputField.text = "";
        inputField.onEndEdit.AddListener(OnSubmit);
        inputField.ActivateInputField();
    }

    void Update()
    {

    }

    private void OnSubmit(string userInput)
    {
        if (string.IsNullOrWhiteSpace(userInput)) return;
        question.text = userInput;
        answer.text = "请求中...";
        StartCoroutine(SendRequest(userInput));
        inputField.ActivateInputField();
    }

    IEnumerator SendRequest(string userInput)
    {
        ServicePointManager.ServerCertificateValidationCallback = (sender, certificate, chain, sslPolicyErrors) => true;
        string url = GlobalSetting.Instance.llmUrl;
        //string system_prompt = File.ReadAllText("Assets/Gaming/system_prompt.txt");
        //string json = "{\"model\": \"Qwen/Qwen2.5-1.5B-Instruct\", \"messages\": [{\"role\":\"system\", \"content\":\"" + system_prompt +"\" },{\"role\": \"user\", \"content\": \"" + userInput + "\"}]}";
        //byte[] postData = Encoding.UTF8.GetBytes(json);

        //string system_prompt = File.ReadAllText("./Assets/Gaming/system_prompt.txt");
        TextAsset txt = Resources.Load<TextAsset>("system_prompt");
        string system_prompt = txt.text;
        var messages = new JSONArray();
        var sysMsg = new JSONObject();
        sysMsg["role"] = "system";
        sysMsg["content"] = system_prompt;
        messages.Add(sysMsg);

        var userMsg = new JSONObject();
        userMsg["role"] = "user";
        userMsg["content"] = userInput;
        messages.Add(userMsg);

        var payload = new JSONObject();
        payload["model"] = "Qwen/Qwen2.5-1.5B-Instruct";
        payload["messages"] = messages;

        string json = payload.ToString();
        byte[] postData = Encoding.UTF8.GetBytes(json);

        UnityWebRequest request = new UnityWebRequest(url, "POST");
        //request.certificateHandler = new MyCertificateHandler(); // 使用自定义的证书处理器
        request.uploadHandler = new UploadHandlerRaw(postData);
        request.downloadHandler = new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", "application/json");
        Debug.Log(url);

        yield return request.SendWebRequest();

        if (request.result == UnityWebRequest.Result.Success)
        {
            string responseText = request.downloadHandler.text;
            var resjson = SimpleJSON.JSON.Parse(responseText);

            //Debug.Log(resjson.ToString());
            //Debug.Log(resjson["choices"][0]["message"]["content"]);
            string aiReply = resjson["choices"][0]["message"]["content"].ToString();
            answer.text = aiReply;

            // 新增：请求TTS并播放语音
            StartCoroutine(RequestTTSAndPlay(aiReply, "vertin"));
        }
        else
        {
            answer.text = $"Error: {request.responseCode}\n{request.error}";
        }
    }

    IEnumerator RequestTTSAndPlay(string text, string character)
    {
        string ttsUrl = GlobalSetting.Instance.ttsUrl;
        //var ttsData = new { text = text, character = character };
        //string ttsJson = JsonUtility.ToJson(ttsData);
        string ttsJson = "{\"text\": " + text + ", \"character\": \"" + character + "\"}";
        Debug.Log(ttsJson);
        UnityWebRequest ttsRequest = new UnityWebRequest(ttsUrl, "POST");
        //ttsRequest.certificateHandler = new MyCertificateHandler();
        byte[] ttsPostData = Encoding.UTF8.GetBytes(ttsJson);
        ttsRequest.uploadHandler = new UploadHandlerRaw(ttsPostData);
        ttsRequest.downloadHandler = new DownloadHandlerBuffer();
        ttsRequest.SetRequestHeader("Content-Type", "application/json");

        yield return ttsRequest.SendWebRequest();

        if (ttsRequest.result == UnityWebRequest.Result.Success)
        {
            byte[] wavData = ttsRequest.downloadHandler.data;
            // 使用WavUtility或类似工具将wav字节转换为AudioClip
            AudioClip clip = WavUtility.ToAudioClip(wavData, 0, "tts_clip");
            if (audioSource != null && clip != null)
            {
                audioSource.clip = clip;
                audioSource.Play();
            }
        }
        else
        {
            Debug.LogError($"TTS请求失败: {ttsRequest.responseCode} {ttsRequest.error}");
        }
    }
}