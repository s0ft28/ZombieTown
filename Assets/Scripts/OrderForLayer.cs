using System.Collections.Generic;
using UnityEngine;

// Put this on ONE object (e.g. an empty "YSortManager") and drag your folders into the slots.
public class OrderForLayer : MonoBehaviour
{
    public static OrderForLayer Instance { get; private set; }

    [Header("Static folders (parents that hold all the sprites)")]
    public Transform objectFolder;
    public Transform buildingFolder;
    public SpriteRenderer playerSprite;

    [Header("Settings")]
    [SerializeField] int precision = 100;
    [SerializeField] float yOffset = 0f;

    readonly List<SpriteRenderer> movingRenderers = new List<SpriteRenderer>();

    void Awake() => Instance = this;

    void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    void Start()
    {
        Register(playerSprite);
        Refresh();
    }

    void LateUpdate()
    {
        for (int i = movingRenderers.Count - 1; i >= 0; i--)
        {
            SpriteRenderer sr = movingRenderers[i];
            if (sr == null) { movingRenderers.RemoveAt(i); continue; }

            sr.sortingOrder = ToOrder(sr.transform.position.y);
        }
    }

    public void Register(SpriteRenderer sr)
    {
        if (sr != null && !movingRenderers.Contains(sr)) movingRenderers.Add(sr);
    }

    public void Unregister(SpriteRenderer sr) => movingRenderers.Remove(sr);

    public void Refresh()
    {
        SortFolder(objectFolder);
        SortFolder(buildingFolder);
    }

    void SortFolder(Transform folder)
    {
        if (folder == null) return;

        foreach (SpriteRenderer sr in folder.GetComponentsInChildren<SpriteRenderer>())
        {
            sr.sortingOrder = ToOrder(sr.bounds.min.y);
        }
    }

    int ToOrder(float y)
    {
        int order = -Mathf.RoundToInt((y + yOffset) * precision);
        return Mathf.Clamp(order, short.MinValue, short.MaxValue);
    }
}