using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareDescendantNamesExtensions
    {
    public static bool CompareDescendantNames(this XDocument left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this XElement left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this XNode left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this XContainer left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this XmlDocument left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this XmlElement left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this XmlNode left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this string left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this StringBuilder left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this char[] left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this byte[] left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this Stream left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this MemoryStream left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this TextReader left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this FileInfo left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this Uri left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this HttpResponseMessage left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this HttpContent left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this DirectoryInfo left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this JsonDocument left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    public static bool CompareDescendantNames(this object left, XNode right)
        {
        return CompareDescendantNamesPrivate(left, right);
    }

    private static bool CompareDescendantNamesPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.DescendantNames(left), XmlComparisonRuntime.DescendantNames(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CompareDescendantNames was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareDescendantNames is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareDescendantNames.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareDescendantNames.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareDescendantNames.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareDescendantNames completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareDescendantNames.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareDescendantNames could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareDescendantNames could not complete the requested XML operation.", exception);
        }
    }
}