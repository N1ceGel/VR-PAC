using UnityEngine;
using UnityEngine.UI;
using System.Collections;
using TMPro;

public class TutorialManager : MonoBehaviour
{
    public int hintsUsed = 0;
    public TMP_Text hintsUsedText;
    public void ShowHint(string hint)
    {
        hintsUsedText.text = hint;
    }
    public void HideHint()
    {
        hintsUsedText.text = "";
    }
}

