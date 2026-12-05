using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareAttributesByKeyExtensions
    {
    public static bool CompareAttributesByKey(this XDocument left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this XElement left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this XNode left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this XContainer left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this XmlDocument left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this XmlElement left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this XmlNode left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this string left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this StringBuilder left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this char[] left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this byte[] left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this Stream left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this MemoryStream left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this TextReader left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this FileInfo left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this Uri left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this HttpResponseMessage left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this HttpContent left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this DirectoryInfo left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this JsonDocument left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    public static bool CompareAttributesByKey(this object left, XNode right)
        {
        return CompareAttributesByKeyPrivate(left, right);
    }

    private static bool CompareAttributesByKeyPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.AttributeEntries(left), XmlComparisonRuntime.AttributeEntries(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CompareAttributesByKey was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareAttributesByKey is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareAttributesByKey.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareAttributesByKey.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareAttributesByKey.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareAttributesByKey completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareAttributesByKey.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareAttributesByKey could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareAttributesByKey could not complete the requested XML operation.", exception);
        }
    }
}