using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementFromKeyValuePairsExtensions
    {
    public static XElement CreateElementFromKeyValuePairs(this IEnumerable<KeyValuePair<string, string>> values, string elementName = "root")
        {
        return CreateElementFromKeyValuePairsPrivate(values, elementName);
    }

    public static XElement CreateElementFromKeyValuePairs(this Dictionary<string, string> values, string elementName = "root")
        {
        return CreateElementFromKeyValuePairsPrivate(values, elementName);
    }

    public static XElement CreateElementFromKeyValuePairs(this IDictionary<string, string> values, string elementName = "root")
        {
        return CreateElementFromKeyValuePairsPrivate(values, elementName);
    }

    public static XElement CreateElementFromKeyValuePairs(this IReadOnlyDictionary<string, string> values, string elementName = "root")
        {
        return CreateElementFromKeyValuePairsPrivate(values, elementName);
    }

    public static XElement CreateElementFromKeyValuePairs(this List<KeyValuePair<string, string>> values, string elementName = "root")
        {
        return CreateElementFromKeyValuePairsPrivate(values, elementName);
    }

    public static XElement CreateElementFromKeyValuePairs(this KeyValuePair<string, string>[] values, string elementName = "root")
        {
        return CreateElementFromKeyValuePairsPrivate(values, elementName);
    }

    public static XElement CreateElementFromKeyValuePairs(this object values, string elementName = "root")
        {
        return CreateElementFromKeyValuePairsPrivate(values, elementName);
    }

    private static XElement CreateElementFromKeyValuePairsPrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var values = __xmlSource as IEnumerable<KeyValuePair<string, string>>;
            if (values is null)
                {
                if (__xmlSource is IDictionary<string, string> __dictionary) values = __dictionary;
                else throw new ArgumentException("The input cannot be converted to a sequence of key-value pairs.", nameof(__xmlSource));
            }
            ArgumentNullException.ThrowIfNull(values); if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(values); return new XElement(elementName, values.Select(__LocalFunction0));

            XElement __LocalFunction0(KeyValuePair<String, String> pair)
                {
            return new XElement(XmlConvert.EncodeLocalName(pair.Key), pair.Value);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementFromKeyValuePairs was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementFromKeyValuePairs is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementFromKeyValuePairs.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementFromKeyValuePairs.", exception);
        }
        catch (UnauthorizedAccessException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("Access to a required XML resource was denied.", exception);
        }
        catch (FileNotFoundException exception) when (!String.IsNullOrWhiteSpace(exception.FileName))
            {
            throw new InvalidOperationException("A required XML source file could not be found.", exception);
        }
        catch (IOException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("An input or output operation failed during CreateElementFromKeyValuePairs.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementFromKeyValuePairs completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementFromKeyValuePairs.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementFromKeyValuePairs could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementFromKeyValuePairs could not complete the requested XML operation.", exception);
        }
    }
}