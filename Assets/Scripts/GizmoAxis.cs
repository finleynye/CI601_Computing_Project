using UnityEngine;
using UnityEngine.EventSystems;

public class GizmoAxis : MonoBehaviour
{
    [HideInInspector] public ConstraintTargetFollow selectedTarget;
    private InputManager inputManager;
    private Camera selectionCamera;
    private bool isDragging;
    private Plane dragPlane;
    private Vector3 mouseStart, targetStart;

    public void SetInput(InputManager input, Camera camera)
    {
        inputManager = input;
        selectionCamera = camera;
    }

    void Update()
    {
        if(selectedTarget == null)
            return;

        Ray ray = selectionCamera.ScreenPointToRay(inputManager.mousePosition);
        Vector3 axis = transform.up;
        if(inputManager.SelectPressed() &&
            (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()) &&
            GetComponent<Collider>().Raycast(ray, out _, 15f))
        {
            Vector3 normal = Vector3.ProjectOnPlane(selectionCamera.transform.forward, axis);
            if(normal.sqrMagnitude < 0.001f)
                return;
            dragPlane = new Plane(normal.normalized, selectedTarget.transform.position);
            if(dragPlane.Raycast(ray, out float distance))
            {
                mouseStart = ray.GetPoint(distance);
                targetStart = selectedTarget.transform.position;
                isDragging = true;
                selectedTarget.Grab();
            }
        }

        if(!inputManager.isSelecting)
            isDragging = false;
        if(isDragging && dragPlane.Raycast(ray, out float dragDistance))
            selectedTarget.transform.position = targetStart + axis * Vector3.Dot(ray.GetPoint(dragDistance) - mouseStart, axis);
    }

    void OnDisable()
    {
        isDragging = false;
    }
}
