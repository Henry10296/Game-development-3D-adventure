/*
using UnityEditor;
using UnityEngine;

public class WayPointWindowManager: EditorWindow
{
    [MenuItem("Window/WayPoint Editor Tools")]

    public static void ShowWindow()
    {
        GetWindow<WayPointWindowManager>("WayPoint Editor Tools");
    }

    public Transform wayPointOrigin;

    private void OnGUI()
    {
        SerializedObject obj = new SerializedObject(this);
        EditorGUILayout.PropertyField(obj.FindProperty("wayPointOrigin"));
        if (wayPointOrigin == null)
        {
            EditorGUILayout.HelpBox("Please assign a Waypoint origin transform", MessageType.Error);
            
        }
        else
        {
            EditorGUILayout.BeginVertical("box");
            CreateButtons();
            EditorGUILayout.EndVertical();
        }
        obj.ApplyModifiedProperties();
    }

    void CreateButtons()
    {
        if (GUILayout.Button("Create WayPoint"))
        {
            CreateWaypoint();
        }
    }

    void CreateWaypoint()
    {
        GameObject waypointObject = new GameObject("Waypoint" + wayPointOrigin.childCount,typeof(WayPoint));
        waypointObject.transform.SetParent(wayPointOrigin,false);
        WayPoint waypoint = waypointObject.GetComponent<WayPoint>();

        if (wayPointOrigin.childCount > 1)
        {
            waypoint.previousWayPoint = wayPointOrigin.GetChild(wayPointOrigin.childCount - 2).GetComponent<WayPoint>();
            waypoint.previousWayPoint.nextWayPoint = waypoint;
            
            waypoint.transform.position = waypoint.previousWayPoint.transform.position;
            waypoint.transform.forward = waypoint.previousWayPoint.transform.forward;
        }
        Selection.activeGameObject = waypoint.gameObject;
    }
}
*/
