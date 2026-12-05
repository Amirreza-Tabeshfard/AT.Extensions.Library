using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsAttributeCountEqualExtensions
    {
    public static bool IsAttributeCountEqual(this XDocument left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this XElement left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this XNode left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this XContainer left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this XmlDocument left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this XmlElement left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this XmlNode left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this string left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this StringBuilder left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this char[] left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this byte[] left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this Stream left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this MemoryStream left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this TextReader left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this FileInfo left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this Uri left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this HttpResponseMessage left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this HttpContent left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this DirectoryInfo left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this JsonDocument left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    public static bool IsAttributeCountEqual(this object left, XNode right)
        {
        return IsAttributeCountEqualPrivate(left, right);
    }

    private static bool IsAttributeCountEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.Attributes(left).Count() == XmlComparisonRuntime.Attributes(right).Count();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsAttributeCountEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsAttributeCountEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsAttributeCountEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsAttributeCountEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsAttributeCountEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsAttributeCountEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsAttributeCountEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsAttributeCountEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsAttributeCountEqual could not complete the requested XML operation.", exception);
        }
    }
}