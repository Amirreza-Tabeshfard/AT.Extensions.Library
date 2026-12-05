using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithReplacementsExtensions
    {
    public static XElement CreateElementWithReplacements(this string elementName, string value, IReadOnlyDictionary<string, string> replacements)
        {
        return CreateElementWithReplacementsPrivate(elementName, value, replacements);
    }

    public static XElement CreateElementWithReplacements(this StringBuilder elementName, string value, IReadOnlyDictionary<string, string> replacements)
        {
        return CreateElementWithReplacementsPrivate(elementName, value, replacements);
    }

    public static XElement CreateElementWithReplacements(this char[] elementName, string value, IReadOnlyDictionary<string, string> replacements)
        {
        return CreateElementWithReplacementsPrivate(elementName, value, replacements);
    }

    public static XElement CreateElementWithReplacements(this byte[] elementName, string value, IReadOnlyDictionary<string, string> replacements)
        {
        return CreateElementWithReplacementsPrivate(elementName, value, replacements);
    }

    public static XElement CreateElementWithReplacements(this XDocument elementName, string value, IReadOnlyDictionary<string, string> replacements)
        {
        return CreateElementWithReplacementsPrivate(elementName, value, replacements);
    }

    public static XElement CreateElementWithReplacements(this XElement elementName, string value, IReadOnlyDictionary<string, string> replacements)
        {
        return CreateElementWithReplacementsPrivate(elementName, value, replacements);
    }

    public static XElement CreateElementWithReplacements(this XmlDocument elementName, string value, IReadOnlyDictionary<string, string> replacements)
        {
        return CreateElementWithReplacementsPrivate(elementName, value, replacements);
    }

    public static XElement CreateElementWithReplacements(this XmlNode elementName, string value, IReadOnlyDictionary<string, string> replacements)
        {
        return CreateElementWithReplacementsPrivate(elementName, value, replacements);
    }

    public static XElement CreateElementWithReplacements(this Stream elementName, string value, IReadOnlyDictionary<string, string> replacements)
        {
        return CreateElementWithReplacementsPrivate(elementName, value, replacements);
    }

    public static XElement CreateElementWithReplacements(this MemoryStream elementName, string value, IReadOnlyDictionary<string, string> replacements)
        {
        return CreateElementWithReplacementsPrivate(elementName, value, replacements);
    }

    public static XElement CreateElementWithReplacements(this TextReader elementName, string value, IReadOnlyDictionary<string, string> replacements)
        {
        return CreateElementWithReplacementsPrivate(elementName, value, replacements);
    }

    public static XElement CreateElementWithReplacements(this FileInfo elementName, string value, IReadOnlyDictionary<string, string> replacements)
        {
        return CreateElementWithReplacementsPrivate(elementName, value, replacements);
    }

    public static XElement CreateElementWithReplacements(this Uri elementName, string value, IReadOnlyDictionary<string, string> replacements)
        {
        return CreateElementWithReplacementsPrivate(elementName, value, replacements);
    }

    public static XElement CreateElementWithReplacements(this object elementName, string value, IReadOnlyDictionary<string, string> replacements)
        {
        return CreateElementWithReplacementsPrivate(elementName, value, replacements);
    }

    private static XElement CreateElementWithReplacementsPrivate(object? __xmlSource, string value, IReadOnlyDictionary<string, string> replacements)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(value); ArgumentNullException.ThrowIfNull(replacements); foreach (var pair in replacements) value = value.Replace(pair.Key, pair.Value, StringComparison.Ordinal); return new XElement(elementName, value);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithReplacements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithReplacements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithReplacements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithReplacements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithReplacements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithReplacements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithReplacements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithReplacements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithReplacements could not complete the requested XML operation.", exception);
        }
    }
}