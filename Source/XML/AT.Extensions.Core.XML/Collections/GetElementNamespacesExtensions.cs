using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class GetElementNamespacesExtensions
    {
    public static IEnumerable<string> GetElementNamespaces(this XDocument source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this XElement source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this XNode source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this XContainer source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this XmlDocument source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this XmlElement source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this XmlNode source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this string source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this StringBuilder source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this char[] source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this byte[] source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this Stream source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this MemoryStream source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this TextReader source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this FileInfo source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this Uri source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this HttpResponseMessage source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this HttpContent source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this DirectoryInfo source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this JsonDocument source)
        {
        return GetElementNamespacesPrivate(source);
    }

    public static IEnumerable<string> GetElementNamespaces(this object source)
        {
        return GetElementNamespacesPrivate(source);
    }

    private static IEnumerable<string> GetElementNamespacesPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for GetElementNamespaces was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementNamespaces is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementNamespaces.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementNamespaces.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementNamespaces.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementNamespaces completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementNamespaces.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementNamespaces could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementNamespaces could not complete the requested XML operation.", exception);
        }
    }
}