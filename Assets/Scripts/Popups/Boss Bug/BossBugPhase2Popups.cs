using UnityEngine;

public class BossBugPhase2Popups : MonoBehaviour
{
    public BossBugPhase2 bossBugPhase2;

    void OnDestroy()
    {
        bossBugPhase2.popupsAlive--;
    }
}
