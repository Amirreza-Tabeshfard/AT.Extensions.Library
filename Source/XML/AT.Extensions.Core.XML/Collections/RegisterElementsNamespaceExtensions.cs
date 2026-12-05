using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class RegisterElementsNamespaceExtensions
    {
    public static IEnumerable<string> RegisterElementsNamespace(this XDocument source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this XElement source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this XNode source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this XContainer source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this XmlDocument source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this XmlElement source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this XmlNode source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this string source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this StringBuilder source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this char[] source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this byte[] source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this Stream source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this MemoryStream source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this TextReader source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this FileInfo source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this Uri source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this HttpResponseMessage source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this HttpContent source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this DirectoryInfo source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this JsonDocument source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> RegisterElementsNamespace(this object source)
        {
        return RegisterElementsNamespacePrivate(source);
    }

    private static IEnumerable<string> RegisterElementsNamespacePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0);

            String __LocalFunction0(XElement e)
                {
            return e.Name.NamespaceName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RegisterElementsNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RegisterElementsNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RegisterElementsNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RegisterElementsNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RegisterElementsNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RegisterElementsNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RegisterElementsNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RegisterElementsNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RegisterElementsNamespace could not complete the requested XML operation.", exception);
        }
    }
}