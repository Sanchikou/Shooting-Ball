using UnityEngine;

public class BallSpawner : MonoBehaviour
{
    public GameObject ballPrefab;
    public Transform spawnPoint;
    public float shootForce = 15f;
    public float ballLifeTime = 5f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            Shoot();
        }
    }

    void Shoot()
    {
        GameObject ball = Instantiate(
            ballPrefab,
            spawnPoint.position,
            spawnPoint.rotation
        );

        Rigidbody rb = ball.GetComponent<Rigidbody>();

        rb.AddForce(
            spawnPoint.forward * shootForce,
            ForceMode.Impulse
        );

        Destroy(ball, ballLifeTime);
    }
}