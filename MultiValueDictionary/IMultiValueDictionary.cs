namespace MultiValueDictionary;
public interface IMultiValueDictionary<K, V> : IEnumerable<KeyValuePair<K, IEnumerable<V>>>
{
    void Add(K key, V value);
    void Remove(K key, V value);
    void RemoveAll(K key);
    IEnumerable<V> Get(K key);
    IEnumerable<K> Keys { get; }
    IEnumerable<V> Values { get; }
    IEnumerable<KeyValuePair<K, V>> Flatten();
    bool Contains(K key);
    bool Contains(K key, V value);
    bool Contains(K key, IEnumerable<V> values);
    bool IsEmpty { get; }
    int Count { get; }
}
