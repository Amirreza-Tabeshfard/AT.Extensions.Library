using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsSiblingElementsEqualExtensions
    {
    public static bool IsSiblingElementsEqual(this XDocument left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this XElement left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this XNode left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this XContainer left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this XmlDocument left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this XmlElement left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this XmlNode left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this string left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this StringBuilder left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this char[] left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this byte[] left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this Stream left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this MemoryStream left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this TextReader left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this FileInfo left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this Uri left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this HttpResponseMessage left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this HttpContent left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this DirectoryInfo left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this JsonDocument left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    public static bool IsSiblingElementsEqual(this object left, XNode right)
        {
        return IsSiblingElementsEqualPrivate(left, right);
    }

    private static bool IsSiblingElementsEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.SiblingEntries(left), XmlComparisonRuntime.SiblingEntries(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsSiblingElementsEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsSiblingElementsEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsSiblingElementsEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsSiblingElementsEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsSiblingElementsEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsSiblingElementsEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsSiblingElementsEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsSiblingElementsEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsSiblingElementsEqual could not complete the requested XML operation.", exception);
        }
    }
}