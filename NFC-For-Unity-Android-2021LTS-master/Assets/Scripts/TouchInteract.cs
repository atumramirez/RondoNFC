using UnityEngine;

public class TouchInteract : MonoBehaviour
{
    [Header("Layer Mask for Interactable Objects")]
    public LayerMask interactableLayer; 

    void Update()
    {
        
#if UNITY_EDITOR || UNITY_STANDALONE
        if (Input.GetMouseButtonDown(0))
        {
            CheckTouch(Input.mousePosition);
        }
#elif UNITY_ANDROID 
        if (Input.touchCount > 0 && Input.GetTouch(0).phase == TouchPhase.Began)
        {
            CheckTouch(Input.GetTouch(0).position);
        }
#endif
    }

    void CheckTouch(Vector2 screenPosition)
    {
        Ray ray = Camera.main.ScreenPointToRay(screenPosition);
        if (Physics.Raycast(ray, out RaycastHit hit, 100f, interactableLayer))
        {
            Debug.Log("Touched: " + hit.collider.name);

            CharacterActions actions = hit.collider.GetComponent<CharacterActions>();
            if (actions != null)
            {
                actions.OnTouched();
            }
        }
    }
}
