using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Equal;

public static class EqualElementValuesExtensions
    {
    public static bool EqualElementValues(this XDocument left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this XElement left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this XNode left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this XContainer left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this XmlDocument left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this XmlElement left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this XmlNode left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this string left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this StringBuilder left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this char[] left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this byte[] left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this Stream left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this MemoryStream left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this TextReader left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this FileInfo left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this Uri left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this HttpResponseMessage left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this HttpContent left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this DirectoryInfo left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this JsonDocument left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    public static bool EqualElementValues(this object left, XNode right)
        {
        return EqualElementValuesPrivate(left, right);
    }

    private static bool EqualElementValuesPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.ElementValues(left), XmlComparisonRuntime.ElementValues(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EqualElementValues was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EqualElementValues is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EqualElementValues.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EqualElementValues.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EqualElementValues.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EqualElementValues completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EqualElementValues.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EqualElementValues could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EqualElementValues could not complete the requested XML operation.", exception);
        }
    }
}