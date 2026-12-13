using UnityEngine;
using UnityEngine.EventSystems;

public class BoneSelection : MonoBehaviour
{
    [SerializeField] private InputManager inputManager;
    [SerializeField] private Camera selectionCamera;
    [SerializeField] private GameObject gizmoPrefab;
    [SerializeField] private float selectionDistance = 15f;
    public Color selectedColour = new Color(1f, 0.5f, 0f);
    private ConstraintTargetFollow selectedTarget;
    private GameObject gizmo;
    private GizmoAxis[] gizmoAxes;

    void Start()
    {
        gizmo = Instantiate(gizmoPrefab);
        gizmoAxes = gizmo.GetComponentsInChildren<GizmoAxis>();
        foreach(var axis in gizmoAxes)
            axis.SetInput(inputManager, selectionCamera);
        gizmo.SetActive(false);
    }

    void Update()
    {
        if(!inputManager.SelectPressed())
            return;
        if(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
            return;

        Ray ray = selectionCamera.ScreenPointToRay(inputManager.mousePosition);
        if(gizmo.activeSelf)
            foreach(var axis in gizmoAxes)
                if(axis.GetComponent<Collider>().Raycast(ray, out _, selectionDistance))
                    return;

        ConstraintTargetFollow target = null;
        if(Physics.Raycast(ray, out RaycastHit hit, selectionDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
            target = hit.collider.GetComponent<ConstraintTargetFollow>();
        SelectBone(target);
    }

    void LateUpdate()
    {
        if(selectedTarget != null)
            gizmo.transform.position = selectedTarget.transform.position;
    }

    void SelectBone(ConstraintTargetFollow target)
    {
        if(selectedTarget != null)
            selectedTarget.SetSelected(false, selectedColour);
        selectedTarget = target;
        foreach(var axis in gizmoAxes)
            axis.selectedTarget = target;
        gizmo.SetActive(target != null);
        if(target != null)
        {
            target.SetSelected(true, selectedColour);
            gizmo.transform.position = target.transform.position;
        }
    }

    void OnDisable()
    {
        if(gizmo != null)
            SelectBone(null);
    }

    public void ClearSelection() => SelectBone(null);

    void OnDestroy()
    {
        if(gizmo != null)
            Destroy(gizmo);
    }
}
