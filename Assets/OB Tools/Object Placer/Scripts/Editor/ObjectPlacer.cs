/*
 * OB's Object Placer V2
 * Created by Omar Balfaqih
 * https://obalfaqih.com
 * 
 */
#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEditor.Timeline;
using UnityEngine.Timeline;
using System.Collections;
using System.Collections.Generic;
using UnityEditorInternal;

public class ObjectPlacer : EditorWindow
{
    private Vector3 currentPos;
    private GameObject obj;
    private Object selectedObject;
    private ObjectPlacerGizmos opg;
    private Animator selectedAnimator = null;
    private bool isMoving = false;

    private bool lookUp = true;

    private bool useBoundaryOffset = true;

    private bool useDragToScale = false;
    private Vector3 scaleDragValue;

    private bool useMultipleDuplicate = false;
    private bool currentlyDuplicating = false;
    private GameObject lastDuplicatedObject;

    private bool offsetY = false;
    private bool useOffset;
    private Vector3 offset;
    readonly string[] offsetModes = { "Local", "World" };
    int selectedOffsetMode = 0;

    private bool useBetaFeatures = false;
    private bool gizmoSettings = false;
    private Color gizmoColor = new Color(0.3820755f, 0.3820755f, 1, 0.35f);
    private Vector3 gizmoSize = new Vector3(0.8f, 1f, 0.8f);

    // Scale drag
    private Vector2 initMousePos, currentMousePos;
    private Vector3 initScale;
    private bool clicked = false;

    readonly string[] modes = { "Scene", "Timeline (Clip)" };
    private int selectedMode = 0;

    [MenuItem ("Window/OB Tools/Object Placer &p", false, 0)]

    public static void ShowWindow()
    {
        EditorWindow.GetWindow(typeof(ObjectPlacer), false, "Object Placer");
    }

    void CheckGizmo()
    {
        selectedAnimator = null;
        if (opg == null)
            opg = FindObjectOfType<ObjectPlacerGizmos>();
        if (opg == null)
        {
            obj = new GameObject("Gizmos Drawer");
            obj.AddComponent<ObjectPlacerGizmos>();
            opg = obj.GetComponent<ObjectPlacerGizmos>();
        }
        if (opg == null)
            opg = FindObjectOfType<ObjectPlacerGizmos>();

        SceneVisibilityManager sm;
        if (SceneVisibilityManager.instance != null)
        {
            sm = SceneVisibilityManager.instance;
        }
        else
        {
            sm = new SceneVisibilityManager();
        }

        sm.DisablePicking(opg.gameObject, true);
        if(Selection.activeGameObject)
            opg.DrawPlacer(Selection.activeGameObject, Vector3.zero, gizmoSize, false, scaleDragValue);
    }

