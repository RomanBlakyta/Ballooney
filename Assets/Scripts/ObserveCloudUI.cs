using UnityEngine;

public class ObserveCloudUI : MonoBehaviour
{
    [SerializeField] private GameObject safeCloud;
    [SerializeField] private GameObject deadCloud;

    public void SafeCloud()
    {
        deadCloud.SetActive(false);
        safeCloud.SetActive(true);
    }

    public void DeadCloud()
    {
        safeCloud.SetActive(false);
        deadCloud.SetActive(true);
    }

    public void HideCloud()
    {
        safeCloud.SetActive(false);
        deadCloud.SetActive(false);
    }
}
