using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsAttributesByKeyEqualExtensions
    {
    public static bool IsAttributesByKeyEqual(this XDocument left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this XElement left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this XNode left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this XContainer left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this XmlDocument left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this XmlElement left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this XmlNode left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this string left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this StringBuilder left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this char[] left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this byte[] left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this Stream left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this MemoryStream left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this TextReader left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this FileInfo left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this Uri left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this HttpResponseMessage left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this HttpContent left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this DirectoryInfo left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this JsonDocument left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    public static bool IsAttributesByKeyEqual(this object left, XNode right)
        {
        return IsAttributesByKeyEqualPrivate(left, right);
    }

    private static bool IsAttributesByKeyEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.AttributeEntries(left), XmlComparisonRuntime.AttributeEntries(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsAttributesByKeyEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsAttributesByKeyEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsAttributesByKeyEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsAttributesByKeyEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsAttributesByKeyEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsAttributesByKeyEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsAttributesByKeyEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsAttributesByKeyEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsAttributesByKeyEqual could not complete the requested XML operation.", exception);
        }
    }
}