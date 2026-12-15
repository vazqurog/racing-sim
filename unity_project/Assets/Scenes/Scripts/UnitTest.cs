using NUnit.Framework;
using UnityEngine;


public class CarAndCameraTests
{
    GameObject car;
    GameObject cam;
    CameraFollow follow;

    [SetUp]
    public void SetUp()
    {
        car = new GameObject("Car");
        car.transform.position = new Vector3(10f, 0f, 20f);
        car.transform.rotation = Quaternion.Euler(0f, 45f, 0f);

        cam = new GameObject("Camera");
        follow = cam.AddComponent<CameraFollow>();
        follow.carTarget = car.transform;
    }

    


    // runs aftere every test 
    [TearDown]
    public void TearDown()
    {
        Object.DestroyImmediate(car);
        Object.DestroyImmediate(cam);
    }

    // This test checks that the camera is in the correct position behind on the car on initilization
    // We ran into issues with the camera drifting off on intilization and after
    [Test]
    public void SnapToCar_PutsCameraAtOffsetBehindCar()
    {
        follow.SnapToCar();

        Vector3 expected = car.transform.TransformPoint(follow.moveOffset);
        Assert.That(Vector3.Distance(cam.transform.position, expected), Is.LessThan(0.001f));
    }

    [Test]
    // Checks the dot product to make sure the camera is facing the car in the correct orientation. 
    public void SnapToCar_CameraFacesTheCar()
    {
        follow.SnapToCar();

        Vector3 toCar = (car.transform.position - cam.transform.position).normalized;
        float dot = Vector3.Dot(cam.transform.forward, toCar);

        Assert.That(dot, Is.GreaterThan(0.9f));
    }

    [Test]
    // Checks if the camera has no car object attached, exits quiety and will not throw Null ref
    public void SnapToCar_WithNoTarget_DoesNotThrow()
    {
        follow.carTarget = null;
        Assert.DoesNotThrow(() => follow.SnapToCar());
    }

    [Test]
    // confirm that car is not moving when initlized
    public void SpeedMph_IsZero_BeforeStartRuns()
    {
        var controller = car.AddComponent<CarController>();
        Assert.AreEqual(0f, controller.SpeedMph);
    }
    [Test]
    public void CameraFollow_DefaultsCheck()
    {
        Assert.That(follow.maxLagDistance, Is.GreaterThan(0f));
        Assert.That(follow.moveSmoothness, Is.GreaterThan(0f));
        Assert.That(follow.moveOffset.z, Is.LessThan(0f)); 
    }

    [Test]
    public void CarController_DefaultsCheck()
    {
        var c = car.AddComponent<CarController>();
        Assert.That(c.maxSteerAngle, Is.InRange(0f, 90f));
        Assert.That(c.highSpeedSteerFactor, Is.InRange(0f, 1f));
        Assert.That(c.brakeAcceleration, Is.GreaterThan(0f));
    }
}