    void OnGUI()
    {
        EditorGUI.BeginDisabledGroup(!Selection.activeObject);
        if (!isMoving)
        {
            if (GUILayout.Button("Place Object", GUILayout.Height(35)))
            {
                currentlyDuplicating = false;
                clicked = false;
                PlaceObject();
            }
        }
        else
        {
            if (GUILayout.Button("Cancel (Place Object)", GUILayout.Height(35)))
            {
                CancelOps();
            }
        }
        EditorGUI.EndDisabledGroup();
        EditorGUI.BeginDisabledGroup(!Selection.activeGameObject);
        if (!currentlyDuplicating)
        {
            if (GUILayout.Button("Duplicate GameObject", GUILayout.Height(35)))
            {
                clicked = false;
                if (Selection.activeGameObject)
                {
                    DuplicateGameObject();
                }
                else
                {
                    Debug.Log("Duplicating is only for non animation clip GameObjects");
                }
            }
        }
        else
        {
            if (GUILayout.Button("Cancel (Duplicate GameObject)", GUILayout.Height(35)))
            {
                CancelOps();
            }
        }
        EditorGUI.EndDisabledGroup();

        if (Selection.activeGameObject)
            selectedMode = 0;
        else if (Selection.activeObject)
        {
            selectedMode = 1;
            useDragToScale = false;
            currentlyDuplicating = false;
            useMultipleDuplicate = false;
        }
        GUILayout.Label("Placement Settings:");
        lookUp = GUILayout.Toggle(lookUp, "Look Up");
        useBoundaryOffset = GUILayout.Toggle(useBoundaryOffset, "Boundary Offset");
        useOffset = GUILayout.Toggle(useOffset, "Offset");
        if (useOffset)
        {
            offset.x = EditorGUILayout.FloatField("X", offset.x);
            offset.y = EditorGUILayout.FloatField("Y", offset.y);
            offset.z = EditorGUILayout.FloatField("Z", offset.z);
            if (selectedMode == 0)
                selectedOffsetMode = GUILayout.SelectionGrid(selectedOffsetMode, offsetModes, 1);
        }

        GUILayout.Space(20);
        GUILayout.Label("Other Settings:");
        useBetaFeatures = GUILayout.Toggle(useBetaFeatures, "Show Beta Features (GameObjects only)");
        if (useBetaFeatures)
        {
            useDragToScale = GUILayout.Toggle(useDragToScale, "  Drag to Scale (Beta)");
            useMultipleDuplicate = GUILayout.Toggle(useMultipleDuplicate, "  Repetitive Duplication (Beta)");
            GUILayout.Space(10);
        }
        else
        {
            useDragToScale = false;
            useMultipleDuplicate = false;
        }
        gizmoSettings = GUILayout.Toggle(gizmoSettings, "Show Gizmo Settings");
        if (gizmoSettings)
        {
            GUILayout.Label("Gizmo Settings:");
            gizmoColor = EditorGUILayout.ColorField(gizmoColor);
            GUILayout.Label("Size:");
            gizmoSize.x = EditorGUILayout.FloatField("X", gizmoSize.x);
            gizmoSize.y = EditorGUILayout.FloatField("Y", gizmoSize.y);
            gizmoSize.z = EditorGUILayout.FloatField("Z", gizmoSize.z);
            if (GUILayout.Button("Reset Gizmo Settings", GUILayout.Height(25)))
            {
                gizmoColor = new Color(0.3820755f, 0.3820755f, 1, 0.35f);
                gizmoSize = new Vector3(0.8f, 1f, 0.8f);
            }
        }

        if (opg)
        {
            opg.lookUp = lookUp;
            opg.color = gizmoColor;
        }
    }

    void DuplicateGameObject()
    {
        currentlyDuplicating = true;
        PlaceObject();
    }

    void PlaceObject()
    {
        if (Selection.activeObject)
        {
            isMoving = true;
            if (useDragToScale)
            {
                scaleDragValue = Selection.activeTransform.localScale;
            }
        }
        else
        {
            isMoving = false;
            Debug.Log("Select a gameobject or a clip to move.");
            return;
        }
        CheckGizmo();
        if (isMoving && opg && TimelineEditor.selectedClip != null)
        {
            var anim = TimelineEditor.inspectedDirector.GetGenericBinding(TimelineEditor.selectedClip.parentTrack);
            if (anim && anim is Animator)
            {
                selectedAnimator = (Animator)anim;
                opg.UpdateMesh(selectedAnimator.gameObject);
            }
        }
    }

    void OnEnable()
    {
        SceneView.duringSceneGui += SceneGUI;
        CheckGizmo();
    }

    private void OnDisable()
    {
        if(opg)
            opg.isDrawing = false;
        isMoving = false;
        if(obj)
            DestroyImmediate(obj);
    }

    private void CancelOps()
    {
        isMoving = false;
        opg.isDrawing = false;
        selectedObject = null;
        currentlyDuplicating = false;
    }

