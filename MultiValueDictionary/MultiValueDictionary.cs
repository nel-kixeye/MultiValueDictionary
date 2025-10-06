using System.Collections;

namespace MultiValueDictionary;
/// <summary>
/// Represents a dictionary that maps keys to multiple values.
/// </summary>
/// <typeparam name="K">The type of keys.</typeparam>
/// <typeparam name="V">The type of values.</typeparam>
public class MultiValueDictionary<K, V> : IMultiValueDictionary<K, V>
{
    /// <summary>
    /// The internal dictionary storing keys and their associated value sets.
    /// </summary>
    private readonly Dictionary<K, HashSet<V>> _dict = new();

    /// <summary>
    /// Gets an enumerable collection of the keys in the dictionary.
    /// </summary>
    public IEnumerable<K> Keys => _dict.Keys;

    /// <summary>
    /// Gets an enumerable collection of all values in the dictionary.
    /// </summary>
    public IEnumerable<V> Values => _dict.Values.SelectMany(set => set);

    /// <summary>
    /// Gets a value indicating whether the dictionary is empty.
    /// </summary>
    public bool IsEmpty => _dict.Count == 0;

    /// <summary>
    /// Gets the number of keys in the dictionary.
    /// </summary>
    public int Count => _dict.Count;

    /// <summary>
    /// Adds the specified value to the collection of values associated with the specified key.
    /// </summary>
    /// <param name="key">The key to add the value to.</param>
    /// <param name="value">The value to add.</param>
    public void Add(K key, V value)
    {
        if (_dict.TryGetValue(key, out var set))
        {
            set.Add(value);
        }
        else
        {
            _dict[key] = new HashSet<V> { value };
        }
    }

    /// <summary>
    /// Determines whether the dictionary contains the specified key.
    /// </summary>
    /// <param name="key">The key to locate.</param>
    /// <returns>true if the dictionary contains the key; otherwise, false.</returns>
    public bool Contains(K key)
    {
        return _dict.ContainsKey(key);
    }

    /// <summary>
    /// Determines whether the dictionary contains the specified key and value pair.
    /// </summary>
    /// <param name="key">The key to locate.</param>
    /// <param name="value">The value to locate.</param>
    /// <returns>true if the key and value pair exists; otherwise, false.</returns>
    public bool Contains(K key, V value)
    {
        return _dict.TryGetValue(key, out var set) && set.Contains(value);
    }

    /// <summary>
    /// Determines whether the dictionary contains the specified key and all the specified values.
    /// </summary>
    /// <param name="key">The key to locate.</param>
    /// <param name="values">The values to locate.</param>
    /// <returns>true if the key and all values exist; otherwise, false.</returns>
    public bool Contains(K key, IEnumerable<V> values)
    {
        return _dict.TryGetValue(key, out var set) && values.All(v => set.Contains(v));
    }

    /// <summary>
    /// Returns a flattened enumeration of all key-value pairs in the dictionary.
    /// </summary>
    /// <returns>An enumerable collection of key-value pairs.</returns>
    public IEnumerable<KeyValuePair<K, V>> Flatten()
    {
        foreach (var kvp in _dict)
        {
            foreach (var value in kvp.Value)
            {
                yield return new KeyValuePair<K, V>(kvp.Key, value);
            }
        }
    }

    /// <summary>
    /// Gets the collection of values associated with the specified key.
    /// </summary>
    /// <param name="key">The key whose values to get.</param>
    /// <returns>An enumerable collection of values.</returns>
    public IEnumerable<V> Get(K key)
    {
        if (_dict.TryGetValue(key, out var set))
            return set;
        return Enumerable.Empty<V>();
    }

    /// <summary>
    /// Returns an enumerator that iterates through the dictionary.
    /// </summary>
    /// <returns>An enumerator for the dictionary.</returns>
    public IEnumerator<KeyValuePair<K, IEnumerable<V>>> GetEnumerator()
    {
        foreach (var kvp in _dict)
        {
            yield return new KeyValuePair<K, IEnumerable<V>>(kvp.Key, kvp.Value);
        }
    }

    /// <summary>
    /// Removes the specified value from the collection of values associated with the specified key.
    /// </summary>
    /// <param name="key">The key whose value to remove.</param>
    /// <param name="value">The value to remove.</param>
    public void Remove(K key, V value)
    {
        if (_dict.TryGetValue(key, out var set))
        {
            set.Remove(value);
            if (set.Count == 0)
            {
                _dict.Remove(key);
            }
        }
    }

    /// <summary>
    /// Removes all values associated with the specified key.
    /// </summary>
    /// <param name="key">The key whose values to remove.</param>
    public void RemoveAll(K key)
    {
        _dict.Remove(key);
    }

    /// <summary>
    /// Returns an enumerator that iterates through the dictionary.
    /// </summary>
    /// <returns>An enumerator for the dictionary.</returns>
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}
