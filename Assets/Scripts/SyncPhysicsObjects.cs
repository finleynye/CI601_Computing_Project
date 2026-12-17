using UnityEngine;

public class SyncPhysicsObjects : MonoBehaviour
{
    ConfigurableJoint joint;
    [SerializeField] private Rigidbody animatedRigidbody;
    [SerializeField] private int solverIterations = 20, solverVelocityIterations = 10;

    public bool syncAnimation;

    //this code remember rest pose so animation rotate in joint space
    Quaternion startLocalRotation;
    Transform animationRoot;

    //set the solver passes per physics step and remember the starting rotation
    void Awake()
    {
        joint = GetComponent<ConfigurableJoint>();
        var body = GetComponent<Rigidbody>();

        //sets how many passes the solver makes each physics step
        //fixed timestep controls how often those steps happen
        body.solverIterations = solverIterations;
        body.solverVelocityIterations = solverVelocityIterations;

        var animator = animatedRigidbody != null ? animatedRigidbody.GetComponentInParent<Animator>() : null;
        animationRoot = animator != null ? animator.transform : null;

        startLocalRotation = transform.localRotation;
    }

    void FixedUpdate()
    {
        UpdateJointFromAnimation();
    }

    //give the drive a target angle so collisions can still affect the limb
    public void UpdateJointFromAnimation()
    {
        if(!syncAnimation)
            return;

        //gives the joint a rotation to aim for so the drive can apply torque whilst collisions still affect the limb
        ConfigurableJointExtensions.SetTargetRotationLocal(joint, animatedRigidbody.transform.localRotation, startLocalRotation);
    }
}
