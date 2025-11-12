using UnityEngine;

public class HayMachine : MonoBehaviour
{
    public float baseMovementSpeed = 20f; // New: Use this for the starting speed
    public float speedIncreaseAmount = 5f; // New: Amount to increase speed by on hit
    public float horizontalBoundary = 22;

    public GameObject hayBalePrefab;
    public Transform haySpawnpoint;
    public float shootInterval;
    private float shootTimer;
    public Transform modelParent;

    public GameObject blueModelPrefab;
    public GameObject yellowModelPrefab;
    public GameObject redModelPrefab;

    // NEW: Use this private variable for the speed that actually moves the machine
    private float currentMovementSpeed;

    void Start()
    {
        // NEW: Initialize current speed
        currentMovementSpeed = baseMovementSpeed;
        LoadModel();
    }

    // NEW PUBLIC METHOD: Called by Sheep.cs when a sheep is hit by hay
    public void IncreaseSpeed()
    {
        currentMovementSpeed += speedIncreaseAmount;
        Debug.Log("Hay Machine speed increased to: " + currentMovementSpeed);
    }

    // ... (LoadModel method remains the same) ...
    private void LoadModel()
    {
        // 1. Destroy the old model
        if (modelParent.childCount > 0)
        {
            Destroy(modelParent.GetChild(0).gameObject);
        }

        GameObject newModel = null;

        // 2. Instantiate the correct model based on GameSettings
        switch (GameSettings.hayMachineColor)
        {
            case HayMachineColor.Blue:
                newModel = Instantiate(blueModelPrefab, modelParent);
                break;

            case HayMachineColor.Yellow:
                newModel = Instantiate(yellowModelPrefab, modelParent);
                break;

            case HayMachineColor.Red:
                newModel = Instantiate(redModelPrefab, modelParent);
                break;
        }

        if (newModel != null)
        {
            newModel.transform.localPosition = Vector3.zero;
            newModel.transform.localRotation = Quaternion.identity;
        }
    }

    void Update()
    {
        UpdateMovement();
        Debug.Log("Current X position: " + transform.position.x);
        UpdateShooting();
    }

    private void UpdateMovement()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal");

        if (horizontalInput < 0 && transform.position.x > -horizontalBoundary)
        {
            transform.Translate(transform.right * -currentMovementSpeed * Time.deltaTime);
        }
        else if (horizontalInput > 0 && transform.position.x < horizontalBoundary)
        {
            transform.Translate(transform.right * currentMovementSpeed * Time.deltaTime);
        }
    }

    private void UpdateShooting()
    {
        shootTimer -= Time.deltaTime;
        if (shootTimer <= 0 && Input.GetKey(KeyCode.Space))
        {
            shootTimer = shootInterval;
            ShootHay();
        }
    }

    private void ShootHay()
    {
        SoundManager.Instance.PlayShootClip();
        Instantiate(hayBalePrefab, haySpawnpoint.position, Quaternion.identity);
    }
}