using System.Collections;
using UnityEngine;
using UnityEngine.Animations.Rigging;

public class IKController : MonoBehaviour
{
    public Transform hipRotationTarget;
    public MultiRotationConstraint hipRotationConstraint;

    public TwoBoneIKConstraint leftArmConstraint, rightArmConstraint;
    private float hipYaw;
    private float hipPitch;
    private Quaternion startHipRotation;

    void Awake()
    {
        startHipRotation = hipRotationTarget.localRotation;
        hipRotationConstraint = GetComponentInChildren<MultiRotationConstraint>();

        //with the arm weights at zero the ik hints have no say in how the elbows bend
        if(leftArmConstraint == null || rightArmConstraint == null)
            return;

        leftArmConstraint.weight = 0f;
        rightArmConstraint.weight = 0f;
    }

    public void RotateHips(float amount) => RotateHipsYaw(amount);

    public void ResetHips()
    {
        hipYaw = 0f;
        hipPitch = 0f;
        hipRotationTarget.localRotation = startHipRotation;
    }

    public void RotateHipsYaw(float amount)
    {
        hipYaw = amount;
        ApplyHipRotation();
    }

    public void RotateHipsPitch(float amount)
    {
        hipPitch = amount;
        ApplyHipRotation();
    }

    private void ApplyHipRotation() => hipRotationTarget.localRotation = Quaternion.Euler(hipPitch, hipYaw, 0f);

}
