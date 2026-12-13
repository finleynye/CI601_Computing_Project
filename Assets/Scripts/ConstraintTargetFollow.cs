using UnityEngine;

public class ConstraintTargetFollow : MonoBehaviour
{
    [SerializeField] private Transform ragdollBone;
    public bool followBone = true;
    [SerializeField] private float spring = 200f, damper = 15f;
    private SpringJoint handJoint;

    private Renderer targetRenderer;
    private MaterialPropertyBlock originalColour;

    public void Grab()
    {
        var body = ragdollBone.GetComponentInParent<Rigidbody>();
        if(body == null)
            return;
        followBone = false;
        if(handJoint != null)
            return;

        Transform bone = ragdollBone;
        for(int i = 0; i < 3 && bone != null; i++, bone = bone.parent)
        {
            var sync = bone.GetComponent<SyncPhysicsObjects>();
            if(sync != null)
                sync.syncAnimation = false;
            var joint = bone.GetComponent<ConfigurableJoint>();
            if(joint != null)
            {
                var drive = joint.slerpDrive;
                drive.positionSpring = 0f;
                joint.slerpDrive = drive;
                drive = joint.angularXDrive;
                drive.positionSpring = 0f;
                joint.angularXDrive = drive;
                drive = joint.angularYZDrive;
                drive.positionSpring = 0f;
                joint.angularYZDrive = drive;
            }
        }

        handJoint = body.gameObject.AddComponent<SpringJoint>();
        handJoint.autoConfigureConnectedAnchor = false;
        handJoint.anchor = body.transform.InverseTransformPoint(ragdollBone.position);
        handJoint.connectedAnchor = ragdollBone.position;
        handJoint.spring = spring;
        handJoint.damper = damper;
        handJoint.minDistance = handJoint.maxDistance = 0f;
    }

    void FixedUpdate()
    {
        if(handJoint != null)
            handJoint.connectedAnchor = transform.position;
    }

    public void ResetTarget() => Release();

    public void Release()
    {
        if(handJoint != null)
        {
            handJoint.spring = 0f;
            handJoint.damper = 0f;
            Destroy(handJoint);
            handJoint = null;
        }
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
