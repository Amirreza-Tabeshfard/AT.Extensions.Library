using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareLastChildElementExtensions
    {
    public static bool CompareLastChildElement(this XDocument left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this XElement left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this XNode left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this XContainer left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this XmlDocument left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this XmlElement left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this XmlNode left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this string left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this StringBuilder left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this char[] left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this byte[] left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this Stream left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this MemoryStream left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this TextReader left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this FileInfo left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this Uri left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this HttpResponseMessage left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this HttpContent left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this DirectoryInfo left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this JsonDocument left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    public static bool CompareLastChildElement(this object left, XNode right)
        {
        return CompareLastChildElementPrivate(left, right);
    }

    private static bool CompareLastChildElementPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.Same(XmlComparisonRuntime.Last(XmlComparisonRuntime.ChildEntries(left)), XmlComparisonRuntime.Last(XmlComparisonRuntime.ChildEntries(right)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CompareLastChildElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareLastChildElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareLastChildElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareLastChildElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareLastChildElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareLastChildElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareLastChildElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareLastChildElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareLastChildElement could not complete the requested XML operation.", exception);
        }
    }
}