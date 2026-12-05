using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareFirstTextNodeExtensions
    {
    public static bool CompareFirstTextNode(this XDocument left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this XElement left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this XNode left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this XContainer left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this XmlDocument left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this XmlElement left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this XmlNode left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this string left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this StringBuilder left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this char[] left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this byte[] left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this Stream left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this MemoryStream left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this TextReader left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this FileInfo left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this Uri left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this HttpResponseMessage left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this HttpContent left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this DirectoryInfo left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this JsonDocument left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    public static bool CompareFirstTextNode(this object left, XNode right)
        {
        return CompareFirstTextNodePrivate(left, right);
    }

    private static bool CompareFirstTextNodePrivate(object? __xmlSource, XNode right)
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
            throw new InvalidOperationException("A required argument for CompareFirstTextNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareFirstTextNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareFirstTextNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareFirstTextNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareFirstTextNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareFirstTextNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareFirstTextNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareFirstTextNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareFirstTextNode could not complete the requested XML operation.", exception);
        }
    }
}