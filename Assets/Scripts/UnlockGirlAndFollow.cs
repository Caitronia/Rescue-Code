using UnityEngine;

public class UnlockGirlAndFollow : MonoBehaviour
{
    public GameObject invisibleWall;
    public GameObject codePanel;
    public GirlFollowPlayer girlFollowScript;

    public void Unlock()
    {
        if (invisibleWall != null) invisibleWall.SetActive(false);
        if (codePanel != null) codePanel.SetActive(false);

        if (girlFollowScript != null)
            girlFollowScript.follow = true; // girl starts following player
    }
}