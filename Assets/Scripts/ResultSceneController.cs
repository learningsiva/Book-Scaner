using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using UnityEngine.Networking;

public class ResultSceneController : MonoBehaviour
{
    [Header("Form Fields")]
    public TMP_InputField titleField;
    public TMP_InputField authorField;
    public TMP_InputField categoryField; // This will display the "genre"
    public TMP_InputField isbnField;

    [Header("UI Feedback")]
    public RawImage previewImage;
    public TextMeshProUGUI statusText;

    public MLKitController mlKit;

    // Updated API Endpoints
    private string teamApiUrl = "https://book-inventory-658347504708.europe-west1.run.app/extract-book";
    private string googleSheetUrl = "https://script.google.com/macros/s/AKfycbxk0QlFTpPEGBavNVprw3wwMuxmqiZ0k6wnp-Gc3_uuNaspJS5NfwrUpKfxhx8lC0DgAg/exec";

    void Start()
    {
        if (OCRDataManager.CapturedImage != null)
        {
            previewImage.texture = OCRDataManager.CapturedImage;
            statusText.text = "Extracting raw text...";
            mlKit.ProcessImage(OCRDataManager.CapturedImage);
        }
    }

    public void StartAIFiltering(string rawText)
    {
        statusText.text = "AI is organizing data...";
        StartCoroutine(CallTeamAPI(rawText));
    }

    IEnumerator CallTeamAPI(string rawText)
    {
        // Matches your Input: { "text": "..." }
        string jsonToSend = "{\"text\":\"" + rawText.Replace("\"", "\\\"").Replace("\n", "\\n") + "\"}";

        using (UnityWebRequest request = new UnityWebRequest(teamApiUrl, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonToSend);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            yield return request.SendWebRequest();

            if (request.result == UnityWebRequest.Result.Success)
            {
                ParseAndFillForm(request.downloadHandler.text);
            }
            else
            {
                statusText.text = "AI API Error: " + request.error;
            }
        }
    }

    public void ParseAndFillForm(string jsonResponse)
    {
        try
        {
            // Parse the wrapper first
            ApiResponse response = JsonUtility.FromJson<ApiResponse>(jsonResponse);

            if (response.success && response.data != null)
            {
                titleField.text = response.data.title ?? "";
                authorField.text = response.data.author ?? "";
                categoryField.text = response.data.genre ?? ""; // Mapping genre to category field
                // ISBN isn't in your team's current API output, so we keep it empty or find it via Regex
                statusText.text = "Data Ready to Save";
            }
            else
            {
                statusText.text = "AI could not find book details.";
            }
        }
        catch (System.Exception e)
        {
            statusText.text = "JSON Parsing Error";
            Debug.LogError("Error: " + e.Message);
        }
    }

    public void OnConfirmSave()
    {
        statusText.text = "Saving to Google Sheets...";
        StartCoroutine(PostToGoogleSheet());
    }

    IEnumerator PostToGoogleSheet()
    {
        // Use the formal class instead of 'var'
        SheetUploadData finalData = new SheetUploadData()
        {
            title = titleField.text,
            author = authorField.text,
            category = categoryField.text,
            isbn = isbnField.text
        };

        string json = JsonUtility.ToJson(finalData);
        Debug.Log("Sending to Sheet: " + json); // Check this in your Console!

        using (UnityWebRequest www = new UnityWebRequest(googleSheetUrl, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(json);
            www.uploadHandler = new UploadHandlerRaw(bodyRaw);
            www.downloadHandler = new DownloadHandlerBuffer();
            www.SetRequestHeader("Content-Type", "application/json");

            yield return www.SendWebRequest();

            if (www.result == UnityWebRequest.Result.Success)
            {
                statusText.text = "Successfully Saved!";
            }
            else
            {
                statusText.text = "Sheet Error: " + www.error;
            }
        }
    }
}