    void SceneGUI(SceneView sceneView)
    {
        Event cur = Event.current;
        if(cur.keyCode == KeyCode.Escape)
        {
            CancelOps();
        }
        if (isMoving)
        {
            HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Passive));
            if (cur.type == EventType.MouseUp && cur.button == 0)
            {
                clicked = false;
                isMoving = false;
                opg.StopDrawing();
                initMousePos = Vector2.zero;
                currentMousePos = Vector2.zero;
                initScale = Vector3.one;

                if (Selection.activeGameObject && useDragToScale)
                {
                    Undo.RecordObject(Selection.activeGameObject.transform, "Object Placer: Drag to scale");
                    Selection.activeGameObject.transform.localScale = scaleDragValue;
                }

                if (useMultipleDuplicate && currentlyDuplicating)
                {
                    DuplicateGameObject();
                }
                else
                {
                    currentlyDuplicating = false;
                }
            }
            if (cur.type == EventType.MouseDrag && cur.button == 0)
            {
                currentMousePos = cur.mousePosition;
                Vector2 _mouseDelta = initMousePos - currentMousePos;
                _mouseDelta.x *= -1;
                
                float norm = (_mouseDelta.x + _mouseDelta.y) / 100;

                if (Selection.activeGameObject && useDragToScale)
                {
                    scaleDragValue = initScale + initScale * norm;
                }
            }

            if (cur.type == EventType.MouseDown && cur.button == 0 && cur.clickCount == 1)
            {
                clicked = true;

                if (currentlyDuplicating)
                {
                    lastDuplicatedObject = Instantiate(Selection.activeGameObject) as GameObject;
                    // Removing (Clone) suffix at the end of duplicated objects
                    lastDuplicatedObject.name = lastDuplicatedObject.name.Replace("(Clone)", "");
                    Undo.RegisterCreatedObjectUndo(lastDuplicatedObject, "Object Placer: Duplicating Object");
                    Selection.activeGameObject = lastDuplicatedObject;
                }

                if (Selection.activeObject)
                    selectedObject = Selection.activeObject;

                if (Selection.activeGameObject || selectedMode == 1)
                {
                    GameObject tmp_selection = Selection.activeGameObject;
                    if(tmp_selection && tmp_selection.transform)
                        initScale = tmp_selection.transform.localScale;
                    initMousePos = cur.mousePosition;

                    var mousePos = HandleUtility.GUIPointToScreenPixelCoordinate(cur.mousePosition);
                    Ray ray = sceneView.camera.ScreenPointToRay(mousePos);
                    RaycastHit hit;

                    if (Physics.Raycast(ray, out hit, Mathf.Infinity))
                    {
                        if (tmp_selection == hit.transform.gameObject)
                            return;

                        switch (selectedMode)
                        {
                            case 0:
                                SetGameObjectTransform(tmp_selection, hit);
                                break;

                            case 1:
                                SetClipOffset(hit.point, hit.normal, hit);
                                break;
                        }
                    }
                }
            }
            
