using System;
using System.Collections.Generic;
using UnityEngine;

public class GrapplePoint : MonoBehaviour
{

    public static readonly List<GrapplePoint> All = new List<GrapplePoint>();

    public enum GrappleType { Swing, Pull }

    [SerializeField] GrappleType type = GrappleType.Swing;
    [SerializeField] float ropeLength = 3f;
    [SerializeField] Vector2 ropeOffset;
    [SerializeField] float maxRange = 6f;
    [SerializeField] float pullForce = 10f;
    [SerializeField] ParticleSystemRenderer glow;
    [SerializeField, ColorUsage(false, true)] Color idleGlow = new Color(1.5f, 1.7f, 0.7f);
    [SerializeField, ColorUsage(false, true)] Color inRangeGlow = new Color(0.6f, 2f, 4f);

    public GrappleType Type => type;
    public float RopeLength => ropeLength;
    public float MaxRange => maxRange;
    public Vector2 Position => transform.position;
    public Vector2 RopeAnchor => Position + ropeOffset;

    public event Action OnPulled;

    Rigidbody2D body;
    Vector3 startPosition;
    Quaternion startRotation;
    MaterialPropertyBlock glowColor;

    void Awake()
    {
        startPosition = transform.position;
        startRotation = transform.rotation;
        body = GetComponent<Rigidbody2D>();
        if (body != null && body.bodyType != RigidbodyType2D.Dynamic) body = null;

        glowColor = new MaterialPropertyBlock();
        SetInRange(false);
    }

    public void SetInRange(bool inRange)
    {
        if (glow == null) return;

        glowColor.SetColor("_EmissionColor", inRange ? inRangeGlow : idleGlow);
        glow.SetPropertyBlock(glowColor);
    }

    public void Pull(Vector2 from)
    {
        if (body != null)
            body.AddForce((from - Position).normalized * pullForce, ForceMode2D.Impulse);

        OnPulled?.Invoke();
    }

    public void ResetPosition()
    {
        if (body == null) return;

        transform.SetPositionAndRotation(startPosition, startRotation);
        body.linearVelocity = Vector2.zero;
        body.angularVelocity = 0f;
    }

    void OnEnable()
    {
        All.Add(this);
    }

    void OnDisable()
    {
        All.Remove(this);       
    }
}
