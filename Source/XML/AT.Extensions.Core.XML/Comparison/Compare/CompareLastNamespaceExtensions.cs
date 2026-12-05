using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareLastNamespaceExtensions
    {
    public static bool CompareLastNamespace(this XDocument left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this XElement left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this XNode left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this XContainer left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this XmlDocument left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this XmlElement left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this XmlNode left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this string left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this StringBuilder left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this char[] left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this byte[] left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this Stream left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this MemoryStream left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this TextReader left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this FileInfo left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this Uri left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this HttpResponseMessage left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this HttpContent left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this DirectoryInfo left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this JsonDocument left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    public static bool CompareLastNamespace(this object left, XNode right)
        {
        return CompareLastNamespacePrivate(left, right);
    }

    private static bool CompareLastNamespacePrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.Same(XmlComparisonRuntime.Last(XmlComparisonRuntime.NamespaceUris(left)), XmlComparisonRuntime.Last(XmlComparisonRuntime.NamespaceUris(right)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CompareLastNamespace was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareLastNamespace is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareLastNamespace.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareLastNamespace.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareLastNamespace.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareLastNamespace completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareLastNamespace.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareLastNamespace could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareLastNamespace could not complete the requested XML operation.", exception);
        }
    }
}