using UnityEngine;

public class CatapultLauncher : MonoBehaviour
{
    [Header("Catapult Setup")]
    public GameObject catapultArm;  
    public Transform launchPoint;   
    public GameObject projectilePrefab;  

    [Header("Physics Parameters")]
    public float initialAngularVelocity = 0f;  
    public float angularAcceleration = 10f;    
    public float armLength = 3f;               
    public float accelerationTime = 1f;        

    private Rigidbody armRigidbody;
    private bool isLaunching = false;

    void Start()
    {
        armRigidbody = catapultArm.GetComponent<Rigidbody>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetMouseButtonDown(0))
        {
            if (!isLaunching)
            {
                StartCoroutine(LaunchSequence());
            }
        }
    }

    private System.Collections.IEnumerator LaunchSequence()
    {
        isLaunching = true;

        float elapsedTime = 0f;
        while (elapsedTime < accelerationTime)
        {
            armRigidbody.AddTorque(Vector3.up * angularAcceleration * armRigidbody.mass, ForceMode.Acceleration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        // u = initial tangential velocity = initialAngularVelocity * armLength
        float u = initialAngularVelocity * armLength;
        // a = tangential acceleration = angularAcceleration * armLength
        float a = angularAcceleration * armLength;
        // v = final tangential velocity
        float v = u + (a * accelerationTime);

        GameObject projectile = Instantiate(projectilePrefab, launchPoint.position, launchPoint.rotation);

        Vector3 launchDirection = catapultArm.transform.forward; 
        projectile.GetComponent<Rigidbody>().velocity = launchDirection * v;

        isLaunching = false;
    }
}