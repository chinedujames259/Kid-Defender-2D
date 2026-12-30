using UnityEngine;

public class Enemy_respawner : MonoBehaviour
{
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private Transform[] respawnPoints;
    [SerializeField] private float cooldown = 2f;
    [Space]
    [SerializeField] private float cooldownDecreaseRate = .05f;
    [SerializeField]private float cooldowncap = .7f;
   private float timer;
   private Transform player;
    private void Awake()
    {
        player = FindAnyObjectByType<Player>().transform;
    }

    private void Update()
    {
        timer -= Time.deltaTime;

        if(timer < 0)
        {
            timer = cooldown;
            creatNewEnemy();

            cooldown = Mathf.Max(cooldowncap,cooldown - cooldownDecreaseRate);
        }
    }
    private void creatNewEnemy()
    {
        int respawnPointIndex = Random.Range(0,respawnPoints.Length);
        Vector3 spawnPoint = respawnPoints[respawnPointIndex].position;

        GameObject newEnemy = Instantiate(enemyPrefab,spawnPoint,Quaternion.identity);

        bool createdOnTheRight = newEnemy.transform.position.x >player.transform.position.x;

        if (createdOnTheRight)
        {
            newEnemy.GetComponent<Enemy>().flip();
        }
    }
}
