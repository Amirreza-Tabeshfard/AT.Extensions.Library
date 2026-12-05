using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Equal;

public static class EqualAttributeValuesExtensions
    {
    public static bool EqualAttributeValues(this XDocument left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this XElement left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this XNode left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this XContainer left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this XmlDocument left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this XmlElement left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this XmlNode left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this string left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this StringBuilder left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this char[] left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this byte[] left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this Stream left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this MemoryStream left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this TextReader left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this FileInfo left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this Uri left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this HttpResponseMessage left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this HttpContent left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this DirectoryInfo left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this JsonDocument left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    public static bool EqualAttributeValues(this object left, XNode right)
        {
        return EqualAttributeValuesPrivate(left, right);
    }

    private static bool EqualAttributeValuesPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.AttributeValues(left), XmlComparisonRuntime.AttributeValues(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EqualAttributeValues was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EqualAttributeValues is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EqualAttributeValues.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EqualAttributeValues.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EqualAttributeValues.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EqualAttributeValues completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EqualAttributeValues.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EqualAttributeValues could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EqualAttributeValues could not complete the requested XML operation.", exception);
        }
    }
}