using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyElementHasCommentExtensions
    {
    public static bool VerifyElementHasComment(this XDocument source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this XElement source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this XNode source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this XContainer source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this XmlDocument source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this XmlElement source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this XmlNode source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this string source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this StringBuilder source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this char[] source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this byte[] source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this Stream source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this MemoryStream source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this TextReader source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this FileInfo source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this Uri source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this HttpResponseMessage source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this HttpContent source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this DirectoryInfo source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this JsonDocument source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    public static bool VerifyElementHasComment(this object source)
        {
        return VerifyElementHasCommentPrivate(source);
    }

    private static bool VerifyElementHasCommentPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.DescendantNodes().OfType<XComment>().Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyElementHasComment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyElementHasComment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyElementHasComment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyElementHasComment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyElementHasComment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyElementHasComment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyElementHasComment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyElementHasComment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyElementHasComment could not complete the requested XML operation.", exception);
        }
    }
}