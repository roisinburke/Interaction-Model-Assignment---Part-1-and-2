using UnityEngine;

public class HayMachine : MonoBehaviour
{
    public float movementSpeed;
    public float horizontalBoundary = 22;

    public GameObject hayBalePrefab; //Reference to the Hay Bale prefab.
    public Transform haySpawnpoint; //The point from which the hay will to be shot.
    public float shootInterval; //The smallest amount of time between shots
    private float shootTimer; //A timer that to keep track whether the machine can shoot or not
    public Transform modelParent; // 1

    // 2
    public GameObject blueModelPrefab;
    public GameObject yellowModelPrefab;
    public GameObject redModelPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        LoadModel();
    }
    private void LoadModel()
    {
        // 1. Destroy the old model
        Destroy(modelParent.GetChild(0).gameObject);

        // Instantiate a placeholder for the new model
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

        // 3. CRUCIAL FIX: Reset the new model's local transform to align with the parent
        if (newModel != null)
        {
            // Fixes the "up above" issue by setting its position relative to the parent to zero.
            newModel.transform.localPosition = Vector3.zero;

            // Fixes the "pointing down" issue by setting its rotation relative to the parent to zero.
            newModel.transform.localRotation = Quaternion.identity;
        }
    }
    // Update is called once per frame
    void Update()
    {
        UpdateMovement();
        Debug.Log("Current X position: " + transform.position.x);
        UpdateShooting();

    }
    private void UpdateMovement()
    {
        float horizontalInput = Input.GetAxisRaw("Horizontal"); // 1

        if (horizontalInput < 0 && transform.position.x > -horizontalBoundary) // 1
        {
            transform.Translate(transform.right * -movementSpeed * Time.deltaTime);
        }
        else if (horizontalInput > 0 && transform.position.x < horizontalBoundary) // 2
        {
            transform.Translate(transform.right * movementSpeed * Time.deltaTime);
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
        Instantiate(hayBalePrefab, haySpawnpoint.position,
        Quaternion.identity);
    }


}