using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateNamespaceExtensions
    {
    public static bool ValidateNamespace(this XDocument source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this XElement source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this XNode source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this XContainer source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this XmlDocument source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this XmlElement source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this XmlNode source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this string source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this StringBuilder source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this char[] source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this byte[] source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this Stream source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this MemoryStream source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this TextReader source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this FileInfo source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this Uri source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this HttpResponseMessage source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this HttpContent source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this DirectoryInfo source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this JsonDocument source)
        {
        return ValidateNamespacePrivate(source);
    }

    public static bool ValidateNamespace(this object source)
        {
        return ValidateNamespacePrivate(source);
    }

    private static bool ValidateNamespacePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = source is XElement element ? element.Value : (source as XDocument)?.Root?.Value ?? string.Empty;
            return XmlExtensionRuntime.AllElements(source).Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.NamespaceName.Length > 0;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateNamespace could not complete the requested XML operation.", exception);
        }
    }
}