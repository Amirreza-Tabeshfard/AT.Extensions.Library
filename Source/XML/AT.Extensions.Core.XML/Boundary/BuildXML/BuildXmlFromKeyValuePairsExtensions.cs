using System.Collections;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Boundary.BuildXML;
public static class BuildXmlFromKeyValuePairsExtensions
    {
    public static XElement BuildXmlFromKeyValuePairs(this Dictionary<String, String> source)
        {
        return ConvertToXml(source);
    }

    public static XElement BuildXmlFromKeyValuePairs(this Dictionary<String, Object> source)
        {
        return ConvertToXml(source);
    }

    public static XElement BuildXmlFromKeyValuePairs(this Hashtable source)
        {
        return ConvertToXml(source);
    }

    public static XElement BuildXmlFromKeyValuePairs(this IDictionary source)
        {
        return ConvertToXml(source);
    }

    public static XElement BuildXmlFromKeyValuePairs(this List<KeyValuePair<String, String>> source)
        {
        return ConvertToXml(source);
    }

    public static XElement BuildXmlFromKeyValuePairs(this List<KeyValuePair<String, Object>> source)
        {
        return ConvertToXml(source);
    }

    public static XElement BuildXmlFromKeyValuePairs(this IEnumerable<KeyValuePair<String, String>> source)
        {
        return ConvertToXml(source);
    }

    public static XElement BuildXmlFromKeyValuePairs(this IEnumerable<KeyValuePair<String, Object>> source)
        {
        return ConvertToXml(source);
    }

    public static XElement BuildXmlFromKeyValuePairs(this IReadOnlyDictionary<String, String> source)
        {
        return ConvertToXml(source);
    }

    public static XElement BuildXmlFromKeyValuePairs(this IReadOnlyDictionary<String, Object> source)
        {
        return ConvertToXml(source);
    }

    public static XElement BuildXmlFromKeyValuePairs(this IDictionary<String, String> source)
        {
        return ConvertToXml(source);
    }

    public static XElement BuildXmlFromKeyValuePairs(this IDictionary<String, Object> source)
        {
        return ConvertToXml(source);
    }

    public static XElement BuildXmlFromKeyValuePairs(this KeyValuePair<String, String>[] source)
        {
        return ConvertToXml(source);
    }

    public static XElement BuildXmlFromKeyValuePairs(this KeyValuePair<String, Object>[] source)
        {
        return ConvertToXml(source);
    }

    public static XElement BuildXmlFromKeyValuePairs(this Object source)
        {
        return ConvertToXml(source);
    }

    private static XElement ConvertToXml(Object source)
        {
        try
            {
                if (source is null)
                throw new ArgumentNullException(nameof(source), "Input source cannot be null.");

            var root = new XElement("Root");

            if (source is IDictionary<String, String> dictString)
                {
                    foreach (var pair in dictString)
            root.Add(new XElement(pair.Key, pair.Value ?? String.Empty));
            }
            else if (source is IDictionary<String, Object> dictObject)
                {
                    foreach (var pair in dictObject)
            root.Add(new XElement(pair.Key, pair.Value?.ToString() ?? String.Empty));
            }
            else if (source is IDictionary dictionary)
                {
                foreach (var pairObject in dictionary)
                    {
                        if (pairObject is not DictionaryEntry pair)
                        continue;
                    root.Add(new XElement(pair.Key?.ToString() ?? String.Empty, pair.Value?.ToString() ?? String.Empty));
                }
            }
            else if (source is IEnumerable<KeyValuePair<String, String>> stringPairs)
                {
                    foreach (var pair in stringPairs)
            root.Add(new XElement(pair.Key, pair.Value ?? String.Empty));
            }
            else if (source is IEnumerable<KeyValuePair<String, Object>> objectPairs)
                {
                    foreach (var pair in objectPairs)
            root.Add(new XElement(pair.Key, pair.Value?.ToString() ?? String.Empty));
            }
            else if (source is IEnumerable items)
                {
                foreach (var item in items)
                    {
                        if (item is KeyValuePair<String, String> stringPair)
                        root.Add(new XElement(stringPair.Key, stringPair.Value ?? String.Empty));
                        else if (item is KeyValuePair<String, Object> objectPair)
                        root.Add(new XElement(objectPair.Key, objectPair.Value?.ToString() ?? String.Empty));
                    else
                        {
                        var itemType = item?.GetType().FullName ?? "null";
                        throw new InvalidOperationException($"Unsupported element type: {itemType}");
                    }
                }
            }
                else
                throw new InvalidOperationException($"Unsupported source type: {source.GetType().FullName}");

            return root;
        }
        catch (ArgumentNullException ex) when (ex.ParamName is not null && ex.ParamName.Equals("source"))
            {
            throw new InvalidOperationException($"Conversion failed: Input source cannot be null. Parameter: {ex.ParamName}", ex);
        }
        catch (InvalidOperationException ex) when (ex.Source is not null && ex.Source.Equals("System.Collections.IDictionary"))
            {
            throw new InvalidOperationException($"Conversion failed: Unsupported element found in non-generic IDictionary.", ex);
        }
        catch (InvalidOperationException ex) when (ex.Source is not null && ex.Source.Equals("System.Collections.Generic.Dictionary`2"))
            {
            throw new InvalidOperationException($"Conversion failed: Unsupported Dictionary type encountered during XML conversion.", ex);
        }
        catch (InvalidOperationException ex) when (ex.Source is not null && ex.Source.Equals("System.Collections.Generic.KeyValuePair`2[]"))
            {
            throw new InvalidOperationException($"Conversion failed: Unsupported array of KeyValuePair encountered.", ex);
        }
        catch (InvalidOperationException ex) when (ex.Source is not null && ex.Source.Equals("System.Collections.IEnumerable"))
            {
            throw new InvalidOperationException($"Conversion failed: Unsupported IEnumerable element type found.", ex);
        }
        catch (InvalidOperationException ex) when (!string.IsNullOrWhiteSpace(ex.Message))
            {
            throw new InvalidOperationException($"Conversion failed: {ex.Message}", ex);
        }
        catch (Exception ex)
            {
            throw new InvalidOperationException($"Conversion failed due to an unexpected error: {ex.Message}", ex);
        }
    }
}