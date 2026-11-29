using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class GameHUD : MonoBehaviour
{
    public PlayerController player;
    public Blaster blaster;
    public Text statusText;
    public Text founderText;

    void Start()
    {
        if (founderText != null) founderText.text = "Founder: SereyVuth";
        if (statusText != null) statusText.text = "SURVIVE  •  COLLECT  •  STAY IN THE ZONE";
    }

    public void ShowMessage(string message)
    {
        if (statusText != null) statusText.text = message;
    }

    public void FireButton() { if (blaster != null) blaster.TryFire(); }
    public void JumpButton() { if (player != null) player.Jump(); }
}
