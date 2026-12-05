using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Equal;

public static class EqualNamespaceNamesExtensions
    {
    public static bool EqualNamespaceNames(this XDocument left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this XElement left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this XNode left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this XContainer left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this XmlDocument left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this XmlElement left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this XmlNode left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this string left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this StringBuilder left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this char[] left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this byte[] left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this Stream left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this MemoryStream left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this TextReader left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this FileInfo left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this Uri left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this HttpResponseMessage left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this HttpContent left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this DirectoryInfo left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this JsonDocument left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    public static bool EqualNamespaceNames(this object left, XNode right)
        {
        return EqualNamespaceNamesPrivate(left, right);
    }

    private static bool EqualNamespaceNamesPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.NamespaceUris(left), XmlComparisonRuntime.NamespaceUris(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EqualNamespaceNames was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EqualNamespaceNames is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EqualNamespaceNames.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EqualNamespaceNames.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EqualNamespaceNames.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EqualNamespaceNames completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EqualNamespaceNames.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EqualNamespaceNames could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EqualNamespaceNames could not complete the requested XML operation.", exception);
        }
    }
}