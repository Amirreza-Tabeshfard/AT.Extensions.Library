using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareChildElementNamesExtensions
    {
    public static bool CompareChildElementNames(this XDocument left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this XElement left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this XNode left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this XContainer left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this XmlDocument left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this XmlElement left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this XmlNode left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this string left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this StringBuilder left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this char[] left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this byte[] left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this Stream left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this MemoryStream left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this TextReader left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this FileInfo left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this Uri left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this HttpResponseMessage left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this HttpContent left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this DirectoryInfo left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this JsonDocument left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    public static bool CompareChildElementNames(this object left, XNode right)
        {
        return CompareChildElementNamesPrivate(left, right);
    }

    private static bool CompareChildElementNamesPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.ChildNames(left), XmlComparisonRuntime.ChildNames(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CompareChildElementNames was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareChildElementNames is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareChildElementNames.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareChildElementNames.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareChildElementNames.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareChildElementNames completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareChildElementNames.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareChildElementNames could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareChildElementNames could not complete the requested XML operation.", exception);
        }
    }
}