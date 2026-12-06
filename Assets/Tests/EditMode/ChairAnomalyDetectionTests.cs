
using System;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;

public class ChairAnomalyDetectionTests
{
    private GameObject player;
    private GameObject chair;
    private Component anomaly;
    private Type anomalyType;

    [SetUp]
    public void SetUp()
    {
        anomalyType = AppDomain.CurrentDomain
            .GetAssemblies()
            .Select(a => a.GetType("ChairAnomaly"))
            .FirstOrDefault(t => t != null);

        Assert.IsNotNull(anomalyType);

        player = new GameObject("TestPlayer");
        player.transform.position =
            new Vector3(0, 1000, 0);

        chair = GameObject.CreatePrimitive(
            PrimitiveType.Cube
        );

        chair.name = "TestChair";
        chair.transform.position =
            new Vector3(0, 1000, 5);

        anomaly = chair.AddComponent(anomalyType);

        SetField("player", player.transform);
        SetField("detectionRange", 10f);
        SetField("lookThreshold", 0.8f);

        Physics.SyncTransforms();
    }

    private void SetField(string name, object value)
    {
        var field = anomalyType.GetField(name);

        Assert.IsNotNull(field, name);
        field.SetValue(anomaly, value);
    }

    private bool IsPlayerLooking()
    {
        var method = anomalyType.GetMethod(
            "IsPlayerLookingAtMe",
            BindingFlags.Instance |
            BindingFlags.NonPublic
        );

        Assert.IsNotNull(method);

        Physics.SyncTransforms();

        return (bool)method.Invoke(anomaly, null);
    }

    [Test]
    public void LookingDirectlyAtChair_IsDetected()
    {
        player.transform.forward = Vector3.forward;

        Assert.IsTrue(IsPlayerLooking());
    }

    [Test]
    public void LookingAway_IsNotDetected()
    {
        player.transform.forward = Vector3.back;

        Assert.IsFalse(IsPlayerLooking());
    }

    [Test]
    public void LookingSideways_IsNotDetected()
    {
        player.transform.forward = Vector3.right;

        Assert.IsFalse(IsPlayerLooking());
    }

    [Test]
    public void LookingBack_IsDetectedAgain()
    {
        player.transform.forward = Vector3.back;
        Assert.IsFalse(IsPlayerLooking());

        player.transform.forward = Vector3.forward;
        Assert.IsTrue(IsPlayerLooking());
    }

    [Test]
    public void OutsideDetectionRange_IsNotDetected()
    {
        chair.transform.position =
            new Vector3(0, 1000, 15);

        player.transform.forward = Vector3.forward;

        Assert.IsFalse(IsPlayerLooking());
    }

    [Test]
    public void MissingPlayerReference_DoesNotThrow()
    {
        SetField("player", null);

        var method = anomalyType.GetMethod(
            "Update",
            BindingFlags.Instance |
            BindingFlags.NonPublic
        );

        Assert.IsNotNull(method);

        Assert.DoesNotThrow(
            () => method.Invoke(anomaly, null)
        );
    }

    [TearDown]
    public void TearDown()
    {
        if (chair != null)
            UnityEngine.Object.DestroyImmediate(chair);

        if (player != null)
            UnityEngine.Object.DestroyImmediate(player);
    }
}
