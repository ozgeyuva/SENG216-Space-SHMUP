using System.Collections.Generic;
using UnityEngine;

public class BlinkColorOnHit : MonoBehaviour
{
    public bool ignoreOnCollisionEnter;
    public Color hitColor = Color.red;
    [Min(0)] public float duration = .1f;

    private readonly List<(Renderer renderer, int slot, MaterialPropertyBlock original)> slots = new();
    private MaterialPropertyBlock tint;
    private bool flashing;

    private void Awake()
    {
        tint = new MaterialPropertyBlock();
        foreach (Renderer visual in GetComponentsInChildren<Renderer>(true))
        {
            if (visual.GetComponentInParent<BlinkColorOnHit>() != this) continue;
            var materials = visual.sharedMaterials;
            for (int i = 0; i < materials.Length; i++)
                if (materials[i]) slots.Add((visual, i, new MaterialPropertyBlock()));
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (ignoreOnCollisionEnter) return;
        if (collision.gameObject.TryGetComponent<ProjectileHero>(out _)) SetColors();
    }

    public void SetColors()
    {
        foreach (var slot in slots)
        {
            if (!slot.renderer) continue;
            // Preserve per-slot overrides without cloning or modifying shared materials.
            if (!flashing) slot.renderer.GetPropertyBlock(slot.original, slot.slot);
            slot.renderer.GetPropertyBlock(tint, slot.slot);
            tint.SetColor("_Color", hitColor);
            tint.SetColor("_BaseColor", hitColor);
            tint.SetColor("_EmissionColor", hitColor);
            slot.renderer.SetPropertyBlock(tint, slot.slot);
        }
        flashing = true;
        CancelInvoke(nameof(RevertColors));
        Invoke(nameof(RevertColors), duration);
    }

    public void RevertColors()
    {
        if (!flashing) return;
        foreach (var slot in slots)
            if (slot.renderer)
                slot.renderer.SetPropertyBlock(slot.original.isEmpty ? null : slot.original, slot.slot);
        flashing = false;
    }

    private void OnDisable()
    {
        CancelInvoke(nameof(RevertColors));
        RevertColors();
    }
}
