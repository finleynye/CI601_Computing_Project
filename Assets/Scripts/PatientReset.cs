using UnityEngine;

public class PatientReset : MonoBehaviour
{
    [SerializeField] private BoneSelection boneSelection;
    private Transform[] bones;
    private Vector3[] startPositions;
    private Quaternion[] startRotations;
    private Rigidbody[] rigidbodies;
    private ConfigurableJoint[] joints;
    private JointDrive[] startDrives;
    private JointDrive[] startXDrives, startYZDrives;
    private Quaternion[] startJointRotations;
    private SyncPhysicsObjects[] syncObjects;
    private bool[] startSync;
    private ConstraintTargetFollow[] targets;

    //save the starting pose and joint settings before anything moves
    void Awake()
    {
        bones = GetComponentsInChildren<Transform>(true);
        startPositions = new Vector3[bones.Length];
        startRotations = new Quaternion[bones.Length];

        for(int i = 0; i < bones.Length; i++)
        {
            //save each bone's pose relative to its parent
            startPositions[i] = bones[i].localPosition;
            startRotations[i] = bones[i].localRotation;
        }

        rigidbodies = GetComponentsInChildren<Rigidbody>(true);
        joints = GetComponentsInChildren<ConfigurableJoint>(true);
        startDrives = new JointDrive[joints.Length];
        startXDrives = new JointDrive[joints.Length];
        startYZDrives = new JointDrive[joints.Length];
        startJointRotations = new Quaternion[joints.Length];

        for(int i = 0; i < joints.Length; i++)
        {
            startDrives[i] = joints[i].slerpDrive;
            startXDrives[i] = joints[i].angularXDrive;
            startYZDrives[i] = joints[i].angularYZDrive;
            startJointRotations[i] = joints[i].targetRotation;
        }

        syncObjects = GetComponentsInChildren<SyncPhysicsObjects>(true);
        startSync = new bool[syncObjects.Length];

        for(int i = 0; i < syncObjects.Length; i++)
            startSync[i] = syncObjects[i].syncAnimation;

        targets = GetComponentsInChildren<ConstraintTargetFollow>(true);
    }

    //release the limb, restore the pose and clear movement and spin
    public void ResetPatient()
    {
        //release the limb before moving the patient back
        boneSelection.ClearSelection();

        foreach(var target in targets)
            target.ResetTarget();

        for(int i = 0; i < bones.Length; i++)
        {
            bones[i].localPosition = startPositions[i];
            bones[i].localRotation = startRotations[i];
        }

        foreach(var body in rigidbodies)
        {
            body.position = body.transform.position;
            body.rotation = body.transform.rotation;
            if(!body.isKinematic)
            {
                //reset the movement and spin as well as the pose
                body.linearVelocity = Vector3.zero;
                body.angularVelocity = Vector3.zero;
                body.WakeUp();
            }
        }

        for(int i = 0; i < joints.Length; i++)
        {
            //puts back the drives and target rotations from before grabbing the limb
            joints[i].slerpDrive = startDrives[i];
            joints[i].angularXDrive = startXDrives[i];
            joints[i].angularYZDrive = startYZDrives[i];
            joints[i].targetRotation = startJointRotations[i];
        }

        //restore which bones follow the animation
        for(int i = 0; i < syncObjects.Length; i++)
            syncObjects[i].syncAnimation = startSync[i];

        Physics.SyncTransforms();
    }
}
