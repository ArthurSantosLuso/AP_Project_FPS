using UnityEngine;
using UnityEngine.SceneManagement;

public class OnCollisionOpenScene : MonoBehaviour
{
    [SerializeField, SceneDropdown] private string sceneToOpen;
    public void OnTriggerEnter(Collider collision)
    {
        if (collision.GetComponent<PlayerInput>())
        SceneManager.LoadScene(sceneToOpen);
    }
}
