using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareTextNodeCountExtensions
    {
    public static bool CompareTextNodeCount(this XDocument left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this XElement left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this XNode left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this XContainer left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this XmlDocument left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this XmlElement left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this XmlNode left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this string left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this StringBuilder left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this char[] left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this byte[] left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this Stream left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this MemoryStream left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this TextReader left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this FileInfo left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this Uri left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this HttpResponseMessage left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this HttpContent left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this DirectoryInfo left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this JsonDocument left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    public static bool CompareTextNodeCount(this object left, XNode right)
        {
        return CompareTextNodeCountPrivate(left, right);
    }

    private static bool CompareTextNodeCountPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.TextNodes(left).Count() == XmlComparisonRuntime.TextNodes(right).Count();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CompareTextNodeCount was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareTextNodeCount is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareTextNodeCount.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareTextNodeCount.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareTextNodeCount.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareTextNodeCount completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareTextNodeCount.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareTextNodeCount could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareTextNodeCount could not complete the requested XML operation.", exception);
        }
    }
}