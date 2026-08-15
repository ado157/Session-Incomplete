using UnityEngine;
using UnityEngine.UI;

public class DesktopIconTextBold : MonoBehaviour
{
    public Text myComputerText;
    public Text neighborText;

    void Start()
    {
        if (myComputerText != null)
        {
            myComputerText.fontStyle = FontStyle.Bold;
        }

        if (neighborText != null)
        {
            neighborText.fontStyle = FontStyle.Bold;
        }
    }
}