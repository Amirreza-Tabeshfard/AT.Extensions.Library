using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlNamespaceConsistencyExtensions
    {
    public static bool ValidateXmlNamespaceConsistency(this XDocument source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this XElement source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this XNode source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this XContainer source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this XmlDocument source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this XmlElement source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this XmlNode source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this string source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this StringBuilder source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this char[] source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this byte[] source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this Stream source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this MemoryStream source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this TextReader source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this FileInfo source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this Uri source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this HttpResponseMessage source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this HttpContent source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this DirectoryInfo source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this JsonDocument source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    public static bool ValidateXmlNamespaceConsistency(this object source)
        {
        return ValidateXmlNamespaceConsistencyPrivate(source);
    }

    private static bool ValidateXmlNamespaceConsistencyPrivate(object? __xmlSource)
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
            return e.Name.Namespace == XNamespace.None || e.GetDefaultNamespace() == e.Name.Namespace || e.GetPrefixOfNamespace(e.Name.Namespace) is not null;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlNamespaceConsistency was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlNamespaceConsistency is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlNamespaceConsistency.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlNamespaceConsistency.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlNamespaceConsistency.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlNamespaceConsistency completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlNamespaceConsistency.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlNamespaceConsistency could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlNamespaceConsistency could not complete the requested XML operation.", exception);
        }
    }
}