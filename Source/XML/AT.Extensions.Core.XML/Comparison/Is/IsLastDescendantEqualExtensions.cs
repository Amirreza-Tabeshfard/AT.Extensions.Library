using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsLastDescendantEqualExtensions
    {
    public static bool IsLastDescendantEqual(this XDocument left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this XElement left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this XNode left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this XContainer left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this XmlDocument left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this XmlElement left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this XmlNode left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this string left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this StringBuilder left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this char[] left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this byte[] left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this Stream left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this MemoryStream left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this TextReader left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this FileInfo left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this Uri left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this HttpResponseMessage left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this HttpContent left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this DirectoryInfo left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this JsonDocument left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    public static bool IsLastDescendantEqual(this object left, XNode right)
        {
        return IsLastDescendantEqualPrivate(left, right);
    }

    private static bool IsLastDescendantEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.Same(XmlComparisonRuntime.Last(XmlComparisonRuntime.DescendantEntries(left)), XmlComparisonRuntime.Last(XmlComparisonRuntime.DescendantEntries(right)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsLastDescendantEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsLastDescendantEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsLastDescendantEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsLastDescendantEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsLastDescendantEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsLastDescendantEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsLastDescendantEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsLastDescendantEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsLastDescendantEqual could not complete the requested XML operation.", exception);
        }
    }
}