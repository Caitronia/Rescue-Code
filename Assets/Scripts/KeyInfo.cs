using UnityEngine;
using TMPro;

public class KeyInfo : MonoBehaviour
{
    public int totalKeys = 6;
    public TextMeshProUGUI keyText;

    private int keysRemaining;

    public int KeysRemaining   // public getter
    {
        get { return keysRemaining; }
    }

    void Start()
    {
        keysRemaining = totalKeys;
        UpdateKeyText();
    }

    public void CollectKey()
    {
        keysRemaining--;
        UpdateKeyText();
    }

    void UpdateKeyText()
    {
        if (keyText == null) return;

        if (keysRemaining > 0)
        {
            keyText.text = "Keys: " + keysRemaining;
            keyText.color = Color.white;
        }
        else
        {
            keyText.text = "Key Achieved!";
            keyText.color = Color.green;
        }
    }
}
