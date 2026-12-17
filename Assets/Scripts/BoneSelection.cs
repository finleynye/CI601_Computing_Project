using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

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
    private GizmoAxis.Drag drag;
    private bool dragging, pending;
    private Vector2 pressPosition;

    void Start()
    {
        gizmo = Instantiate(gizmoPrefab);
        gizmoAxes = gizmo.GetComponentsInChildren<GizmoAxis>();
        gizmo.SetActive(false);
    }

    //tell a click, a drag and a mouse release apart
    void Update()
    {
        if(Keyboard.current != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            ClearSelection();
            return;
        }

        if(inputManager.SelectPressed())
        {
            if(EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                return;
            pressPosition = inputManager.mousePosition;
            BeginDrag(selectionCamera.ScreenPointToRay(pressPosition));
        }

        if(!inputManager.isSelecting)
        {
            //keep the limb held whilst switching arrows
            if(dragging && selectedTarget != null)
                selectedTarget.EndDrag();
            dragging = pending = false;
            return;
        }

        if(selectedTarget == null || (!pending && !dragging))
            return;

        //compare squared distances so it takes 3 pixels to start dragging
        if(pending && (inputManager.mousePosition - pressPosition).sqrMagnitude < 9f)
            return;

        Ray ray = selectionCamera.ScreenPointToRay(inputManager.mousePosition);
        if(drag.TryPosition(ray, out Vector3 position))
        {
            if(pending)
            {
                selectedTarget.Grab();
                dragging = true;
                pending = false;
            }
            selectedTarget.transform.position = position;
        }
    }

    //pick the centre, an arrow or a new limb
    void BeginDrag(Ray ray)
    {
        dragging = pending = false;
        GizmoAxis arrow = null;
        if(selectedTarget != null)
        {
            //give the centre handle priority where the arrows overlap
            if(!selectedTarget.GetComponent<Collider>().Raycast(ray, out _, selectionDistance))
            {
                float nearest = selectionDistance;
                foreach(var axis in gizmoAxes)
                {
                    if(axis.GetComponent<Collider>().Raycast(ray, out RaycastHit hit, nearest))
                    {
                        nearest = hit.distance;
                        arrow = axis;
                    }
                }
            }
            else
            {
                pending = drag.Begin(ray, selectionCamera.transform.forward, selectedTarget.transform.position, null);
                return;
            }
        }

        if(arrow == null)
        {
            ConstraintTargetFollow target = null;
            //the ankle handle can sit inside the lower leg collider
            float closest = selectionDistance;
            foreach(var hit in Physics.RaycastAll(ray, selectionDistance, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Collide))
            {
                //pick the closest handle even if the ray hits the shin first
                if(hit.distance < closest && hit.collider.TryGetComponent(out ConstraintTargetFollow handle))
                {
                    target = handle;
                    closest = hit.distance;
                }
            }
            SelectBone(target);
        }

        if(selectedTarget != null)
            pending = drag.Begin(ray, selectionCamera.transform.forward, selectedTarget.transform.position, arrow);
    }

    void LateUpdate()
    {
        if(selectedTarget != null)
            gizmo.transform.position = selectedTarget.transform.position;
    }

    //release the previous limb when the selection changes
    void SelectBone(ConstraintTargetFollow target)
    {
        if(selectedTarget != null && selectedTarget != target)
        {
            selectedTarget.Release();
            selectedTarget.SetSelected(false, selectedColour);
        }
        selectedTarget = target;
        gizmo.SetActive(target != null);
        if(target != null)
        {
            target.SetSelected(true, selectedColour);
            gizmo.transform.position = target.transform.position;
        }
    }

    void OnDisable() => ClearSelection();

    public void ClearSelection()
    {
        pending = dragging = false;
        if(gizmo != null)
            SelectBone(null);
    }

    void OnDestroy()
    {
        if(gizmo != null)
            Destroy(gizmo);
    }
}
