using UnityEngine;
using TMPro;

public class CodeInputCheck : MonoBehaviour
{
    public TMP_InputField inputField;
    public UnlockGirlAndFollow unlockScript;
    public UIManager uiManager;

    public string correctCode = "0720";

   public void CheckCode()
{
    if (inputField.text == correctCode)
    {
        unlockScript.Unlock();
        uiManager.ShowMessage("Code Correct! Successful!", Color.green);
    }
    else
    {
        uiManager.ShowMessage("Wrong Code!", Color.red);
    }
}
}