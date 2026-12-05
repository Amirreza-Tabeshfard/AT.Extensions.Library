using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Compare;

public static class CompareLastCommentExtensions
    {
    public static bool CompareLastComment(this XDocument left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this XElement left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this XNode left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this XContainer left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this XmlDocument left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this XmlElement left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this XmlNode left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this string left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this StringBuilder left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this char[] left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this byte[] left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this Stream left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this MemoryStream left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this TextReader left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this FileInfo left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this Uri left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this HttpResponseMessage left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this HttpContent left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this DirectoryInfo left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this JsonDocument left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    public static bool CompareLastComment(this object left, XNode right)
        {
        return CompareLastCommentPrivate(left, right);
    }

    private static bool CompareLastCommentPrivate(object? __xmlSource, XNode right)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var left = __xmlSource as XNode;
            if (left is null) left = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(left);
            ArgumentNullException.ThrowIfNull(right);
            return XmlComparisonRuntime.Same(XmlComparisonRuntime.Last(XmlComparisonRuntime.CommentValues(left)), XmlComparisonRuntime.Last(XmlComparisonRuntime.CommentValues(right)));

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CompareLastComment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CompareLastComment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CompareLastComment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CompareLastComment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CompareLastComment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CompareLastComment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CompareLastComment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CompareLastComment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CompareLastComment could not complete the requested XML operation.", exception);
        }
    }
}