using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    [SerializeField] bool hasPassedCheckPoint;
    [SerializeField, SceneDropdown] private string beforeCheckPointScene;
    [SerializeField, SceneDropdown] private string afterCheckPointScene;

    #region Singleton
    private static LevelManager _instance;

    public static LevelManager Instance
    {
        get
        {
            if (_instance == null)
                FindFirstObjectByType<LevelManager>().Init();

            return _instance;
        }
    }

    void Awake()
    {
        if (_instance == null)
            Init();
        else if (_instance != this)
            Destroy(gameObject);
    }

    private void Init()
    {
        _instance = this;
    }
    #endregion

    private void Start()
    {
        GameState.Initialize(false);
    }

    public void CheckPoint() => hasPassedCheckPoint = true;

    public void RestartLevel()
    {
        if (hasPassedCheckPoint)
            SceneManager.LoadScene(afterCheckPointScene);
        else SceneManager.LoadScene(beforeCheckPointScene);
    }
}
