using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class AnyElementsExtensions
    {
    public static bool AnyElements(this XDocument source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this XElement source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this XNode source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this XContainer source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this XmlDocument source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this XmlElement source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this XmlNode source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this string source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this StringBuilder source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this char[] source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this byte[] source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this Stream source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this MemoryStream source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this TextReader source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this FileInfo source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this Uri source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this HttpResponseMessage source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this HttpContent source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this DirectoryInfo source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this JsonDocument source)
        {
        return AnyElementsPrivate(source);
    }

    public static bool AnyElements(this object source)
        {
        return AnyElementsPrivate(source);
    }

    private static bool AnyElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for AnyElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AnyElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AnyElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AnyElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AnyElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AnyElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AnyElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AnyElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AnyElements could not complete the requested XML operation.", exception);
        }
    }
}