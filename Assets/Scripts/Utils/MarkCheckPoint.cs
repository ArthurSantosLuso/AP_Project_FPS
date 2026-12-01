using UnityEngine;

public class MarkCheckPoint : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.name == "Player")
        {
            LevelManager.Instance.CheckPoint();
        }
    }
}
