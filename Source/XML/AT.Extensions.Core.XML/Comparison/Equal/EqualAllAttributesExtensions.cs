using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Equal;

public static class EqualAllAttributesExtensions
    {
    public static bool EqualAllAttributes(this XDocument left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this XElement left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this XNode left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this XContainer left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this XmlDocument left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this XmlElement left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this XmlNode left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this string left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this StringBuilder left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this char[] left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this byte[] left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this Stream left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this MemoryStream left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this TextReader left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this FileInfo left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this Uri left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this HttpResponseMessage left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this HttpContent left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this DirectoryInfo left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this JsonDocument left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    public static bool EqualAllAttributes(this object left, XNode right)
        {
        return EqualAllAttributesPrivate(left, right);
    }

    private static bool EqualAllAttributesPrivate(object? __xmlSource, XNode right)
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
            throw new InvalidOperationException("A required argument for EqualAllAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EqualAllAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EqualAllAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EqualAllAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EqualAllAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EqualAllAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EqualAllAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EqualAllAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EqualAllAttributes could not complete the requested XML operation.", exception);
        }
    }
}