using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

// First interaction prototype. Networking will transport these same proposed changes.
public class RoomPrototype : MonoBehaviour
{
    Camera view;
    GameObject selected, preview, marker;
    bool resident;
    string message = "Select furniture, then propose a position on the floor.";
    readonly Color teal = new Color(.12f, .65f, .65f);

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Boot()
    {
        if (SceneManager.GetActiveScene().name == "SharedRoom")
            new GameObject("Room Prototype").AddComponent<RoomPrototype>();
    }

    void Start()
    {
        view = Camera.main;
        if (!view) { view = new GameObject("Prototype Camera").AddComponent<Camera>(); view.tag = "MainCamera"; }
        var floor = GameObject.Find("Floor");
        if (!floor) floor = Box("Floor", Vector3.zero, Vector3.one, new Color(.55f,.58f,.62f));
        floor.transform.position = new Vector3(0,-.1f,0);
        floor.transform.localScale = new Vector3(6,.2f,6);
        Box("Sofa", new Vector3(-1.7f,.45f,1.6f), new Vector3(2,.9f,.85f), teal).tag = "Respawn";
        Box("Table", new Vector3(0,.4f,.2f), new Vector3(1.5f,.8f,.85f), new Color(.72f,.44f,.25f)).tag = "Respawn";
        Box("Toy shelf", new Vector3(2.2f,.7f,1.8f), new Vector3(.7f,1.4f,1.5f), new Color(.85f,.68f,.32f)).tag = "Respawn";
        SetView();
    }

    GameObject Box(string label, Vector3 position, Vector3 scale, Color color)
    {
        var obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.name = label;
        obj.transform.position = position;
        obj.transform.localScale = scale;
        var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
        mat.color = color;
        obj.GetComponent<Renderer>().material = mat;
        return obj;
    }

    void SetView()
    {
        view.transform.position = resident ? new Vector3(0,.9f,-2.7f) : new Vector3(6,7,-7);
        view.transform.LookAt(resident ? new Vector3(0,.7f,1) : Vector3.zero);
    }

    void Update()
    {
        var mouse = Mouse.current;
        if (mouse == null) return;
        var pointer = mouse.position.ReadValue();
        // The panel occupies the left 310 pixels; clicks there belong to its controls.
        if (pointer.x < 310 || !mouse.leftButton.wasPressedThisFrame) return;
        if (!Physics.Raycast(view.ScreenPointToRay(pointer), out var hit)) return;
        if (hit.collider.CompareTag("Respawn"))
        {
            if (preview) { message = "Resolve the current proposal before selecting another object."; return; }
            selected = hit.collider.gameObject;
            message = "Selected " + selected.name + (resident ? ". Add feedback with the button." : ". Click the floor to propose a move.");
        }
        else if (!resident && selected && hit.collider.name == "Floor")
        {
            if (preview) Destroy(preview);
            var half = selected.transform.localScale * .5f;
            var target = new Vector3(Mathf.Clamp(hit.point.x,-3+half.x,3-half.x), selected.transform.position.y, Mathf.Clamp(hit.point.z,-3+half.z,3-half.z));
            preview = Box("Proposed position", target, selected.transform.localScale, Color.cyan);
            // Disable its collider so the resident can still point at the original furniture.
            preview.GetComponent<Collider>().enabled = false;
            message = "Proposal ready. Switch to Resident to accept or reject it.";
        }
    }

    void OnGUI()
    {
        GUILayout.BeginArea(new Rect(15,15,280,Screen.height-30), GUI.skin.box);
        GUILayout.Label("SHARED ROOM / INTERACTION PROTOTYPE");
        GUILayout.Space(8);
        GUILayout.Label(resident ? "ROLE: RESIDENT / child-height viewpoint" : "ROLE: DESIGNER / overview");
        if (GUILayout.Button(resident ? "Switch to Designer" : "Switch to Resident", GUILayout.Height(35))) { resident = !resident; SetView(); }
        GUILayout.Space(12);
        GUILayout.Label("Selected: " + (selected ? selected.name : "none"));
        GUILayout.Label(message);
        GUILayout.Space(12);
        if (resident && selected && GUILayout.Button("Mark: this object needs attention", GUILayout.Height(45)))
        {
            if (marker) Destroy(marker);
            marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.name = "Resident feedback";
            marker.GetComponent<Collider>().enabled = false;
            marker.transform.SetParent(selected.transform, false);
            marker.transform.localPosition = new Vector3(0,.75f,0);
            marker.transform.localScale = Vector3.one * .2f;
            marker.GetComponent<Renderer>().material.color = Color.red;
            message = "Feedback attached to " + selected.name + ". It follows the object when moved.";
        }
        if (resident && preview)
        {
            if (GUILayout.Button("Accept proposed move", GUILayout.Height(35)))
            {
                selected.transform.position = preview.transform.position;
                Destroy(preview);
                message = "Move accepted. Inspect the new arrangement.";
            }
            if (GUILayout.Button("Reject proposed move", GUILayout.Height(35))) { Destroy(preview); message = "Proposal rejected. Original position retained."; }
        }
        GUILayout.Space(15);
        GUILayout.Label("Cyan = proposed furniture position\nRed sphere = resident feedback\n\nThis stage tests the interaction locally. Two-player networking and headset controls are next.");
        GUILayout.EndArea();
    }
}
