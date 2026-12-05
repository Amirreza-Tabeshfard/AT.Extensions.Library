using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsSortedCommentsEqualExtensions
    {
    public static bool IsSortedCommentsEqual(this XDocument left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this XElement left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this XNode left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this XContainer left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this XmlDocument left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this XmlElement left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this XmlNode left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this string left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this StringBuilder left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this char[] left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this byte[] left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this Stream left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this MemoryStream left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this TextReader left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this FileInfo left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this Uri left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this HttpResponseMessage left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this HttpContent left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this DirectoryInfo left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this JsonDocument left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    public static bool IsSortedCommentsEqual(this object left, XNode right)
        {
        return IsSortedCommentsEqualPrivate(left, right);
    }

    private static bool IsSortedCommentsEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.SameSortedSequence(XmlComparisonRuntime.CommentValues(left), XmlComparisonRuntime.CommentValues(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsSortedCommentsEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsSortedCommentsEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsSortedCommentsEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsSortedCommentsEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsSortedCommentsEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsSortedCommentsEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsSortedCommentsEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsSortedCommentsEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsSortedCommentsEqual could not complete the requested XML operation.", exception);
        }
    }
}