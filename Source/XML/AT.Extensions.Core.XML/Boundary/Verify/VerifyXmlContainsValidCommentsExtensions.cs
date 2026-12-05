using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyXmlContainsValidCommentsExtensions
    {
    public static bool VerifyXmlContainsValidComments(this XDocument source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this XElement source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this XNode source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this XContainer source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this XmlDocument source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this XmlElement source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this XmlNode source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this string source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this StringBuilder source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this char[] source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this byte[] source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this Stream source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this MemoryStream source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this TextReader source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this FileInfo source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this Uri source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this HttpResponseMessage source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this HttpContent source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this DirectoryInfo source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this JsonDocument source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    public static bool VerifyXmlContainsValidComments(this object source)
        {
        return VerifyXmlContainsValidCommentsPrivate(source);
    }

    private static bool VerifyXmlContainsValidCommentsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for VerifyXmlContainsValidComments was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyXmlContainsValidComments is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyXmlContainsValidComments.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyXmlContainsValidComments.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyXmlContainsValidComments.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyXmlContainsValidComments completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyXmlContainsValidComments.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyXmlContainsValidComments could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyXmlContainsValidComments could not complete the requested XML operation.", exception);
        }
    }
}