// Minimal stand-ins for UnityEngine types, only so the Unity scripts can be compile-checked.
using System;
using System.Collections;

namespace UnityEngine
{
    public class Object
    {
        public string name;
        public static void Destroy(Object obj) { }
        public static void Destroy(Object obj, float delay) { }
        public static T Instantiate<T>(T original, Vector3 position, Quaternion rotation) where T : Object => original;
    }

    public class Component : Object
    {
        public GameObject gameObject;
        public Transform transform;
        public T GetComponent<T>() => default;
    }

    public class Behaviour : Component { public bool enabled; }

    public class MonoBehaviour : Behaviour
    {
        public Coroutine StartCoroutine(IEnumerator routine) => new Coroutine();
        public void StopCoroutine(Coroutine routine) { }
        public void StopAllCoroutines() { }
    }

    public class GameObject : Object
    {
        public Transform transform;
        public T GetComponent<T>() => default;
        public void SetActive(bool value) { }
    }

    public class Transform : Component
    {
        public Vector3 position;
        public Quaternion rotation;
        public Vector3 forward;
        public void LookAt(Transform target) { }
    }

    public class Rigidbody : Component
    {
        public Vector3 velocity;
        public void AddForce(Vector3 force, ForceMode mode) { }
    }

    public class Collider : Component { public bool enabled; }
    public class Animator : Behaviour
    {
        public void SetFloat(string name, float value) { }
        public void SetBool(string name, bool value) { }
    }
    public class Camera : Behaviour { public float fieldOfView; }
    public class Coroutine { }
    public class WaitForSeconds { public WaitForSeconds(float seconds) { } }
    public enum ForceMode { Force, Impulse, Acceleration, VelocityChange }
    public struct LayerMask { public int value; }

    [AttributeUsage(AttributeTargets.Field)] public class SerializeField : Attribute { }
    [AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
    public class RequireComponent : Attribute { public RequireComponent(Type type) { } }

    public struct Quaternion { public static Quaternion identity => default; }

    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static Vector3 zero => default;
        public static Vector3 up => new Vector3(0, 1, 0);
        public static Vector3 down => new Vector3(0, -1, 0);
        public float sqrMagnitude => x * x + y * y + z * z;
        public float magnitude => (float)Math.Sqrt(sqrMagnitude);
        public Vector3 normalized => magnitude > 0 ? this / magnitude : zero;
        public static Vector3 operator +(Vector3 a, Vector3 b) => new Vector3(a.x + b.x, a.y + b.y, a.z + b.z);
        public static Vector3 operator *(Vector3 a, float d) => new Vector3(a.x * d, a.y * d, a.z * d);
        public static Vector3 operator /(Vector3 a, float d) => new Vector3(a.x / d, a.y / d, a.z / d);
        public static Vector3 Lerp(Vector3 a, Vector3 b, float t) => a + (b + a * -1f) * t;
    }

    public static class Time { public static float deltaTime; public static float fixedDeltaTime; }
    public static class Input
    {
        public static float GetAxis(string axis) => 0f;
        public static bool GetButtonDown(string button) => false;
    }
    public static class Physics
    {
        public static bool Raycast(Vector3 origin, Vector3 direction, float maxDistance, LayerMask mask) => false;
    }
    public static class Mathf
    {
        public static float Exp(float p) => (float)Math.Exp(p);
        public static float Clamp(float v, float min, float max) => v < min ? min : v > max ? max : v;
    }
    public static class Random
    {
        public static int Range(int min, int max) => min;
        public static Vector3 insideUnitSphere => Vector3.zero;
    }
}
