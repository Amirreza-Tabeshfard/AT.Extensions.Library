using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlAgainstAnotherXmlExtensions
    {
    public static bool ValidateXmlAgainstAnotherXml(this object source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this XDocument source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this XElement source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this XNode source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this XContainer source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this XmlDocument source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this XmlElement source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this XmlNode source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this string source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this StringBuilder source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this char[] source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this byte[] source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this Stream source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this MemoryStream source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this TextReader source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this FileInfo source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this DirectoryInfo source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this Uri source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this HttpResponseMessage source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this HttpContent source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this JsonDocument source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    public static bool ValidateXmlAgainstAnotherXml(this IEnumerable<XElement> source, XDocument comparisonDocument)
        {
        return ValidateXmlAgainstAnotherXmlPrivate(source, comparisonDocument);
    }

    private static bool ValidateXmlAgainstAnotherXmlPrivate(object? __xmlSource, XDocument comparisonDocument)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return XNode.DeepEquals(document, comparisonDocument);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlAgainstAnotherXml was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlAgainstAnotherXml is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlAgainstAnotherXml.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlAgainstAnotherXml.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlAgainstAnotherXml.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlAgainstAnotherXml completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlAgainstAnotherXml.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlAgainstAnotherXml could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlAgainstAnotherXml could not complete the requested XML operation.", exception);
        }
    }
}