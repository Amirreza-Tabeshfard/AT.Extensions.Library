using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsTextNodeValuesEqualExtensions
    {
    public static bool IsTextNodeValuesEqual(this XDocument left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this XElement left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this XNode left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this XContainer left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this XmlDocument left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this XmlElement left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this XmlNode left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this string left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this StringBuilder left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this char[] left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this byte[] left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this Stream left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this MemoryStream left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this TextReader left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this FileInfo left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this Uri left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this HttpResponseMessage left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this HttpContent left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this DirectoryInfo left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this JsonDocument left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    public static bool IsTextNodeValuesEqual(this object left, XNode right)
        {
        return IsTextNodeValuesEqualPrivate(left, right);
    }

    private static bool IsTextNodeValuesEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.TextValues(left), XmlComparisonRuntime.TextValues(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsTextNodeValuesEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsTextNodeValuesEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsTextNodeValuesEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsTextNodeValuesEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsTextNodeValuesEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsTextNodeValuesEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsTextNodeValuesEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsTextNodeValuesEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsTextNodeValuesEqual could not complete the requested XML operation.", exception);
        }
    }
}