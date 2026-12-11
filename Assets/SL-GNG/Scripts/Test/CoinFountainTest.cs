using UnityEngine;

public class CoinFountainTest : MonoBehaviour
{
    [SerializeField] private StarFountain fountain;

    public bool CanPreview => Application.isPlaying && isActiveAndEnabled &&
                              fountain != null && fountain.isActiveAndEnabled;

    public void PlayPreview()
    {
        if (CanPreview) fountain.PlayStarBurst();
    }

    public void StopPreview()
    {
        if (CanPreview) fountain.StopStarBurst();
    }
}

