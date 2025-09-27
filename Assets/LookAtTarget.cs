using Live2D.Cubism.Framework.LookAt;
using UnityEngine;

public class CubismLookTarget : MonoBehaviour, ICubismLookTarget
{
    public Vector3 GetPosition()
    {
        //if (!Input.GetMouseButton(0))
        //{
        //    return Vector3.zero;
        //}

        //var targetPosition = Input.mousePosition;

        //targetPosition = (Camera.main.ScreenToViewportPoint(targetPosition) * 2) - Vector3.one;
        //Debug.Log(targetPosition);
        //return targetPosition;


        var targetPosition = Input.mousePosition;
        //targetPosition.z = 0;
        Ray ray = Camera.main.ScreenPointToRay(targetPosition);
        Plane plane = new Plane(Vector3.forward, Vector3.zero);
        if (plane.Raycast(ray, out float enter))
        {
            Vector3 worldPos = ray.GetPoint(enter);
            //Debug.Log(worldPos);
            return worldPos;
        }
        return Vector3.zero;

    }


    public bool IsActive()
    {
        return true;
    }
}