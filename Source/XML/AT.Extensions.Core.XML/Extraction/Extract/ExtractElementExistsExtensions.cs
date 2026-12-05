using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractElementExistsExtensions
    {
    public static bool ExtractElementExists(this XDocument source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this XElement source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this XNode source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this XContainer source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this XmlDocument source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this XmlElement source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this XmlNode source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this string source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this StringBuilder source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this char[] source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this byte[] source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this Stream source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this MemoryStream source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this TextReader source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this FileInfo source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this Uri source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this HttpResponseMessage source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this HttpContent source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this DirectoryInfo source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this JsonDocument source)
        {
        return ExtractElementExistsPrivate(source);
    }

    public static bool ExtractElementExists(this object source)
        {
        return ExtractElementExistsPrivate(source);
    }

    private static bool ExtractElementExistsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractElementExists was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractElementExists is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractElementExists.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractElementExists.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractElementExists.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractElementExists completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractElementExists.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractElementExists could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractElementExists could not complete the requested XML operation.", exception);
        }
    }
}