using UnityEngine;

public class BulletVisual : MonoBehaviour
{
    private Vector3 direction;
    private float speed;

    public void Initialize(Vector3 dir, float bulletSpeed)
    {
        direction = dir;
        speed = bulletSpeed;
    }

    void Update()
    {
        transform.position += direction * speed * Time.deltaTime;
    }
}
