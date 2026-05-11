using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class CameraSceneController : MonoBehaviour
{
    [Header("UI Panels")]
    public GameObject livePanel;
    public GameObject reviewPanel;

    [Header("Display Elements")]
    public RawImage liveCameraView;
    public RawImage capturedPreview;

    private WebCamTexture _webCamTexture;

    void Start()
    {
        _webCamTexture = new WebCamTexture();
        liveCameraView.texture = _webCamTexture;
        _webCamTexture.Play();

        livePanel.SetActive(true);
        reviewPanel.SetActive(false);
    }

    public void OnCaptureClick()
    {
        Texture2D photo = new Texture2D(_webCamTexture.width, _webCamTexture.height);
        photo.SetPixels(_webCamTexture.GetPixels());
        photo.Apply();

        OCRDataManager.CapturedImage = photo;
        capturedPreview.texture = photo;

        livePanel.SetActive(false);
        reviewPanel.SetActive(true);
    }

    public void OnSubmitClick()
    {
        if (OCRDataManager.CapturedImage != null)
        {
            _webCamTexture.Stop();
            SceneManager.LoadScene("ResultScene");
        }
    }

    public void OnRetakeClick()
    {
        OCRDataManager.CapturedImage = null;
        livePanel.SetActive(true);
        reviewPanel.SetActive(false);
    }
}