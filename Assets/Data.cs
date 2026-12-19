using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public enum IngredientType { Nasi, AyamMentah, AyamMatang, AyamGosong, Sambel, Lalapan, TahuTempe, SateUsus }
public enum OrderResult { Satisfied, Timeout, WrongOrder }
public enum CustomerState { Entering, Waiting, Leaving }

public interface IIngredient { IngredientType Ingredient { get; } }

public interface IDropTarget
{
    bool CanAccept(Draggable item);
    void Accept(Draggable item);
}

public class Order
{
    public readonly List<IngredientType> Items = new List<IngredientType>();

    // urutan tidak penting, isi harus sama persis
    public bool Matches(IReadOnlyList<IngredientType> given)
    {
        return Items.Count == given.Count &&
               Items.OrderBy(x => x).SequenceEqual(given.OrderBy(x => x));
    }
}

public static class OrderFactory
{
    public static Order Create(DayConfig cfg)
    {
        var o = new Order();
        if (cfg == null) return o;

        var unique = new HashSet<IngredientType>();

        // 1. Bahan wajib (selalu ada, tanpa duplikat)
        if (cfg.baseItems != null)
        {
            foreach (var item in cfg.baseItems)
                unique.Add(item);
        }

        // 2. Ambil acak sebanyak [minExtra..maxExtra] dari optionalItems (unik)
        if (cfg.optionalItems != null && cfg.optionalItems.Count > 0)
        {
            var pool = new List<IngredientType>(cfg.optionalItems.Distinct());
            pool.RemoveAll(x => unique.Contains(x));

            // Fisher-Yates shuffle
            for (int i = pool.Count - 1; i > 0; i--)
            {
                int j = Random.Range(0, i + 1);
                (pool[i], pool[j]) = (pool[j], pool[i]);
            }

            int minEx = Mathf.Max(0, cfg.minExtra);
            int maxEx = Mathf.Max(minEx, cfg.maxExtra);
            int extraCount = Mathf.Clamp(Random.Range(minEx, maxEx + 1), 0, pool.Count);

            for (int i = 0; i < extraCount; i++)
                unique.Add(pool[i]);
        }

        o.Items.AddRange(unique);
        return o;
    }
}