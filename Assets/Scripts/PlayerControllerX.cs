using System.Collections;
using UnityEngine;

public class PlayerControllerX : MonoBehaviour
{
    public bool hasPowerUp;
    public GameObject powerUpIndicator;
    public int powerUpDuration = 5;
    public ParticleSystem dirtParticle;

    private Rigidbody playerRigidBody;
    private float speed = 600;
    private float accelerationSpeed = 10;
    private GameObject focalPoint;
    private float normalStrength = 10;
    private float powerUpStrength = 20;
    private float boostDuration = 2;
    private bool hasBoost = false;

    void Start()
    {
        playerRigidBody = GetComponent<Rigidbody>();
        focalPoint = GameObject.Find("Focal Point");
    }

    void Update()
    {
        MovePlayer();
        FollowPlayer();
        BoostPlayer();
    }

    private void BoostPlayer()
    {
        if (Input.GetKeyDown(KeyCode.Space) && !hasBoost)
        {
            playerRigidBody.AddForce(focalPoint.transform.forward * accelerationSpeed, ForceMode.Impulse);
            hasBoost = true;
            dirtParticle.Play();
            StartCoroutine("BoostCooldown");
        }
    }

    private void MovePlayer()
    {
        float verticalInput = Input.GetAxis("Vertical");
        playerRigidBody.AddForce(focalPoint.transform.forward * verticalInput * speed * Time.deltaTime, ForceMode.Acceleration);
    }

    private void FollowPlayer()
    {
        powerUpIndicator.transform.position = transform.position + new Vector3(0, -0.6f, 0);
        dirtParticle.transform.position = transform.position + new Vector3(0, -0.5f, 0);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Powerup"))
        {
            Destroy(other.gameObject);
            hasPowerUp = true;
            powerUpIndicator.SetActive(true);
            StartCoroutine("PowerUpCooldown");
        }
    }
    IEnumerator PowerUpCooldown()
    {
        yield return new WaitForSeconds(powerUpDuration);
        hasPowerUp = false;
        powerUpIndicator.SetActive(false);
    }

    IEnumerator BoostCooldown()
    {
        yield return new WaitForSeconds(boostDuration);
        hasBoost = false;
        dirtParticle.Stop();
    }

    private void OnCollisionEnter(Collision collision)
    {
        GameObject colliderGameObject = collision.gameObject;

        if (colliderGameObject.CompareTag("Enemy"))
        {
            Rigidbody colliderRigidBody = colliderGameObject.GetComponent<Rigidbody>();
            Vector3 awayFromPlayer = colliderGameObject.transform.position - transform.position;

            if (hasPowerUp)
            {
                colliderRigidBody.AddForce(awayFromPlayer * powerUpStrength, ForceMode.Impulse);
            }
            else
            {
                colliderRigidBody.AddForce(awayFromPlayer * normalStrength, ForceMode.Impulse);
            }
        }
    }
}
