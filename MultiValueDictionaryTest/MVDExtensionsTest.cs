using MultiValueDictionary;
using Xunit;
using System.Linq;

namespace MultiValueDictionaryTest;

public class MVDExtensionsTest
{
    [Fact]
    public void UnionWith_AddsAllValuesFromOther()
    {
        var mvd1 = new MultiValueDictionary<string, int>();
        mvd1.Add("a", 1);
        mvd1.Add("b", 2);
        var mvd2 = new MultiValueDictionary<string, int>();
        mvd2.Add("a", 3);
        mvd2.Add("c", 4);

        Extensions.UnionWith(mvd1, mvd2);

        Assert.True(mvd1.Contains("a", 1));
        Assert.True(mvd1.Contains("a", 3));
        Assert.True(mvd1.Contains("b", 2));
        Assert.True(mvd1.Contains("c", 4));
    }

    [Fact]
    public void IntersectWith_KeepsOnlyCommonKeyValues()
    {
        var mvd1 = new MultiValueDictionary<string, int>();
        mvd1.Add("a", 1);
        mvd1.Add("a", 2);
        mvd1.Add("b", 3);
        var mvd2 = new MultiValueDictionary<string, int>();
        mvd2.Add("a", 2);
        mvd2.Add("a", 4);
        mvd2.Add("c", 5);

        Extensions.IntersectWith(mvd1, mvd2);

        Assert.True(mvd1.Contains("a", 2));
        Assert.False(mvd1.Contains("a", 1));
        Assert.False(mvd1.Contains("b"));
        Assert.False(mvd1.Contains("c"));
    }

    [Fact]
    public void ExceptWith_RemovesValuesPresentInOther()
    {
        var mvd1 = new MultiValueDictionary<string, int>();
        mvd1.Add("a", 1);
        mvd1.Add("a", 2);
        mvd1.Add("b", 3);
        var mvd2 = new MultiValueDictionary<string, int>();
        mvd2.Add("a", 2);
        mvd2.Add("b", 3);
        mvd2.Add("c", 4);

        Extensions.ExceptWith(mvd1, mvd2);

        Assert.True(mvd1.Contains("a", 1));
        Assert.False(mvd1.Contains("a", 2));
        Assert.False(mvd1.Contains("b", 3));
        Assert.False(mvd1.Contains("c"));
    }

    [Fact]
    public void SymmetricExceptWith_OnlyUniqueValuesRemain()
    {
        var mvd1 = new MultiValueDictionary<string, int>();
        mvd1.Add("a", 1);
        mvd1.Add("a", 2);
        mvd1.Add("b", 3);
        var mvd2 = new MultiValueDictionary<string, int>();
        mvd2.Add("a", 2);
        mvd2.Add("a", 4);
        mvd2.Add("c", 5);

        Extensions.SymmetricExceptWith(mvd1, mvd2);

        Assert.True(mvd1.Contains("a", 1));
        Assert.True(mvd1.Contains("a", 4));
        Assert.True(mvd1.Contains("b", 3));
        Assert.True(mvd1.Contains("c", 5));
        Assert.False(mvd1.Contains("a", 2));
    }
}
