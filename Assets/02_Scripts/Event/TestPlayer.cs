using UnityEngine;
using UnityEngine.InputSystem;

public class TestPlayer : MonoBehaviour
{
    [SerializeField] GameEventSO[] eventSO;
    private EventPlayerManager player;

    private void Awake()
    {
        player = GetComponent<EventPlayerManager>();
    }
    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.pKey.wasPressedThisFrame)
        {
            player.Stop();
        }
        if (Keyboard.current.qKey.wasPressedThisFrame)
        {
            player.Play(eventSO[0]);
        }
        if (Keyboard.current.wKey.wasPressedThisFrame)
        {
            player.Play(eventSO[1]);
        }
    }
}
