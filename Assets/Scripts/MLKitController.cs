using UnityEngine;
using UnityEngine.Android;

public class MLKitController : MonoBehaviour
{
    void Start()
    {
        if (!Permission.HasUserAuthorizedPermission(Permission.Camera))
        {
            Permission.RequestUserPermission(Permission.Camera);
        }
    }

    public void ProcessImage(Texture2D tex)
    {
#if UNITY_EDITOR
        Debug.Log("Editor Mode: Skipping ML Kit. Please test on APK.");
#elif UNITY_ANDROID
        byte[] bytes = tex.EncodeToJPG();
        // Ensure this matches your Package Name exactly
        using (AndroidJavaClass bridge = new AndroidJavaClass("com.MyTeamName.BookScanner.MLKitBridge"))
        {
            bridge.CallStatic("recognizeText", bytes);
        }
#endif
    }

    public void OnTextRecognized(string result)
    {
        OCRDataManager.RawExtractedText = result;
        var resultController = FindObjectOfType<ResultSceneController>();
        if (resultController != null)
        {
            resultController.StartAIFiltering(result);
        }
    }

    public void OnTextError(string error)
    {
        Debug.LogError("ML Kit Error: " + error);
    }
}