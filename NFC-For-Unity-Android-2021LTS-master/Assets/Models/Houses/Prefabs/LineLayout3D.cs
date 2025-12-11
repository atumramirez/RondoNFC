using UnityEngine;

[ExecuteAlways] 
public class LineLayout3D : MonoBehaviour
{
    public Vector3 startPosition = Vector3.zero;
    public Vector3 direction = Vector3.right;
    public float spacing = 1f;

    void Update()
    {
        ArrangeChildren();
    }

    void ArrangeChildren()
    {
        int index = 0;
        foreach (Transform child in transform)
        {
            child.localPosition = startPosition + direction.normalized * spacing * index;
            index++;
        }
    }
}