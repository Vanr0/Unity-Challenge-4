using UnityEngine;

public class EnemyX : MonoBehaviour
{
    public string[] names = new string[]
    {
        "Steve",
        "Monica"
    };
    public float speed = 150;

    private Rigidbody enemyRigidBody;
    private GameObject playerGoal;

    // Start is called before the first frame update
    void Start()
    {
        enemyRigidBody = GetComponent<Rigidbody>();
        playerGoal = GameObject.Find("Player Goal");
    }

    // Update is called once per frame
    void Update()
    {
        MoveTowardsGoal();
    }

    public void IncreaseEnemiesSpeed()
    {
        speed += 50;
    }

    private void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.name == "Enemy Goal")
        {
            Destroy(gameObject);
        }
        else if (other.gameObject.name == "Player Goal")
        {
            Destroy(gameObject);
        }

    }

    private void MoveTowardsGoal()
    {
        Vector3 lookDirection = playerGoal.transform.position - transform.position;
        enemyRigidBody.AddForce(lookDirection.normalized * speed * Time.deltaTime, ForceMode.Acceleration);
    }
}
