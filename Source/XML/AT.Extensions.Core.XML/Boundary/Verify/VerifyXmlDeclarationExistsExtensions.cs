using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Verify;

public static class VerifyXmlDeclarationExistsExtensions
    {
    public static bool VerifyXmlDeclarationExists(this object source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this XDocument source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this XElement source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this XNode source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this XContainer source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this XmlDocument source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this XmlElement source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this XmlNode source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this string source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this StringBuilder source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this char[] source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this byte[] source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this Stream source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this MemoryStream source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this TextReader source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this FileInfo source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this DirectoryInfo source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this Uri source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this HttpResponseMessage source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this HttpContent source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this JsonDocument source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    public static bool VerifyXmlDeclarationExists(this IEnumerable<XElement> source)
        {
        return VerifyXmlDeclarationExistsPrivate(source);
    }

    private static bool VerifyXmlDeclarationExistsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            var value = XmlExtensionRuntime.ValueOf(source);
            var document = XmlExtensionRuntime.ToDocument(source);
            return document.Declaration is not null;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for VerifyXmlDeclarationExists was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to VerifyXmlDeclarationExists is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for VerifyXmlDeclarationExists.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for VerifyXmlDeclarationExists.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during VerifyXmlDeclarationExists.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before VerifyXmlDeclarationExists completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by VerifyXmlDeclarationExists.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation VerifyXmlDeclarationExists could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("VerifyXmlDeclarationExists could not complete the requested XML operation.", exception);
        }
    }
}