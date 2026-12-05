using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateElementWithMetadataExtensions
    {
    public static XElement CreateElementWithMetadata(this string elementName, IReadOnlyDictionary<string, string> metadata, string? value = null)
        {
        return CreateElementWithMetadataPrivate(elementName, metadata, value);
    }

    public static XElement CreateElementWithMetadata(this StringBuilder elementName, IReadOnlyDictionary<string, string> metadata, string? value = null)
        {
        return CreateElementWithMetadataPrivate(elementName, metadata, value);
    }

    public static XElement CreateElementWithMetadata(this char[] elementName, IReadOnlyDictionary<string, string> metadata, string? value = null)
        {
        return CreateElementWithMetadataPrivate(elementName, metadata, value);
    }

    public static XElement CreateElementWithMetadata(this byte[] elementName, IReadOnlyDictionary<string, string> metadata, string? value = null)
        {
        return CreateElementWithMetadataPrivate(elementName, metadata, value);
    }

    public static XElement CreateElementWithMetadata(this XDocument elementName, IReadOnlyDictionary<string, string> metadata, string? value = null)
        {
        return CreateElementWithMetadataPrivate(elementName, metadata, value);
    }

    public static XElement CreateElementWithMetadata(this XElement elementName, IReadOnlyDictionary<string, string> metadata, string? value = null)
        {
        return CreateElementWithMetadataPrivate(elementName, metadata, value);
    }

    public static XElement CreateElementWithMetadata(this XmlDocument elementName, IReadOnlyDictionary<string, string> metadata, string? value = null)
        {
        return CreateElementWithMetadataPrivate(elementName, metadata, value);
    }

    public static XElement CreateElementWithMetadata(this XmlNode elementName, IReadOnlyDictionary<string, string> metadata, string? value = null)
        {
        return CreateElementWithMetadataPrivate(elementName, metadata, value);
    }

    public static XElement CreateElementWithMetadata(this Stream elementName, IReadOnlyDictionary<string, string> metadata, string? value = null)
        {
        return CreateElementWithMetadataPrivate(elementName, metadata, value);
    }

    public static XElement CreateElementWithMetadata(this MemoryStream elementName, IReadOnlyDictionary<string, string> metadata, string? value = null)
        {
        return CreateElementWithMetadataPrivate(elementName, metadata, value);
    }

    public static XElement CreateElementWithMetadata(this TextReader elementName, IReadOnlyDictionary<string, string> metadata, string? value = null)
        {
        return CreateElementWithMetadataPrivate(elementName, metadata, value);
    }

    public static XElement CreateElementWithMetadata(this FileInfo elementName, IReadOnlyDictionary<string, string> metadata, string? value = null)
        {
        return CreateElementWithMetadataPrivate(elementName, metadata, value);
    }

    public static XElement CreateElementWithMetadata(this Uri elementName, IReadOnlyDictionary<string, string> metadata, string? value = null)
        {
        return CreateElementWithMetadataPrivate(elementName, metadata, value);
    }

    public static XElement CreateElementWithMetadata(this object elementName, IReadOnlyDictionary<string, string> metadata, string? value = null)
        {
        return CreateElementWithMetadataPrivate(elementName, metadata, value);
    }

    private static XElement CreateElementWithMetadataPrivate(object? __xmlSource, IReadOnlyDictionary<string, string> metadata, string? value)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); ArgumentNullException.ThrowIfNull(metadata); return new XElement(elementName, metadata.Select(__LocalFunction0), value);

            XAttribute __LocalFunction0(KeyValuePair<String, String> pair)
                {
            return new XAttribute("meta-" + XmlConvert.EncodeLocalName(pair.Key), pair.Value);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateElementWithMetadata was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateElementWithMetadata is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateElementWithMetadata.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateElementWithMetadata.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateElementWithMetadata.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateElementWithMetadata completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateElementWithMetadata.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateElementWithMetadata could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateElementWithMetadata could not complete the requested XML operation.", exception);
        }
    }
}