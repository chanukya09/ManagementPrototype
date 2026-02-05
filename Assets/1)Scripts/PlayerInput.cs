using UnityEngine;

public class PlayerInput : MonoBehaviour
{
  
    // Update is called once per frame
    void Update()
    {   
        if (!Input.GetMouseButtonDown(0)) return;
        if (Physics.Raycast(Camera.main.ScreenPointToRay(Input.mousePosition), out RaycastHit hitInfo))
        {   
            if (hitInfo.collider.TryGetComponent<IMouseClick>(out IMouseClick mouseClick))
            {
                mouseClick.OnMouseClick();
            }
        }
    }
}
