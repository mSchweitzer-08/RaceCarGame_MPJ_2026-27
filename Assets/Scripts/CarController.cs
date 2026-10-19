using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class CarController : MonoBehaviour
{
    [Header("Wheel Colliders")]
    [SerializeField] private WheelCollider frontLeftCollider;
    [SerializeField] private WheelCollider frontRightCollider;
    [SerializeField] private WheelCollider rearLeftCollider;
    [SerializeField] private WheelCollider rearRightCollider;

    [Header("Wheel Visual Meshes")]
    [SerializeField] private Transform frontLeftMesh;
    [SerializeField] private Transform frontRightMesh;
    [SerializeField] private Transform rearLeftMesh;
    [SerializeField] private Transform rearRightMesh;

    [Header("Drive")]
    [SerializeField] private float motorForceForward = 1500f;
    [SerializeField] private float motorForceReverse = 700f;
    [SerializeField] private float brakeForce = 300f;

    [Header("Steering")]
    [SerializeField] private float maxSteerAngle = 30f;
    [SerializeField] private float steerSpeed = 5f;

    [Header("Stability")]
    [SerializeField] private Vector3 centerOfMassOffset = new Vector3(0f, -0.5f, 0f);

    private Rigidbody rb;
    private float verticalInput;
    private float horizontalInput;
    private float currentSteerAngle;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.centerOfMass += centerOfMassOffset;
    }

    private void Update()
    {
        verticalInput = Input.GetAxis("Vertical");
        horizontalInput = Input.GetAxis("Horizontal");

        UpdateWheelVisual(frontLeftCollider, frontLeftMesh);
        UpdateWheelVisual(frontRightCollider, frontRightMesh);
        UpdateWheelVisual(rearLeftCollider, rearLeftMesh);
        UpdateWheelVisual(rearRightCollider, rearRightMesh);
    }

    private void FixedUpdate()
    {
        ApplyMotor();
        ApplySteer();
    }

    private void ApplyMotor()
    {
        bool hasInput = Mathf.Abs(verticalInput) > 0.01f;
        float motorTorque = verticalInput >= 0f
            ? verticalInput * motorForceForward
            : verticalInput * motorForceReverse;

        rearLeftCollider.motorTorque = motorTorque;
        rearRightCollider.motorTorque = motorTorque;

        float applyBrake = hasInput ? 0f : brakeForce;
        frontLeftCollider.brakeTorque = applyBrake;
        frontRightCollider.brakeTorque = applyBrake;
        rearLeftCollider.brakeTorque = applyBrake;
        rearRightCollider.brakeTorque = applyBrake;
    }

    private void ApplySteer()
    {
        float targetSteerAngle = horizontalInput * maxSteerAngle;
        currentSteerAngle = Mathf.Lerp(currentSteerAngle, targetSteerAngle, Time.fixedDeltaTime * steerSpeed);

        frontLeftCollider.steerAngle = currentSteerAngle;
        frontRightCollider.steerAngle = currentSteerAngle;
    }

    private void UpdateWheelVisual(WheelCollider collider, Transform mesh)
    {
        if (collider == null || mesh == null) return;

        collider.GetWorldPose(out Vector3 position, out Quaternion rotation);
        mesh.SetPositionAndRotation(position, rotation);
    }
}