            if (Selection.activeGameObject || selectedMode == 1)
            {
                GameObject tmp_selection = Selection.activeGameObject;
                var mousePos = HandleUtility.GUIPointToScreenPixelCoordinate(cur.mousePosition);

                Ray ray = sceneView.camera.ScreenPointToRay(mousePos);
                RaycastHit hit;

                if (Physics.Raycast(ray, out hit, Mathf.Infinity))
                {
                    if (opg && isMoving)
                    {
                        opg.transform.rotation = Quaternion.identity;
                        if (lookUp)
                        {
                            opg.transform.rotation *= Quaternion.FromToRotation(opg.transform.up, hit.normal);
                        }
                        Vector3 _tmpPos = hit.point;
                        if(selectedAnimator && selectedAnimator.gameObject)
                        {
                            _tmpPos = GetTransform(selectedAnimator.gameObject, hit).position;
                        }
                        else
                        {
                            _tmpPos = GetTransform(tmp_selection, hit).position;
                        }
                        
                        opg.DrawPlacer(selectedAnimator?.gameObject, _tmpPos, gizmoSize, true, scaleDragValue, useDragToScale, clicked);
                    }
                }
            }
            else
            {
                if (opg)
                {
                    opg.isDrawing = false;
                    isMoving = false;
                }
            }
        }
    }

    public void SetGameObjectTransform(GameObject tmp_selection, RaycastHit hit)
    {
        if(!currentlyDuplicating)
            Undo.RecordObject(tmp_selection.transform, "Object Placer: Adjusting Transform");

        Transform tmp_transform = GetTransform(tmp_selection, hit);
        tmp_selection.transform.position = tmp_transform.position;
        tmp_selection.transform.rotation = tmp_transform.rotation;

        HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Keyboard));
    }

    Transform GetTransform(GameObject tmp_selection, RaycastHit hit)
    {
        Transform transformDetails = opg.transform;
        if (clicked && selectedMode == 0)
            return transformDetails;

        Bounds _bounds = new Bounds();
        Quaternion oldRot = transformDetails.rotation;
        transformDetails.rotation = Quaternion.identity;
        if (tmp_selection.GetComponent<MeshRenderer>())
        {
            _bounds = tmp_selection.GetComponent<MeshRenderer>().bounds;
        }
        if (lookUp)
        {
            transformDetails.rotation *= Quaternion.FromToRotation(transformDetails.up, hit.normal);
        }
        else
        {
            transformDetails.rotation = oldRot;
        }

        Vector3 _offset = Vector3.zero;
        if (useOffset)
        {
            _offset = offset;
            if (selectedOffsetMode == 0)
            {
                // Local offset
                _offset = tmp_selection.transform.TransformDirection(offset);
            }
        }

        if (tmp_selection.GetComponent<MeshFilter>())
        {
            Vector3 _boundsOffset = Vector3.zero;

            if (lookUp)
            {
                _boundsOffset.y = (_bounds.extents.y + (tmp_selection.transform.position.y - _bounds.center.y));
                if (!useBoundaryOffset)
                    _boundsOffset = Vector3.zero;
                transformDetails.position = hit.point + tmp_selection.transform.TransformDirection(_boundsOffset) + _offset;
            }
            else
            {
                _bounds = tmp_selection.GetComponent<MeshRenderer>().bounds;

                _boundsOffset.x = (_bounds.extents.x + (tmp_selection.transform.position.x - _bounds.center.x)) * hit.normal.x;
                _boundsOffset.y = (_bounds.extents.y + (tmp_selection.transform.position.y - _bounds.center.y)) * hit.normal.y;
                _boundsOffset.z = (_bounds.extents.z + (tmp_selection.transform.position.z - _bounds.center.z)) * hit.normal.z;

                if (!useBoundaryOffset)
                    _boundsOffset = Vector3.zero;

                transformDetails.position = hit.point + _boundsOffset + _offset;
            }
        }
        else
        {
            transformDetails.position = hit.point + _offset;
        }

        return transformDetails;
    }

    public void SetClipOffset(Vector3 _position, Vector3 _normal, RaycastHit hit)
    {
        var obj = Selection.activeObject;
        if (obj != null)
        {
            if(TimelineEditor.selectedClip != null)
            {
                var clip = TimelineEditor.selectedClip;
                if (clip != null)
                {
                    var anim = TimelineEditor.inspectedDirector.GetGenericBinding(clip.parentTrack);
                    if (anim && anim is Animator)
                        selectedAnimator = (Animator)anim;
                    else
                        selectedAnimator = null;

                    if (selectedAnimator)
                        _position = GetTransform(selectedAnimator.gameObject, hit).position;
                    AnimationPlayableAsset animationPlayableAsset = clip.asset as AnimationPlayableAsset;
                    animationPlayableAsset.position = new Vector3(0, 0, 0);
                    var view = SceneView.lastActiveSceneView;
                    if (view != null)
                    {
                        Undo.RecordObject(animationPlayableAsset, "Object Placer: Adjusting Clip Offset");
                        if (lookUp)
                        {
                            animationPlayableAsset.rotation = Quaternion.identity;
                            animationPlayableAsset.rotation *= Quaternion.FromToRotation(Vector3.up, _normal);
                        }
                        if (useOffset)
                            animationPlayableAsset.position = _position + offset;
                        else
                            animationPlayableAsset.position = _position;
                    }
                }
                else
                {
                    Debug.Log("Select a clip please.");
                }
            }
            else
            {
                Debug.Log("Select a clip please.");
            }
        }
        else
        {
            Debug.Log("Select a clip please.");
        }
        HandleUtility.AddDefaultControl(GUIUtility.GetControlID(FocusType.Keyboard));
        TimelineEditor.Refresh(RefreshReason.ContentsModified);
        opg.isDrawing = false;
        isMoving = false;
    }
}
#endif