using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsLastNamespaceEqualExtensions
    {
    public static bool IsLastNamespaceEqual(this XDocument left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this XElement left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this XNode left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this XContainer left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this XmlDocument left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this XmlElement left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this XmlNode left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this string left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this StringBuilder left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this char[] left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this byte[] left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this Stream left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this MemoryStream left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this TextReader left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this FileInfo left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this Uri left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this HttpResponseMessage left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this HttpContent left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this DirectoryInfo left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this JsonDocument left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    public static bool IsLastNamespaceEqual(this object left, XNode right)
        {
        return IsLastNamespaceEqualPrivate(left, right);
    }

    private static bool IsLastNamespaceEqualPrivate(object? __xmlSource, XNode right)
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
            throw new InvalidOperationException("A required argument for IsLastNamespaceEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsLastNamespaceEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsLastNamespaceEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsLastNamespaceEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsLastNamespaceEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsLastNamespaceEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsLastNamespaceEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsLastNamespaceEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsLastNamespaceEqual could not complete the requested XML operation.", exception);
        }
    }
}