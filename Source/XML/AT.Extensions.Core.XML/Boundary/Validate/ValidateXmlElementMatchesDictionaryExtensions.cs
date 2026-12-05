using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlElementMatchesDictionaryExtensions
    {
    public static bool ValidateXmlElementMatchesDictionary(this XDocument source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this XElement source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this XNode source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this XContainer source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this XmlDocument source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this XmlElement source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this XmlNode source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this string source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this StringBuilder source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this char[] source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this byte[] source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this Stream source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this MemoryStream source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this TextReader source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this FileInfo source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this Uri source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this HttpResponseMessage source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this HttpContent source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this DirectoryInfo source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this JsonDocument source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    public static bool ValidateXmlElementMatchesDictionary(this object source, IReadOnlyDictionary<string, string> dictionary)
        {
        return ValidateXmlElementMatchesDictionaryPrivate(source, dictionary);
    }

    private static bool ValidateXmlElementMatchesDictionaryPrivate(object? __xmlSource, IReadOnlyDictionary<string, string> dictionary)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            var document = XmlExtensionRuntime.ToDocument(source);
            return XmlExtensionRuntime.AllElements(document).All(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return dictionary.TryGetValue(e.Name.LocalName, out var expected) && string.Equals(e.Value, expected, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlElementMatchesDictionary was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlElementMatchesDictionary is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlElementMatchesDictionary.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlElementMatchesDictionary.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlElementMatchesDictionary.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlElementMatchesDictionary completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlElementMatchesDictionary.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlElementMatchesDictionary could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlElementMatchesDictionary could not complete the requested XML operation.", exception);
        }
    }
}