/*
 * OB's Object Placer V2
 * Created by Omar Balfaqih
 * https://obalfaqih.com
 * 
 */
 #if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

[ExecuteInEditMode]
public class ObjectPlacerGizmos : MonoBehaviour
{
    [HideInInspector]
    public bool isDrawing;
    private Vector3 _position, _size;
    [HideInInspector]
    public Quaternion _rotation;
    [HideInInspector]
    public bool lookUp;
    [HideInInspector]
    public Color color;
    [HideInInspector]
    public GameObject currentGameObject, lastGameObject;
    private Mesh currentMesh;
    private CombineInstance[] combine;

    public void DrawPlacer(Object cur, Vector3 pos, Vector3 size, bool _draw = true, Vector3? _dragScale = null, bool useDragToScale = false, bool _clicked = false)
    {
        lastGameObject = currentGameObject;
        _position = pos;
        _size = size;
        isDrawing = _draw;

        if (cur is GameObject)
            currentGameObject = (GameObject)cur;

        if (_dragScale != null && useDragToScale)
        {
            Vector3 dragScale = (Vector3)_dragScale;
            if (currentGameObject && currentGameObject.transform.parent)
            {
                dragScale.x *= currentGameObject.transform.parent.localScale.x;
                dragScale.y *= currentGameObject.transform.parent.localScale.y;
                dragScale.z *= currentGameObject.transform.parent.localScale.z;
            }
            transform.localScale = dragScale;
        }
        else
        {
            if(currentGameObject && currentGameObject.transform.parent)
            {
                Vector3 parentScale = currentGameObject.transform.localScale;
                parentScale.x *= currentGameObject.transform.parent.localScale.x;
                parentScale.y *= currentGameObject.transform.parent.localScale.y;
                parentScale.z *= currentGameObject.transform.parent.localScale.z;

                transform.localScale = parentScale;
            }
        }

        if (currentGameObject && currentGameObject != lastGameObject)
            UpdateMesh();

        if (combine != null && combine.Length > 0)
        {
            int i = 0;
            while (i < combine.Length)
            {
                combine[i].transform = transform.localToWorldMatrix;
                i++;
            }
            currentMesh = new Mesh();
            currentMesh.CombineMeshes(combine);
        }
    }

    public void UpdateMesh(GameObject go = null)
    {
        if (go != null)
            currentGameObject = go;
        combine = null;
        if (!currentGameObject)
            return;

        if (currentGameObject.GetComponent<MeshFilter>())
        {
            currentMesh = currentGameObject.GetComponent<MeshFilter>().sharedMesh;
        }
        else if (currentGameObject && currentGameObject.GetComponent<SkinnedMeshRenderer>())
        {
            currentMesh = currentGameObject.GetComponent<SkinnedMeshRenderer>().sharedMesh;
        }
        else
        {
            MeshFilter[] meshes = currentGameObject.GetComponentsInChildren<MeshFilter>();
            if (meshes.Length > 0)
            {
                combine = new CombineInstance[meshes.Length];
                int i = 0;
                while (i < meshes.Length)
                {
                    combine[i].mesh = meshes[i].sharedMesh;
                    combine[i].transform = transform.localToWorldMatrix;
                    i++;
                }
                currentMesh = new Mesh();
                currentMesh.CombineMeshes(combine);
            }
            else
            {
                SkinnedMeshRenderer[] smeshes = currentGameObject.GetComponentsInChildren<SkinnedMeshRenderer>();
                if (smeshes.Length > 0)
                {
                    combine = new CombineInstance[smeshes.Length];
                    int i = 0;
                    while (i < smeshes.Length)
                    {
                        combine[i].mesh = smeshes[i].sharedMesh;
                        combine[i].transform = transform.localToWorldMatrix;
                        i++;
                    }
                    currentMesh = new Mesh();
                    currentMesh.CombineMeshes(combine);
                }
                else
                {
                    currentMesh = null;
                }
            }
        }
    }

    public void UpdatePlacer(Vector3 pos)
    {
        _position = pos;
        transform.position = _position;
    }

    private void OnDrawGizmos()
    {
        if (isDrawing && currentGameObject)
        {
            Handles.Label(transform.position, "(Esc) to cancel");
            Color tmp = Gizmos.color;
            Gizmos.color = color;

            GL.PushMatrix();
            if(currentMesh && (combine == null || combine.Length == 0))
                Gizmos.matrix = transform.localToWorldMatrix;
            if (currentMesh && currentGameObject)
            {
                Gizmos.DrawMesh(currentMesh, transform.TransformDirection(Vector3.zero), Quaternion.identity, Vector3.one);
                transform.localScale = currentGameObject.transform.localScale;
                Gizmos.matrix = transform.localToWorldMatrix;
            }
            else
            {
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawCube(Vector3.zero, _size);
            }
            GL.PopMatrix();

            Gizmos.color = tmp;
        }
    }

    public void StopDrawing()
    {
        isDrawing = false;
        currentGameObject = null;
        lastGameObject = null;
    }
}
#endif