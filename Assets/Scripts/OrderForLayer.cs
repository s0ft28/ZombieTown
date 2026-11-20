using System.Collections.Generic;
using UnityEngine;

// Put this on ONE object (e.g. an empty "YSortManager") and drag your two folders into the slots.
public class OrderForLayer : MonoBehaviour
{
    [Header("Folders (parents that hold all the sprites)")]
    [Space(7)]
    public Transform objectFolder;
    public Transform buildingFolder;
    public SpriteRenderer playerSprite;

    [Header("Settings")]
    [Space(7)]
    int precision = 100;
    float yOffset = 0f;

    readonly List<SpriteRenderer> renderers = new List<SpriteRenderer>();

    void Start()
    {
        Refresh();
    }

    void Update()
    {
        playerSprite.sortingOrder = -Mathf.RoundToInt((playerSprite.transform.position.y + yOffset) * precision);
    }

    public void Refresh()
    {
        renderers.Clear();
        Collect(objectFolder);
        Collect(buildingFolder);
        Apply();
    }

    void Collect(Transform folder)
    {
        if (folder == null) return;
        renderers.AddRange(folder.GetComponentsInChildren<SpriteRenderer>());
    }

    void Apply()
    {
        foreach (SpriteRenderer sr in renderers)
        {
            if (sr == null) continue;

            int order = -Mathf.RoundToInt((sr.transform.position.y + yOffset) * precision);
            sr.sortingOrder = Mathf.Clamp(order, short.MinValue, short.MaxValue);
        }
    }
}