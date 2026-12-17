using UnityEngine;
using UnityEngine.Animations.Rigging;

public class ConstraintTargetFollow : MonoBehaviour
{
    [SerializeField] private Transform ragdollBone;
    [SerializeField] private float maxGrabDistance = 0.5f;
    public bool followBone = true;
    [SerializeField] private float spring = 200f, damper = 15f;
    private SpringJoint handJoint;

    private Renderer targetRenderer;
    private MaterialPropertyBlock originalColour;

    [SerializeField] private TwoBoneIKConstraint leg;
    [SerializeField, Min(0f)] private float legSpring = 15f;
    [SerializeField, Min(0f)] private float heldLegDamper = 10f, releasedLegDamper = 3f;

    //attach a spring between the limb and the handle
    public void Grab()
    {
        var body = ragdollBone.GetComponentInParent<Rigidbody>();

        if(body == null)
            return;

        //stops the target moving back to the limb whilst dragging
        followBone = false;
        if(handJoint != null)
            return;

        //use a light drive to guide the knee whilst the spring pulls the ankle
        if(leg != null)
            leg.weight = 1f;
        SetDrives(leg != null);
        handJoint = body.gameObject.AddComponent<SpringJoint>();
        handJoint.autoConfigureConnectedAnchor = false;

        //keeps the grab point local to the body and the other end in world space
        handJoint.anchor = body.transform.InverseTransformPoint(ragdollBone.position);
        handJoint.connectedAnchor = ragdollBone.position;

        //spring depends on the gap, damping depends on how fast it changes
        handJoint.spring = spring;
        handJoint.damper = damper;

        //this sets where the spring starts pulling and doesnt cap how far the gizmo can move
        handJoint.minDistance = handJoint.maxDistance = 0f;
    }

    //free the arm or let the knee follow the leg ik
    void SetDrives(bool guideLeg)
    {
        Transform bone = ragdollBone;
        //work up the chain from the wrist or ankle
        for(int i = 0; i < 3 && bone != null; i++, bone = bone.parent)
        {
            var sync = bone.GetComponent<SyncPhysicsObjects>();
            if(sync != null)
                sync.syncAnimation = guideLeg;

            var joint = bone.GetComponent<ConfigurableJoint>();
            if(joint == null)
                continue;

            //turning sync off leaves the last target rotation set
            //stop pulling towards the last angle but keep the joint limits
            float strength = guideLeg ? legSpring : 0f;
            joint.slerpDrive = SetDrive(joint.slerpDrive, strength, guideLeg);
            joint.angularXDrive = SetDrive(joint.angularXDrive, strength, guideLeg);
            joint.angularYZDrive = SetDrive(joint.angularYZDrive, strength, guideLeg);
        }
    }

    //set the turning strength and how much the joint resists rotation
    JointDrive SetDrive(JointDrive drive, float strength, bool guideLeg)
    {
        drive.positionSpring = strength;

        //ease off the hip and knee damping so the leg can fall under its own weight
        if(leg != null)
            drive.positionDamper = guideLeg ? heldLegDamper : releasedLegDamper;

        return drive;
    }

    //stop dragging but keep the limb held for the next adjustment
    public void EndDrag()
    {
        //dont keep pulling towards a distant mouse position after letting go
        if(handJoint != null)
            transform.position = ragdollBone.position + Vector3.ClampMagnitude(transform.position - ragdollBone.position, maxGrabDistance);
    }

    void OnDisable() => Release();

    //limit the spring stretch each physics step
    void FixedUpdate()
    {
        if(handJoint != null)
        {
            Vector3 offset = transform.position - ragdollBone.position;

            //limit the stretch whilst keeping the direction of the pull
            handJoint.connectedAnchor = ragdollBone.position + Vector3.ClampMagnitude(offset, maxGrabDistance);
        }
    }

    public void ResetTarget() => Release();

    //remove the spring and let the limb settle under gravity
    public void Release()
    {
        if(handJoint != null)
        {
            if(leg != null)
            {
                leg.weight = 0f;
                SetDrives(false);
            }
            handJoint.spring = 0f;
            handJoint.damper = 0f;
            Destroy(handJoint);
            handJoint = null;
        }
        //lets the target follow the limb again whilst the limb stays loose
        followBone = true;
    }

    void Awake()
    {
        targetRenderer = GetComponent<Renderer>();
        originalColour = new MaterialPropertyBlock();
        if(targetRenderer != null)
            targetRenderer.GetPropertyBlock(originalColour);
    }

    public void SetSelected(bool selected, Color colour)
    {
        if(targetRenderer == null)
            return;

        var properties = new MaterialPropertyBlock();
        
        targetRenderer.GetPropertyBlock(properties);
        properties.SetColor("_BaseColor", colour);
        properties.SetColor("_Color", colour);
        targetRenderer.SetPropertyBlock(selected ? properties : originalColour);
    }

    void LateUpdate()
    {
        if(followBone && ragdollBone != null)
            transform.position = ragdollBone.position;
    }
}
