using System;
using UnityEngine;

public class TargetFPS : MonoBehaviour
{
    [SerializeField] private int maxHits = 1;
    [SerializeField] private Color damagedColor = Color.red;

    public static event Action<TargetFPS> OnTargetDestroyed;

    private int currentHits;
    private Renderer targetRenderer;

    private void Awake()
    {
        targetRenderer = GetComponentInChildren<Renderer>();
    }

    public void RegisterHit()
    {
        currentHits++;

        if (targetRenderer != null)
        {
            targetRenderer.material.color = damagedColor;
        }

        if (currentHits >= maxHits)
        {
            OnTargetDestroyed?.Invoke(this);
            gameObject.SetActive(false);
        }
    }
}