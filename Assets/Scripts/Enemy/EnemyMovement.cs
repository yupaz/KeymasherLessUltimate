using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private KeyboardGenerator keyboardGenerator;

    [Header("Movement Settings")]
    [SerializeField] private float minSpeed = 1.2f;
    [SerializeField] private float maxSpeed = 2.2f;
    [SerializeField] private float rotationSpeed = 10f;

    [Header("Destination Settings")]
    [SerializeField] private float heightAboveKey = 0.5f;
    [SerializeField] private float destinationOffset = 0.25f;
    [SerializeField] private float stoppingDistance = 0.05f;

    [Header("Waiting Settings")]
    [SerializeField] private float minWaitTime = 0.3f;
    [SerializeField] private float maxWaitTime = 1f;

    private const string letters = "AZERTYUIOPQSDFGHJKLMWXCVBN,;:!";

    private Vector3 targetPosition;
    private float movementSpeed;
    private float waitTimer;
    private bool isWaiting;
    private bool isInitialized;
    private char previousLetter;

    public void Initialize ( KeyboardGenerator generator )
    {
        keyboardGenerator = generator;
    }

    private void Start ()
    {
        if ( keyboardGenerator == null )
        {
            Debug.LogError("Keyboard Generator is missing.", this);
            return;
        }

        movementSpeed = Random.Range(minSpeed, maxSpeed);

        ChooseDestination();

        isInitialized = true;
    }

    private void Update ()
    {
        if ( ! isInitialized ) return;
        if ( isWaiting )
        {
            waitTimer -= Time.deltaTime;

            if ( waitTimer <= 0f )
            {
                isWaiting = false;
                ChooseDestination();
            }

            return;
        }

        MoveTowardsDestination();
    }

    private void ChooseDestination ()
    {
        char randomLetter;

        do
        {
            int randomIndex = Random.Range(0, letters.Length);
            randomLetter = letters[randomIndex];
        }
        while ( randomLetter == previousLetter );

        GameObject targetKey = keyboardGenerator.GetKey(randomLetter);

        if ( targetKey == null ) return;

        previousLetter = randomLetter;

        float offsetX = Random.Range(-destinationOffset, destinationOffset);
        float offsetZ = Random.Range(-destinationOffset, destinationOffset);

        targetPosition = targetKey.transform.position + new Vector3(offsetX, heightAboveKey, offsetZ);
    }

    private void MoveTowardsDestination ()
    {
        Vector3 direction = targetPosition - transform.position;

        if ( direction.magnitude <= stoppingDistance )
        {
            transform.position = targetPosition;

            isWaiting = true;

            waitTimer = Random.Range(minWaitTime, maxWaitTime);

            return;
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, movementSpeed * Time.deltaTime);

        direction.y = 0f;

        if ( direction.sqrMagnitude > 0.001f )
        {
            Quaternion targetRotation = Quaternion.LookRotation(-direction.normalized);

            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
        }
    }
}
