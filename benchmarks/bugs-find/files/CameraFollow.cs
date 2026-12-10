using System.Collections;
using UnityEngine;

/// <summary>Follows a target smoothly from behind, after the target has moved this frame, and can shake.</summary>
public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private Vector3 offset = new Vector3(0f, 4f, -8f);
    [SerializeField] private float followSharpness = 8f;
    [SerializeField] private GameObject hitFlashPrefab;

    private Camera _camera;
    private Coroutine _shake;
    private Vector3 _shakeOffset;

    public float BaseFieldOfView { get; private set; }

    private void Awake()
    {
        _camera = GetComponent<Camera>();
        BaseFieldOfView = _camera.fieldOfView;
    }

    private void LateUpdate()
    {
        if (target == null)
        {
            return;
        }
        Vector3 wanted = target.position + offset;
        float t = 1f - Mathf.Exp(-followSharpness * Time.deltaTime);
        transform.position = Vector3.Lerp(transform.position, wanted, t) + _shakeOffset;
        transform.LookAt(target);
    }

    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }

    /// <summary>Shakes the camera. A new shake replaces one that is still running.</summary>
    public void Shake(float strength, float seconds)
    {
        if (_shake != null)
        {
            StopCoroutine(_shake);
        }
        _shake = StartCoroutine(ShakeRoutine(strength, seconds));
    }

    private IEnumerator ShakeRoutine(float strength, float seconds)
    {
        float left = seconds;
        while (left > 0f)
        {
            float fade = left / seconds;
            _shakeOffset = Random.insideUnitSphere * strength * fade;
            left -= Time.deltaTime;
            yield return null;
        }
        _shakeOffset = Vector3.zero;
        _shake = null;
    }

    /// <summary>Shows a short flash effect in front of the camera; the effect object removes itself.</summary>
    public void Flash()
    {
        GameObject flash = Instantiate(hitFlashPrefab, transform.position + transform.forward, transform.rotation);
        Destroy(flash, 0.3f);
    }

    public void Zoom(float fieldOfView)
    {
        _camera.fieldOfView = Mathf.Clamp(fieldOfView, 20f, 90f);
    }

    private void OnDisable()
    {
        if (_shake != null)
        {
            StopCoroutine(_shake);
            _shake = null;
        }
        _shakeOffset = Vector3.zero;
    }
}
