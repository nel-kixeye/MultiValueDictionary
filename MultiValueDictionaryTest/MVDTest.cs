using MultiValueDictionary;

namespace MultiValueDictionaryTest;

public class MVDTest
{
    [Fact]
    public void Add_SingleKeyValue_Works()
    {
        var mvd = new MultiValueDictionary<string, int>();
        mvd.Add("a", 1);
        Assert.True(mvd.Contains("a"));
        Assert.True(mvd.Contains("a", 1));
        Assert.Single(mvd.Get("a"));
        Assert.Equal(1, mvd.Get("a").First());
    }

    [Fact]
    public void Add_DuplicateValue_DoesNotDuplicate()
    {
        var mvd = new MultiValueDictionary<string, int>();
        mvd.Add("a", 1);
        mvd.Add("a", 1);
        Assert.Single(mvd.Get("a"));
    }

    [Fact]
    public void Add_MultipleValuesAndKeys_Works()
    {
        var mvd = new MultiValueDictionary<string, int>();
        mvd.Add("a", 1);
        mvd.Add("a", 2);
        mvd.Add("b", 3);
        Assert.Equal(2, mvd.Get("a").Count());
        Assert.Single(mvd.Get("b"));
        Assert.Equal(2, mvd.Count);
        Assert.Equal(3, mvd.Values.Count());
    }

    [Fact]
    public void Remove_Value_RemovesOnlyValue()
    {
        var mvd = new MultiValueDictionary<string, int>();
        mvd.Add("a", 1);
        mvd.Add("a", 2);
        mvd.Remove("a", 1);
        Assert.False(mvd.Contains("a", 1));
        Assert.True(mvd.Contains("a", 2));
        Assert.Single(mvd.Get("a"));
    }

    [Fact]
    public void Remove_LastValue_RemovesKey()
    {
        var mvd = new MultiValueDictionary<string, int>();
        mvd.Add("a", 1);
        mvd.Remove("a", 1);
        Assert.False(mvd.Contains("a"));
        Assert.Empty(mvd.Get("a"));
    }

    [Fact]
    public void RemoveAll_RemovesAllValues()
    {
        var mvd = new MultiValueDictionary<string, int>();
        mvd.Add("a", 1);
        mvd.Add("a", 2);
        mvd.RemoveAll("a");
        Assert.False(mvd.Contains("a"));
        Assert.Empty(mvd.Get("a"));
    }

    [Fact]
    public void Get_NonExistentKey_ReturnsEmpty()
    {
        var mvd = new MultiValueDictionary<string, int>();
        Assert.Empty(mvd.Get("nope"));
    }

    [Fact]
    public void IsEmpty_And_Count_Work()
    {
        var mvd = new MultiValueDictionary<string, int>();
        Assert.True(mvd.IsEmpty);
        mvd.Add("a", 1);
        Assert.False(mvd.IsEmpty);
        Assert.Equal(1, mvd.Count);
        mvd.Remove("a", 1);
        Assert.True(mvd.IsEmpty);
        Assert.Equal(0, mvd.Count);
    }

    [Fact]
    public void Flatten_ReturnsAllKeyValuePairs()
    {
        var mvd = new MultiValueDictionary<string, int>();
        mvd.Add("a", 1);
        mvd.Add("a", 2);
        mvd.Add("b", 3);
        var flat = mvd.Flatten().ToList();
        Assert.Contains(new KeyValuePair<string, int>("a", 1), flat);
        Assert.Contains(new KeyValuePair<string, int>("a", 2), flat);
        Assert.Contains(new KeyValuePair<string, int>("b", 3), flat);
        Assert.Equal(3, flat.Count);
    }

    [Fact]
    public void Contains_KeyAndValues_Works()
    {
        var mvd = new MultiValueDictionary<string, int>();
        mvd.Add("a", 1);
        mvd.Add("a", 2);
        Assert.True(mvd.Contains("a", new[] { 1, 2 }));
        Assert.False(mvd.Contains("a", new[] { 1, 3 }));
        Assert.False(mvd.Contains("b", new[] { 1 }));
    }

    [Fact]
    public void Enumerator_Works()
    {
        var mvd = new MultiValueDictionary<string, int>();
        mvd.Add("a", 1);
        mvd.Add("a", 2);
        mvd.Add("b", 3);
        var dict = mvd.ToDictionary(kvp => kvp.Key, kvp => kvp.Value.ToList());
        Assert.Equal(2, dict["a"].Count);
        Assert.Single(dict["b"]);
    }
}
