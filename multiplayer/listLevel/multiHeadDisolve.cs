using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class multiHeadDisolve : MonoBehaviour
{
    [SerializeField] private float dissolveDuration = 1.5f;

    private static readonly int DissolveProperty = Shader.PropertyToID("_DissolveStrength");
    private List<Renderer> targets = new List<Renderer>();
    private MaterialPropertyBlock propBlock;
    private Coroutine activeCoroutine;

    private void Awake()
    {
        propBlock = new MaterialPropertyBlock();

        foreach (Transform child in transform)
        {
            if (child.TryGetComponent<Renderer>(out Renderer rend))
            {
                targets.Add(rend);
            }
        }
    }

    /// <summary>
    /// Call this when the player dies to start dissolving.
    /// </summary>
    public void StartDissolve()
    {
        if (activeCoroutine != null) StopCoroutine(activeCoroutine);
        activeCoroutine = StartCoroutine(DissolveRoutine());
    }

    /// <summary>
    /// Instantly resets the renderers back to fully visible and solid (Dissolve = 0).
    /// </summary>
    public void ResetDissolve()
    {
        if (activeCoroutine != null)
        {
            StopCoroutine(activeCoroutine);
            activeCoroutine = null;
        }

        // Enable renderers and force property back to 0
        SetRenderersState(true);
        SetDissolveValue(0f);
    }

    /// <summary>
    /// Handles the full cycle: Dissolves out, waits for revive delay (2s), then resets automatically.
    /// </summary>
    public void TriggerDeathAndRevive(float reviveDelay = 2f)
    {
        if (activeCoroutine != null) StopCoroutine(activeCoroutine);
        activeCoroutine = StartCoroutine(DeathAndReviveSequence(reviveDelay));
    }

    // --- COROUTINES ---

    private IEnumerator DissolveRoutine()
    {
        SetRenderersState(true);
        float value = 0f;

        // Dissolve (0 -> 1)
        while (value < 1f)
        {
            value += Time.deltaTime / dissolveDuration;
            SetDissolveValue(Mathf.Clamp01(value));
            yield return null;
        }

        SetDissolveValue(1f);
        // Hide renderers once fully dissolved
        SetRenderersState(false);
    }

    private IEnumerator DeathAndReviveSequence(float reviveDelay)
    {
        // 1. Dissolve outward
        yield return StartCoroutine(DissolveRoutine());

        // 2. Wait for the revive period (2 seconds)
        yield return new WaitForSeconds(reviveDelay);

        // 3. Reset back to solid
        ResetDissolve();
    }

    // --- HELPER METHODS ---

    private void SetDissolveValue(float dissolveAmount)
    {
        for (int i = 0; i < targets.Count; i++)
        {
            if (targets[i] == null) continue;

            targets[i].GetPropertyBlock(propBlock);
            propBlock.SetFloat(DissolveProperty, dissolveAmount);
            targets[i].SetPropertyBlock(propBlock);
        }
    }

    private void SetRenderersState(bool isEnabled)
    {
        foreach (Renderer rend in targets)
        {
            if (rend != null) rend.enabled = isEnabled;
        }
    }
}