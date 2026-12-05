using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareLastTextNodeExtensions
    {
    public static bool CompareLastTextNode(this XDocument left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this XElement left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this XNode left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this XContainer left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this XmlDocument left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this XmlElement left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this XmlNode left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this string left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this StringBuilder left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this char[] left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this byte[] left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this Stream left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this MemoryStream left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this TextReader left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this FileInfo left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this Uri left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this HttpResponseMessage left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this HttpContent left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this DirectoryInfo left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this JsonDocument left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    public static bool CompareLastTextNode(this object left, XNode right)
        {
        return CompareLastTextNodePrivate(left, right);
    }

    private static bool CompareLastTextNodePrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.Same(XmlComparisonRuntime.Last(XmlComparisonRuntime.TextValues(left)), XmlComparisonRuntime.Last(XmlComparisonRuntime.TextValues(right)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CompareLastTextNode was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareLastTextNode is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareLastTextNode.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareLastTextNode.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareLastTextNode.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareLastTextNode completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareLastTextNode.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareLastTextNode could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareLastTextNode could not complete the requested XML operation.", exception);
        }
    }
}