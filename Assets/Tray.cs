using System.Collections.Generic;
using UnityEngine;

public class Tray : Draggable, IDropTarget
{
    [SerializeField] private int maxItems = 6;
    [SerializeField] private float edgeMargin = 0.05f;    // jarak minimal makanan dari tepi nampan
    [SerializeField] private float itemScale = 0.5f;      // 0.5 = setengah ukuran asli saat di nampan

    readonly List<IngredientType> contents = new List<IngredientType>();
    readonly List<GameObject> plated = new List<GameObject>();   // makanan yang menetap di nampan

    SpriteRenderer trayRenderer;
    Collider2D trayCollider;

    public IReadOnlyList<IngredientType> Contents => contents;

    protected override void Awake()
    {
        base.Awake();
        trayRenderer = GetComponent<SpriteRenderer>();
        trayCollider = GetComponent<Collider2D>();
    }

    // terima bahan apa pun, tapi tiap jenis cuma satu
    public bool CanAccept(Draggable item) =>
        item is IIngredient i && contents.Count < maxItems && !contents.Contains(i.Ingredient);

    public void Accept(Draggable item)
    {
        var type = ((IIngredient)item).Ingredient;
        contents.Add(type);
        Place(item, type);
        Debug.Log($"[Tray] {type} masuk nampan ({contents.Count}/{maxItems})");
    }

    // salin gambar makanan ke nampan, di titik tempat dilepas (ditahan di dalam nampan)
    void Place(Draggable item, IngredientType type)
    {
        var src = item.GetComponentInChildren<SpriteRenderer>();
        if (src == null || src.sprite == null)
        {
            Debug.LogWarning($"Tray: gambar {type} tidak ditemukan, tidak ada yang ditampilkan.", this);
            return;
        }

        Bounds area = trayRenderer != null ? trayRenderer.bounds : trayCollider.bounds;
        Vector3 center = src.bounds.center;                        // pusat gambar di dunia
        Vector3 ext = src.bounds.extents * itemScale;              // batas tepi ikut diperkecil sesuai itemScale

        float x = ClampAxis(center.x, area.min.x, area.max.x, ext.x + edgeMargin);
        float y = ClampAxis(center.y, area.min.y, area.max.y, ext.y + edgeMargin);

        var go = new GameObject("Di nampan: " + type);
        var sr = go.AddComponent<SpriteRenderer>();
        sr.sprite = src.sprite;
        sr.color = src.color;
        sr.flipX = src.flipX;
        sr.flipY = src.flipY;

        if (trayRenderer != null)
        {
            sr.sortingLayerID = trayRenderer.sortingLayerID;
            sr.sortingOrder = trayRenderer.sortingOrder + 1 + plated.Count;   // selalu di atas nampan
        }
        else
        {
            sr.sortingLayerID = src.sortingLayerID;
            sr.sortingOrder = src.sortingOrder;
        }

        Vector3 pivotOffset = (src.transform.position - center) * itemScale;
        go.transform.position = new Vector3(x + pivotOffset.x, y + pivotOffset.y, transform.position.z - 0.1f);
        go.transform.rotation = Quaternion.identity;
        go.transform.localScale = src.transform.lossyScale * itemScale;       // ukuran jadi 1/2
        go.transform.SetParent(transform, true);                              // jadi child: ikut bergerak bersama nampan

        plated.Add(go);
    }

    static float ClampAxis(float value, float min, float max, float half)
    {
        if (max - min <= half * 2f) return (min + max) / 2f;    // makanan lebih besar dari nampan: taruh di tengah
        return Mathf.Clamp(value, min + half, max - half);
    }

    public void Clear()
    {
        contents.Clear();
        foreach (var g in plated) if (g != null) Destroy(g);
        plated.Clear();
    }

    // nampan dijatuhkan ke pelanggan / tempat sampah -> isi habis, nampan balik ke meja
    protected override void Accepted()
    {
        Clear();
        SnapBack();
    }
}