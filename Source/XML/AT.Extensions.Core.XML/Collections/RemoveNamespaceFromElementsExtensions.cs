using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class RemoveNamespaceFromElementsExtensions
    {
    public static IEnumerable<string> RemoveNamespaceFromElements(this XDocument source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this XElement source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this XNode source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this XContainer source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this XmlDocument source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this XmlElement source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this XmlNode source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this string source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this StringBuilder source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this char[] source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this byte[] source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this Stream source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this MemoryStream source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this TextReader source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this FileInfo source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this Uri source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this HttpResponseMessage source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this HttpContent source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this DirectoryInfo source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this JsonDocument source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    public static IEnumerable<string> RemoveNamespaceFromElements(this object source)
        {
        return RemoveNamespaceFromElementsPrivate(source);
    }

    private static IEnumerable<string> RemoveNamespaceFromElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for RemoveNamespaceFromElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveNamespaceFromElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveNamespaceFromElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveNamespaceFromElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveNamespaceFromElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveNamespaceFromElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveNamespaceFromElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveNamespaceFromElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveNamespaceFromElements could not complete the requested XML operation.", exception);
        }
    }
}