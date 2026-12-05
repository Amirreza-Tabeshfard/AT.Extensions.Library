using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlAttributeMatchesDictionaryExtensions
    {
    public static bool ValidateXmlAttributeMatchesDictionary(this XDocument source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this XElement source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this XNode source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this XContainer source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this XmlDocument source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this XmlElement source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this XmlNode source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this string source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this StringBuilder source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this char[] source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this byte[] source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this Stream source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this MemoryStream source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this TextReader source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this FileInfo source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this Uri source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this HttpResponseMessage source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this HttpContent source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this DirectoryInfo source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this JsonDocument source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    public static bool ValidateXmlAttributeMatchesDictionary(this object source, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlAttributeMatchesDictionaryPrivate(source, attributeName, dictionary);
    }

    private static bool ValidateXmlAttributeMatchesDictionaryPrivate(object? __xmlSource, string attributeName, IReadOnlyDictionary<string, string> dictionary)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source);
            var value = source.Attribute(attributeName)?.Value;
            return value is not null && dictionary.TryGetValue(attributeName, out var expected) && string.Equals(value, expected, StringComparison.Ordinal);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlAttributeMatchesDictionary was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlAttributeMatchesDictionary is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlAttributeMatchesDictionary.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlAttributeMatchesDictionary.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlAttributeMatchesDictionary.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlAttributeMatchesDictionary completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlAttributeMatchesDictionary.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlAttributeMatchesDictionary could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlAttributeMatchesDictionary could not complete the requested XML operation.", exception);
        }
    }
}