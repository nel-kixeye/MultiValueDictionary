namespace MultiValueDictionary;
/// <summary>
/// Provides extension methods for <see cref="IMultiValueDictionary{K, V}"/> to perform set operations.
/// </summary>
public static class Extensions
{
    /// <summary>
    /// Adds all key-value pairs from another <see cref="IMultiValueDictionary{K, V}"/> to the current dictionary.
    /// </summary>
    /// <typeparam name="K">The type of keys in the dictionary.</typeparam>
    /// <typeparam name="V">The type of values in the dictionary.</typeparam>
    /// <param name="multiValueDictionary">The target dictionary to add values to.</param>
    /// <param name="other">The source dictionary whose values will be added.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="multiValueDictionary"/> or <paramref name="other"/> is null.</exception>
    public static void UnionWith<K, V>(this IMultiValueDictionary<K, V> multiValueDictionary, IMultiValueDictionary<K, V> other)
    {
        if (multiValueDictionary == null) throw new ArgumentNullException(nameof(multiValueDictionary));
        if (other == null) throw new ArgumentNullException(nameof(other));

        foreach (var key in other.Keys)
        {
            foreach (var value in other.Get(key))
            {
                multiValueDictionary.Add(key, value);
            }
        }
    }

    /// <summary>
    /// Modifies the current dictionary to contain only the key-value pairs that are also present in another dictionary.
    /// </summary>
    /// <typeparam name="K">The type of keys in the dictionary.</typeparam>
    /// <typeparam name="V">The type of values in the dictionary.</typeparam>
    /// <param name="multiValueDictionary">The target dictionary to intersect.</param>
    /// <param name="other">The dictionary to intersect with.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="multiValueDictionary"/> or <paramref name="other"/> is null.</exception>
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
            foreach (var value in multiValueDictionary.Get(key))
            {
                if (!other.Get(key).Contains(value))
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

    /// <summary>
    /// Removes all key-value pairs from the current dictionary that are present in another dictionary.
    /// </summary>
    /// <typeparam name="K">The type of keys in the dictionary.</typeparam>
    /// <typeparam name="V">The type of values in the dictionary.</typeparam>
    /// <param name="multiValueDictionary">The target dictionary to remove values from.</param>
    /// <param name="other">The dictionary whose values will be removed from the target.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="multiValueDictionary"/> or <paramref name="other"/> is null.</exception>
    public static void ExceptWith<K, V>(this IMultiValueDictionary<K, V> multiValueDictionary, IMultiValueDictionary<K, V> other)
    {
        if (multiValueDictionary == null) throw new ArgumentNullException(nameof(multiValueDictionary));
        if (other == null) throw new ArgumentNullException(nameof(other));

        foreach (var key in other.Keys)
        {
            if (!multiValueDictionary.Contains(key)) continue;

            foreach (var value in other.Get(key))
            {
                multiValueDictionary.Remove(key, value);
            }
        }
    }

    /// <summary>
    /// Modifies the current dictionary to contain only the key-value pairs that are present in either the current or the other dictionary, but not both.
    /// </summary>
    /// <typeparam name="K">The type of keys in the dictionary.</typeparam>
    /// <typeparam name="V">The type of values in the dictionary.</typeparam>
    /// <param name="multiValueDictionary">The target dictionary to apply the symmetric except operation to.</param>
    /// <param name="other">The dictionary to compare with.</param>
    /// <exception cref="ArgumentNullException">Thrown if <paramref name="multiValueDictionary"/> or <paramref name="other"/> is null.</exception>
    public static void SymmetricExceptWith<K, V>(this IMultiValueDictionary<K, V> multiValueDictionary, IMultiValueDictionary<K, V> other)
    {
        if (multiValueDictionary == null) throw new ArgumentNullException(nameof(multiValueDictionary));
        if (other == null) throw new ArgumentNullException(nameof(other));

        // Collect all keys
        var allKeys = new HashSet<K>(multiValueDictionary.Keys);
        allKeys.UnionWith(other.Keys);

        foreach (var key in allKeys)
        {
            var values1 = multiValueDictionary.Contains(key) ? new HashSet<V>(multiValueDictionary.Get(key)) : new HashSet<V>();
            var values2 = other.Contains(key) ? new HashSet<V>(other.Get(key)) : new HashSet<V>();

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
