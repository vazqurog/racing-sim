using System;
using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{
    public enum Axel
    {
        Front,
        Rear
    }

    // Serializable allows the following variables to become accessible for editing and viewing in the unity editor.
    [Serializable] public struct Wheel
    {
        public GameObject wheelModel;
        public WheelCollider wheelCollider;
        public Axel axel;
        public bool isRightSide;
    }

    public float maxAcceleration = 30.0f;
    public float brakeAcceleration = 50.0f;

    public float maxSteerAngle = 30.0f;
    public float steerSpeed = 90.0f;           
    public float steerReturnSpeed = 120.0f;    
    public float highSpeedSteerFactor = 0.4f;  
    public float highSpeedThreshold = 25.0f;   

    public Vector3 _centerOfMass;

    public List<Wheel> wheels;

    float moveInput;
    float steerInput;
    float currentSteerAngle;

    private Rigidbody carRb;

    // mph: 2.237f, km/h: 3.6f
    public float SpeedMph => carRb != null ? carRb.linearVelocity.magnitude * 3.6f / 2.5f : 0f;


    void Start()
    {
        carRb = GetComponent<Rigidbody>();

        // Y is set to -.25 in the unity editor to avoid the car from flipping.
        // setting the class member didn't update the Car body
        carRb.centerOfMass = _centerOfMass;
    }

    // The Update() function run once per frame and captures input and animations
    void Update()
    {
        GetInputs();
        AnimateWheels();
    }

    // The FixedUpdate() function is where most physic related things go since this function runs every 0.02 seconds.
    void FixedUpdate()
    {
        Move();
        Steer();
        Brake();
    }

    // Scans for inputs
    // vertical = W, S
    // horizontal = A, D
    void GetInputs()
    {
        moveInput = Input.GetAxis("Vertical");
        steerInput = Input.GetAxis("Horizontal");
    }

    // Update the torque of each wheel
    void Move()
    {
        foreach (var wheel in wheels)
        {
            wheel.wheelCollider.motorTorque = moveInput * maxAcceleration * 300 * Time.deltaTime;
        }
    }

    void Steer()
    {
        float speedT = Mathf.InverseLerp(0f, highSpeedThreshold, carRb.linearVelocity.magnitude);
        float allowedAngle = maxSteerAngle * Mathf.Lerp(1f, highSpeedSteerFactor, speedT);
        float targetAngle = steerInput * allowedAngle;

        bool returningToCenter = Mathf.Abs(targetAngle) < Mathf.Abs(currentSteerAngle);
        float rate = returningToCenter ? steerReturnSpeed : steerSpeed;

        currentSteerAngle = Mathf.MoveTowards(currentSteerAngle, targetAngle, rate * Time.fixedDeltaTime);

        foreach (var wheel in wheels)
        {
            if (wheel.axel == Axel.Front)
            {
                wheel.wheelCollider.steerAngle = currentSteerAngle;
            }
        }
    }

    // FIXME: update the controls.md docs to match the expected controls
    // Brake() scans for the " brake " input the slows the vehicle down
    void Brake()
    {
        if (Input.GetKey(KeyCode.Space))
        {
            foreach (var wheel in wheels)
            {
                wheel.wheelCollider.brakeTorque = 300 * brakeAcceleration * Time.deltaTime;
            }
        }
        else
        {
            foreach (var wheel in wheels)
            {
                wheel.wheelCollider.brakeTorque = 0;
            }
        }
    }

    // AnimateWheels() updates the rotation and position of each wheel to handle animations.
    // this handles both moving rotations and turning position
    void AnimateWheels()
    {
        foreach (var wheel in wheels)
        {
            Quaternion rot;
            Vector3 pos;
            wheel.wheelCollider.GetWorldPose(out pos, out rot);

            // 90 makes the left side correct, -90 makes the right side correct
            // fix model in blender ?
            Quaternion offset = wheel.isRightSide
                ? Quaternion.Euler(0f, -90f, 0f)
                : Quaternion.Euler(0f, 90f, 0f);

            wheel.wheelModel.transform.position = pos;
            wheel.wheelModel.transform.rotation = rot * offset;
        }
    }
}
