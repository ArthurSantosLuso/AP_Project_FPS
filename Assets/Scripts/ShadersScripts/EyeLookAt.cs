using UnityEngine;

public class EyeLookAt : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float speed = 5f;

    private void LateUpdate()
    {
        Quaternion look = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, look, speed * Time.deltaTime);
    }
}