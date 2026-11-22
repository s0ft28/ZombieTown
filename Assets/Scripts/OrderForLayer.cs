using System.Collections.Generic;
using UnityEngine;

// Put this on ONE object (e.g. an empty "YSortManager") and drag your two folders into the slots.
public class OrderForLayer : MonoBehaviour
{
    public static OrderForLayer Instance { get; private set; }

    [Header("Folders (parents that hold all the sprites)")]
    public Transform objectFolder;
    public Transform buildingFolder;
    public SpriteRenderer playerSprite;

    [Header("Settings")]
    [SerializeField] int precision = 100;
    [SerializeField] float yOffset = 0f;

    readonly List<SpriteRenderer> staticRenderers = new List<SpriteRenderer>();
    readonly List<SpriteRenderer> movingRenderers = new List<SpriteRenderer>();

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void LateUpdate()
    {
        for (int i = movingRenderers.Count - 1; i >= 0; i--)
        {
            SpriteRenderer sr = movingRenderers[i];
            if (sr == null) { movingRenderers.RemoveAt(i); continue; } // zombie died
            SetOrder(sr);
        }
    }

    // Call this for anything that moves (zombies register themselves).
    public void Register(SpriteRenderer sr)
    {
        if (sr != null && !movingRenderers.Contains(sr)) movingRenderers.Add(sr);
    }

    // Re-sorts the static folders. Call it if you add objects to them at runtime.
    public void Refresh()
    {
        staticRenderers.Clear();
        Collect(objectFolder);
        Collect(buildingFolder);

        foreach (SpriteRenderer sr in staticRenderers) SetOrder(sr);
    }

    void Collect(Transform folder)
    {
        if (folder != null) staticRenderers.AddRange(folder.GetComponentsInChildren<SpriteRenderer>());
    }

    void SetOrder(SpriteRenderer sr)
    {
        int order = -Mathf.RoundToInt((sr.transform.position.y + yOffset) * precision);
        sr.sortingOrder = Mathf.Clamp(order, short.MinValue, short.MaxValue);
    }
}