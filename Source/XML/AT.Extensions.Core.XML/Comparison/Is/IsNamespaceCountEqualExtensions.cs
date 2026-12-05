using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsNamespaceCountEqualExtensions
    {
    public static bool IsNamespaceCountEqual(this XDocument left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this XElement left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this XNode left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this XContainer left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this XmlDocument left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this XmlElement left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this XmlNode left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this string left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this StringBuilder left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this char[] left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this byte[] left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this Stream left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this MemoryStream left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this TextReader left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this FileInfo left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this Uri left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this HttpResponseMessage left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this HttpContent left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this DirectoryInfo left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this JsonDocument left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    public static bool IsNamespaceCountEqual(this object left, XNode right)
        {
        return IsNamespaceCountEqualPrivate(left, right);
    }

    private static bool IsNamespaceCountEqualPrivate(object? __xmlSource, XNode right)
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
            throw new InvalidOperationException("A required argument for IsNamespaceCountEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsNamespaceCountEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsNamespaceCountEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsNamespaceCountEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsNamespaceCountEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsNamespaceCountEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsNamespaceCountEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsNamespaceCountEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsNamespaceCountEqual could not complete the requested XML operation.", exception);
        }
    }
}