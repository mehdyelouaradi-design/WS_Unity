using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif


[RequireComponent(typeof(Camera))]
public class CameraZoomPan : MonoBehaviour
{
    public enum PanButton { Left = 0, Right = 1, Middle = 2 }

    [Header("Zoom")]
    [Tooltip("FOV minimum (zoom maximum). Le FOV de départ est celui de la caméra.")]
    public float minFov = 10f;
    [Tooltip("Force d'un cran de molette (0 à 1 sur toute la course du zoom).")]
    public float zoomStep = 0.15f;
    [Tooltip("Douceur du zoom (plus grand = plus lent).")]
    public float zoomSmoothTime = 0.12f;

    [Header("Déplacement (quand zoomé)")]
    public PanButton panButton = PanButton.Right;
    [Tooltip("Hauteur (Y) du sol du niveau.")]
    public float groundHeight = 0f;
    [Tooltip("Limites X/Z (monde) que le centre de la vue peut atteindre.")]
    public Vector2 minXZ = new Vector2(-50f, -50f);
    public Vector2 maxXZ = new Vector2(50f, 50f);

    Camera cam;
    Plane ground;
    float startFov;
    Vector3 offset;          // décalage caméra -> point regardé
    Vector3 initialFocus;    // point regardé au départ
    Vector3 focus;           // point regardé actuellement

    float zoom;              // 0 = vue de départ, 1 = zoom max
    float targetZoom;
    float zoomVelocity;

    bool dragging;
    Vector3 grabPoint;

    void Awake()
    {
        cam = GetComponent<Camera>();
        startFov = cam.fieldOfView;
        ground = new Plane(Vector3.up, new Vector3(0f, groundHeight, 0f));

        // Point du sol vers lequel regarde la caméra au départ
        Ray ray = new Ray(transform.position, transform.forward);
        if (ground.Raycast(ray, out float dist))
            initialFocus = ray.GetPoint(dist);
        else
        {
            Debug.LogWarning("CameraZoomPan : la caméra ne regarde pas le sol, vérifie 'Ground Height'.");
            initialFocus = transform.position + transform.forward * 50f;
        }

        focus = initialFocus;
        offset = transform.position - focus;
    }

    void LateUpdate()
    {
        // --- Zoom ---
        float scroll = GetScroll();
        if (Mathf.Abs(scroll) > 0.001f)
            targetZoom = Mathf.Clamp01(targetZoom + scroll * zoomStep);

        float previous = zoom;
        zoom = Mathf.SmoothDamp(zoom, targetZoom, ref zoomVelocity, zoomSmoothTime);
        if (Mathf.Abs(zoom - targetZoom) < 0.0005f) zoom = targetZoom;

        // En dézoomant, on ramène progressivement le centre vers la vue de départ
        if (zoom < previous && previous > 0f)
            focus = initialFocus + (focus - initialFocus) * (zoom / previous);

        cam.fieldOfView = Mathf.Lerp(startFov, minFov, zoom);
        transform.position = focus + offset;

        // --- Déplacement ---
        HandlePan();
        transform.position = focus + offset;
    }

    void HandlePan()
    {
        // Pas de déplacement possible sur la vue de départ
        if (zoom <= 0.01f) { dragging = false; return; }

        if (PanPressed() && TryGetGroundPoint(MousePosition(), out grabPoint))
            dragging = true;

        if (dragging && PanHeld())
        {
            if (TryGetGroundPoint(MousePosition(), out Vector3 current))
            {
                // Le point saisi reste "collé" sous la souris
                focus += grabPoint - current;
                focus.x = Mathf.Clamp(focus.x, minXZ.x, maxXZ.x);
                focus.z = Mathf.Clamp(focus.z, minXZ.y, maxXZ.y);
            }
        }
        else
        {
            dragging = false;
        }
    }

    bool TryGetGroundPoint(Vector2 screenPos, out Vector3 point)
    {
        Ray ray = cam.ScreenPointToRay(screenPos);
        if (ground.Raycast(ray, out float d))
        {
            point = ray.GetPoint(d);
            return true;
        }
        point = Vector3.zero;
        return false;
    }

    // ---------- Entrées (compatible ancien Input et nouveau Input System) ----------

    float GetScroll()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.scroll.ReadValue().y / 120f : 0f;
#else
        return Input.mouseScrollDelta.y;
#endif
    }

    Vector2 MousePosition()
    {
#if ENABLE_INPUT_SYSTEM
        return Mouse.current != null ? Mouse.current.position.ReadValue() : Vector2.zero;
#else
        return Input.mousePosition;
#endif
    }

    bool PanPressed()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return false;
        return GetButton(Mouse.current).wasPressedThisFrame;
#else
        return Input.GetMouseButtonDown((int)panButton);
#endif
    }

    bool PanHeld()
    {
#if ENABLE_INPUT_SYSTEM
        if (Mouse.current == null) return false;
        return GetButton(Mouse.current).isPressed;
#else
        return Input.GetMouseButton((int)panButton);
#endif
    }

#if ENABLE_INPUT_SYSTEM
    UnityEngine.InputSystem.Controls.ButtonControl GetButton(Mouse m)
    {
        switch (panButton)
        {
            case PanButton.Left: return m.leftButton;
            case PanButton.Middle: return m.middleButton;
            default: return m.rightButton;
        }
    }
#endif

    // Rectangle des limites visible dans la vue Scene
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Vector3 c = new Vector3((minXZ.x + maxXZ.x) * 0.5f, groundHeight, (minXZ.y + maxXZ.y) * 0.5f);
        Vector3 s = new Vector3(maxXZ.x - minXZ.x, 0.1f, maxXZ.y - minXZ.y);
        Gizmos.DrawWireCube(c, s);
    }
}