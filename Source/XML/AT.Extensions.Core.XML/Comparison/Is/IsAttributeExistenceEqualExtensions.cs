using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsAttributeExistenceEqualExtensions
    {
    public static bool IsAttributeExistenceEqual(this XDocument left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this XElement left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this XNode left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this XContainer left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this XmlDocument left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this XmlElement left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this XmlNode left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this string left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this StringBuilder left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this char[] left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this byte[] left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this Stream left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this MemoryStream left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this TextReader left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this FileInfo left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this Uri left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this HttpResponseMessage left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this HttpContent left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this DirectoryInfo left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this JsonDocument left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    public static bool IsAttributeExistenceEqual(this object left, XNode right)
        {
        return IsAttributeExistenceEqualPrivate(left, right);
    }

    private static bool IsAttributeExistenceEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.Attributes(left).Any() == XmlComparisonRuntime.Attributes(right).Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsAttributeExistenceEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsAttributeExistenceEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsAttributeExistenceEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsAttributeExistenceEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsAttributeExistenceEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsAttributeExistenceEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsAttributeExistenceEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsAttributeExistenceEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsAttributeExistenceEqual could not complete the requested XML operation.", exception);
        }
    }
}