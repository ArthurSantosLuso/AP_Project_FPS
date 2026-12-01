using UnityEngine;
using System.Collections.Generic;

public class OpenClose : MonoBehaviour
{
    [SerializeField] private List<GameObject> objToOpen;
    [SerializeField] private List<GameObject> objToClose;

    public void OpenCloseObjs()
    {
        foreach (GameObject obj in objToOpen)
            obj.SetActive(!obj.activeSelf);

        foreach (GameObject obj in objToClose)
        {
            obj.SetActive(!obj.activeSelf);
        }
    }
}
