using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsChildElementNamesEqualExtensions
    {
    public static bool IsChildElementNamesEqual(this XDocument left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this XElement left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this XNode left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this XContainer left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this XmlDocument left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this XmlElement left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this XmlNode left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this string left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this StringBuilder left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this char[] left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this byte[] left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this Stream left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this MemoryStream left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this TextReader left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this FileInfo left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this Uri left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this HttpResponseMessage left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this HttpContent left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this DirectoryInfo left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this JsonDocument left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    public static bool IsChildElementNamesEqual(this object left, XNode right)
        {
        return IsChildElementNamesEqualPrivate(left, right);
    }

    private static bool IsChildElementNamesEqualPrivate(object? __xmlSource, XNode right)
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
            throw new InvalidOperationException("A required argument for IsChildElementNamesEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsChildElementNamesEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsChildElementNamesEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsChildElementNamesEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsChildElementNamesEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsChildElementNamesEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsChildElementNamesEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsChildElementNamesEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsChildElementNamesEqual could not complete the requested XML operation.", exception);
        }
    }
}