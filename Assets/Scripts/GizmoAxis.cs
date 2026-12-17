using UnityEngine;

public class GizmoAxis : MonoBehaviour
{
    public struct Drag
    {
        private Plane dragPlane;
        private Vector3 mouseStart, targetStart, axis;

        //set the drag plane and remember where the mouse and handle started
        public bool Begin(Ray ray, Vector3 cameraForward, Vector3 position, GizmoAxis arrow)
        {
            //the centre handle moves freely across the camera plane
            axis = arrow == null ? Vector3.zero : arrow.transform.up;
            //keep the arrow in the plane as it turns towards the camera
            Vector3 normal = arrow == null ? cameraForward : Vector3.ProjectOnPlane(cameraForward, axis);

            //skip the drag if looking almost straight down the arrow
            if(normal.sqrMagnitude < 0.001f)
                return false;

            dragPlane = new Plane(normal.normalized, position);
            //the hit gives us the depth missing from the mouse position
            if(!dragPlane.Raycast(ray, out float distance))
                return false;

            //save both positions so grabbing the end of the arrow doesnt snap the centre to the mouse
            mouseStart = ray.GetPoint(distance);
            targetStart = position;
            return true;
        }

        //turn the ray hit into movement along the arrow or across the plane
        public bool TryPosition(Ray ray, out Vector3 position)
        {
            position = targetStart;
            if(!dragPlane.Raycast(ray, out float distance))
                return false;

            Vector3 movement = ray.GetPoint(distance) - mouseStart;
            //dot gives the signed distance, multiplying by the axis gives the movement vector
            if(axis != Vector3.zero)
                movement = axis * Vector3.Dot(movement, axis);
            position += movement;
            return true;
        }
    }
}
