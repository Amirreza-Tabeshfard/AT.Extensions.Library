using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Validate;

public static class ValidateXmlContainsSpecificCommentExtensions
    {
    public static bool ValidateXmlContainsSpecificComment(this object source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this XDocument source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this XElement source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this XNode source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this XContainer source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this XmlDocument source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this XmlElement source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this XmlNode source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this string source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this StringBuilder source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this char[] source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this byte[] source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this Stream source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this MemoryStream source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this TextReader source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this FileInfo source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this DirectoryInfo source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this Uri source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this HttpResponseMessage source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this HttpContent source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this JsonDocument source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    public static bool ValidateXmlContainsSpecificComment(this IEnumerable<XElement> source, string expectedText)
        {
        return ValidateXmlContainsSpecificCommentPrivate(source, expectedText);
    }

    private static bool ValidateXmlContainsSpecificCommentPrivate(object? __xmlSource, string expectedText)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.DescendantNodes().OfType<XComment>().Any(__LocalFunction0);

            Boolean __LocalFunction0(XComment comment)
                {
            return comment.Value.Contains(expectedText, StringComparison.Ordinal);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ValidateXmlContainsSpecificComment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ValidateXmlContainsSpecificComment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ValidateXmlContainsSpecificComment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ValidateXmlContainsSpecificComment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ValidateXmlContainsSpecificComment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ValidateXmlContainsSpecificComment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ValidateXmlContainsSpecificComment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ValidateXmlContainsSpecificComment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ValidateXmlContainsSpecificComment could not complete the requested XML operation.", exception);
        }
    }
}