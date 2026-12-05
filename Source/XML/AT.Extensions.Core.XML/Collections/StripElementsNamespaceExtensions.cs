using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class StripElementsNamespaceExtensions
    {
    public static IEnumerable<string> StripElementsNamespace(this XDocument source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this XElement source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this XNode source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this XContainer source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this XmlDocument source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this XmlElement source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this XmlNode source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this string source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this StringBuilder source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this char[] source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this byte[] source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this Stream source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this MemoryStream source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this TextReader source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this FileInfo source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this Uri source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this HttpResponseMessage source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this HttpContent source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this DirectoryInfo source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this JsonDocument source)
        {
        return StripElementsNamespacePrivate(source);
    }

    public static IEnumerable<string> StripElementsNamespace(this object source)
        {
        return StripElementsNamespacePrivate(source);
    }

    private static IEnumerable<string> StripElementsNamespacePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for StripElementsNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to StripElementsNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for StripElementsNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for StripElementsNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during StripElementsNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before StripElementsNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by StripElementsNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation StripElementsNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("StripElementsNamespace could not complete the requested XML operation.", exception);
        }
    }
}