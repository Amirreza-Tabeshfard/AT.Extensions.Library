using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class HasAnyElementsExtensions
    {
    public static bool HasAnyElements(this XDocument source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this XElement source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this XNode source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this XContainer source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this XmlDocument source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this XmlElement source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this XmlNode source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this string source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this StringBuilder source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this char[] source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this byte[] source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this Stream source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this MemoryStream source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this TextReader source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this FileInfo source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this Uri source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this HttpResponseMessage source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this HttpContent source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this DirectoryInfo source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this JsonDocument source)
        {
        return HasAnyElementsPrivate(source);
    }

    public static bool HasAnyElements(this object source)
        {
        return HasAnyElementsPrivate(source);
    }

    private static bool HasAnyElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for HasAnyElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasAnyElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasAnyElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasAnyElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasAnyElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasAnyElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasAnyElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasAnyElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasAnyElements could not complete the requested XML operation.", exception);
        }
    }
}