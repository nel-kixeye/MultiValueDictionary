namespace MultiValueDictionary;
public static class Extensions
{
    public static void UnionWith<K, V>(this IMultiValueDictionary<K, V> multiValueDictionary, IMultiValueDictionary<K, V> other)
    {
        if (multiValueDictionary == null) throw new ArgumentNullException(nameof(multiValueDictionary));
        if (other == null) throw new ArgumentNullException(nameof(other));

        foreach (var key in other.Keys)
        {
            foreach (var value in other.Get(key)) // Fixed: Use Get method instead of indexing
            {
                multiValueDictionary.Add(key, value);
            }
        }
    }

    public static void IntersectWith<K, V>(this IMultiValueDictionary<K, V> multiValueDictionary, IMultiValueDictionary<K, V> other)
    {
        if (multiValueDictionary == null) throw new ArgumentNullException(nameof(multiValueDictionary));
        if (other == null) throw new ArgumentNullException(nameof(other));

        var keysToRemove = new List<K>();
        foreach (var key in multiValueDictionary.Keys)
        {
            if (!other.Contains(key))
            {
                keysToRemove.Add(key);
                continue;
            }

            var valuesToRemove = new List<V>();
            foreach (var value in multiValueDictionary.Get(key)) // Fixed: Use Get method instead of indexing
            {
                if (!other.Get(key).Contains(value)) // Fixed: Use Get method instead of indexing
                {
                    valuesToRemove.Add(value);
                }
            }
            foreach (var value in valuesToRemove)
            {
                multiValueDictionary.Remove(key, value);
            }
        }
        foreach (var key in keysToRemove)
        {
            multiValueDictionary.RemoveAll(key);
        }
    }

    public static void ExceptWith<K, V>(this IMultiValueDictionary<K, V> multiValueDictionary, IMultiValueDictionary<K, V> other)
    {
        if (multiValueDictionary == null) throw new ArgumentNullException(nameof(multiValueDictionary));
        if (other == null) throw new ArgumentNullException(nameof(other));

        foreach (var key in other.Keys)
        {
            if (!multiValueDictionary.Contains(key)) continue;

            foreach (var value in other.Get(key)) // Fixed: Use Get method instead of indexing
            {
                multiValueDictionary.Remove(key, value);
            }
        }
    }

    public static void SymmetricExceptWith<K, V>(this IMultiValueDictionary<K, V> multiValueDictionary, IMultiValueDictionary<K, V> other)
    {
        if (multiValueDictionary == null) throw new ArgumentNullException(nameof(multiValueDictionary));
        if (other == null) throw new ArgumentNullException(nameof(other));

        // Collect all keys
        var allKeys = new HashSet<K>(multiValueDictionary.Keys);
        allKeys.UnionWith(other.Keys);

        foreach (var key in allKeys)
        {
            var values1 = multiValueDictionary.Contains(key) ? new HashSet<V>(multiValueDictionary.Get(key)) : new HashSet<V>(); // Fixed: Use Get method instead of indexing
            var values2 = other.Contains(key) ? new HashSet<V>(other.Get(key)) : new HashSet<V>(); // Fixed: Use Get method instead of indexing

            var toRemove = new HashSet<V>(values1);
            toRemove.IntersectWith(values2);

            var toAdd = new HashSet<V>(values2);
            toAdd.ExceptWith(values1);

            // Remove intersection
            foreach (var value in toRemove)
            {
                multiValueDictionary.Remove(key, value);
            }

            // Add values from other that are not in this
            foreach (var value in toAdd)
            {
                multiValueDictionary.Add(key, value);
            }
        }
    }
}
