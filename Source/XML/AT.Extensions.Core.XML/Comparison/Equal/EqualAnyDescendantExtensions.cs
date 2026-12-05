using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Equal;

public static class EqualAnyDescendantExtensions
    {
    public static bool EqualAnyDescendant(this XDocument left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this XElement left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this XNode left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this XContainer left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this XmlDocument left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this XmlElement left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this XmlNode left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this string left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this StringBuilder left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this char[] left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this byte[] left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this Stream left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this MemoryStream left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this TextReader left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this FileInfo left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this Uri left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this HttpResponseMessage left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this HttpContent left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this DirectoryInfo left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this JsonDocument left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    public static bool EqualAnyDescendant(this object left, XNode right)
        {
        return EqualAnyDescendantPrivate(left, right);
    }

    private static bool EqualAnyDescendantPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.HasCommon(XmlComparisonRuntime.DescendantEntries(left), XmlComparisonRuntime.DescendantEntries(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EqualAnyDescendant was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EqualAnyDescendant is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EqualAnyDescendant.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EqualAnyDescendant.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EqualAnyDescendant.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EqualAnyDescendant completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EqualAnyDescendant.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EqualAnyDescendant could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EqualAnyDescendant could not complete the requested XML operation.", exception);
        }
    }
}