using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsFirstElementEqualExtensions
    {
    public static bool IsFirstElementEqual(this XDocument left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this XElement left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this XNode left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this XContainer left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this XmlDocument left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this XmlElement left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this XmlNode left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this string left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this StringBuilder left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this char[] left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this byte[] left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this Stream left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this MemoryStream left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this TextReader left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this FileInfo left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this Uri left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this HttpResponseMessage left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this HttpContent left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this DirectoryInfo left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this JsonDocument left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    public static bool IsFirstElementEqual(this object left, XNode right)
        {
        return IsFirstElementEqualPrivate(left, right);
    }

    private static bool IsFirstElementEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.Same(XmlComparisonRuntime.First(XmlComparisonRuntime.ElementEntries(left)), XmlComparisonRuntime.First(XmlComparisonRuntime.ElementEntries(right)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsFirstElementEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsFirstElementEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsFirstElementEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsFirstElementEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsFirstElementEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsFirstElementEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsFirstElementEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsFirstElementEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsFirstElementEqual could not complete the requested XML operation.", exception);
        }
    }
}