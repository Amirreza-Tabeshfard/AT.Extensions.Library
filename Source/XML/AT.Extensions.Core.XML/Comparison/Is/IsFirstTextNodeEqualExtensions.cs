using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsFirstTextNodeEqualExtensions
    {
    public static bool IsFirstTextNodeEqual(this XDocument left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this XElement left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this XNode left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this XContainer left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this XmlDocument left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this XmlElement left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this XmlNode left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this string left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this StringBuilder left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this char[] left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this byte[] left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this Stream left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this MemoryStream left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this TextReader left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this FileInfo left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this Uri left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this HttpResponseMessage left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this HttpContent left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this DirectoryInfo left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this JsonDocument left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    public static bool IsFirstTextNodeEqual(this object left, XNode right)
        {
        return IsFirstTextNodeEqualPrivate(left, right);
    }

    private static bool IsFirstTextNodeEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.Same(XmlComparisonRuntime.First(XmlComparisonRuntime.TextValues(left)), XmlComparisonRuntime.First(XmlComparisonRuntime.TextValues(right)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsFirstTextNodeEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsFirstTextNodeEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsFirstTextNodeEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsFirstTextNodeEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsFirstTextNodeEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsFirstTextNodeEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsFirstTextNodeEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsFirstTextNodeEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsFirstTextNodeEqual could not complete the requested XML operation.", exception);
        }
    }
}