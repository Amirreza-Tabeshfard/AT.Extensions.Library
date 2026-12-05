using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Equal;

public static class EqualAllNamespacesExtensions
    {
    public static bool EqualAllNamespaces(this XDocument left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this XElement left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this XNode left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this XContainer left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this XmlDocument left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this XmlElement left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this XmlNode left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this string left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this StringBuilder left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this char[] left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this byte[] left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this Stream left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this MemoryStream left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this TextReader left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this FileInfo left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this Uri left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this HttpResponseMessage left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this HttpContent left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this DirectoryInfo left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this JsonDocument left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    public static bool EqualAllNamespaces(this object left, XNode right)
        {
        return EqualAllNamespacesPrivate(left, right);
    }

    private static bool EqualAllNamespacesPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.NamespaceUris(left), XmlComparisonRuntime.NamespaceUris(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EqualAllNamespaces was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EqualAllNamespaces is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EqualAllNamespaces.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EqualAllNamespaces.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EqualAllNamespaces.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EqualAllNamespaces completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EqualAllNamespaces.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EqualAllNamespaces could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EqualAllNamespaces could not complete the requested XML operation.", exception);
        }
    }
}