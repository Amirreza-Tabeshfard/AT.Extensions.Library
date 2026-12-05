using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsSiblingValuesEqualExtensions
    {
    public static bool IsSiblingValuesEqual(this XDocument left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this XElement left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this XNode left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this XContainer left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this XmlDocument left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this XmlElement left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this XmlNode left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this string left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this StringBuilder left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this char[] left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this byte[] left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this Stream left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this MemoryStream left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this TextReader left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this FileInfo left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this Uri left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this HttpResponseMessage left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this HttpContent left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this DirectoryInfo left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this JsonDocument left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    public static bool IsSiblingValuesEqual(this object left, XNode right)
        {
        return IsSiblingValuesEqualPrivate(left, right);
    }

    private static bool IsSiblingValuesEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSequence(XmlComparisonRuntime.SiblingValues(left), XmlComparisonRuntime.SiblingValues(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsSiblingValuesEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsSiblingValuesEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsSiblingValuesEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsSiblingValuesEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsSiblingValuesEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsSiblingValuesEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsSiblingValuesEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsSiblingValuesEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsSiblingValuesEqual could not complete the requested XML operation.", exception);
        }
    }
}