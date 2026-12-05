using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsDeepEqualityEqualExtensions
    {
    public static bool IsDeepEqualityEqual(this XDocument left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this XElement left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this XNode left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this XContainer left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this XmlDocument left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this XmlElement left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this XmlNode left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this string left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this StringBuilder left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this char[] left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this byte[] left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this Stream left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this MemoryStream left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this TextReader left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this FileInfo left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this Uri left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this HttpResponseMessage left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this HttpContent left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this DirectoryInfo left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this JsonDocument left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    public static bool IsDeepEqualityEqual(this object left, XNode right)
        {
        return IsDeepEqualityEqualPrivate(left, right);
    }

    private static bool IsDeepEqualityEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XNode.DeepEquals(left, right);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsDeepEqualityEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsDeepEqualityEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsDeepEqualityEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsDeepEqualityEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsDeepEqualityEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsDeepEqualityEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsDeepEqualityEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsDeepEqualityEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsDeepEqualityEqual could not complete the requested XML operation.", exception);
        }
    }
}