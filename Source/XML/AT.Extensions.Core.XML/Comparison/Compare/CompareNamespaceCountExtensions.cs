using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareNamespaceCountExtensions
    {
    public static bool CompareNamespaceCount(this XDocument left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this XElement left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this XNode left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this XContainer left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this XmlDocument left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this XmlElement left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this XmlNode left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this string left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this StringBuilder left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this char[] left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this byte[] left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this Stream left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this MemoryStream left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this TextReader left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this FileInfo left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this Uri left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this HttpResponseMessage left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this HttpContent left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this DirectoryInfo left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this JsonDocument left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    public static bool CompareNamespaceCount(this object left, XNode right)
        {
        return CompareNamespaceCountPrivate(left, right);
    }

    private static bool CompareNamespaceCountPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.NamespaceUris(left).Count() == XmlComparisonRuntime.NamespaceUris(right).Count();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CompareNamespaceCount was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareNamespaceCount is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareNamespaceCount.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareNamespaceCount.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareNamespaceCount.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareNamespaceCount completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareNamespaceCount.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareNamespaceCount could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareNamespaceCount could not complete the requested XML operation.", exception);
        }
    }
}