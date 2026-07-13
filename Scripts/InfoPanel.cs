using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InfoPanel : MonoBehaviour
{
    [Header("UI References")]
    public Canvas infoCanvas;
    public TextMeshProUGUI infoText;
    public ScrollRect scrollRect;

    [Header("Content")]
    [TextArea(5, 15)]
    public string historyText = "";

    [Header("Audio")]
    public AudioSource revealSound;    // sound when object is tapped
    public AudioSource dismissSound;   // optional: sound when panel closed

    private bool isFocused = false;

    void Start()
    {
        if (infoCanvas) infoCanvas.enabled = false;
    }

    public void Reveal()
    {
        if (isFocused) return;
        isFocused = true;
        if (infoCanvas) infoCanvas.enabled = true;
        if (infoText) infoText.text = historyText;
        if (scrollRect) scrollRect.verticalNormalizedPosition = 1f;
        if (revealSound) revealSound.Play();
    }

    public void Dismiss()
    {
        if (infoCanvas) infoCanvas.enabled = false;
        isFocused = false;
        if (dismissSound) dismissSound.Play();
        FindObjectOfType<TapToReveal>().ShowAll();
    }
}