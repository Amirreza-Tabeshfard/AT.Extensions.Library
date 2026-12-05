using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsLastElementEqualExtensions
    {
    public static bool IsLastElementEqual(this XDocument left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this XElement left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this XNode left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this XContainer left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this XmlDocument left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this XmlElement left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this XmlNode left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this string left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this StringBuilder left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this char[] left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this byte[] left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this Stream left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this MemoryStream left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this TextReader left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this FileInfo left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this Uri left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this HttpResponseMessage left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this HttpContent left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this DirectoryInfo left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this JsonDocument left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    public static bool IsLastElementEqual(this object left, XNode right)
        {
        return IsLastElementEqualPrivate(left, right);
    }

    private static bool IsLastElementEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.Same(XmlComparisonRuntime.Last(XmlComparisonRuntime.ElementEntries(left)), XmlComparisonRuntime.Last(XmlComparisonRuntime.ElementEntries(right)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsLastElementEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsLastElementEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsLastElementEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsLastElementEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsLastElementEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsLastElementEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsLastElementEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsLastElementEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsLastElementEqual could not complete the requested XML operation.", exception);
        }
    }
}