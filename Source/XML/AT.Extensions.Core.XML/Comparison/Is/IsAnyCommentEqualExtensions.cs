using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Is;

public static class IsAnyCommentEqualExtensions
    {
    public static bool IsAnyCommentEqual(this XDocument left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this XElement left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this XNode left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this XContainer left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this XmlDocument left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this XmlElement left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this XmlNode left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this string left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this StringBuilder left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this char[] left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this byte[] left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this Stream left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this MemoryStream left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this TextReader left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this FileInfo left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this Uri left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this HttpResponseMessage left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this HttpContent left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this DirectoryInfo left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this JsonDocument left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    public static bool IsAnyCommentEqual(this object left, XNode right)
        {
        return IsAnyCommentEqualPrivate(left, right);
    }

    private static bool IsAnyCommentEqualPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.HasCommon(XmlComparisonRuntime.CommentValues(left), XmlComparisonRuntime.CommentValues(right));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsAnyCommentEqual was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsAnyCommentEqual is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsAnyCommentEqual.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsAnyCommentEqual.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsAnyCommentEqual.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsAnyCommentEqual completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsAnyCommentEqual.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsAnyCommentEqual could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsAnyCommentEqual could not complete the requested XML operation.", exception);
        }
    }
}