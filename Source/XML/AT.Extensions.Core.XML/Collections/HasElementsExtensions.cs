using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class HasElementsExtensions
    {
    public static bool HasElements(this XDocument source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this XElement source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this XNode source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this XContainer source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this XmlDocument source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this XmlElement source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this XmlNode source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this string source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this StringBuilder source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this char[] source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this byte[] source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this Stream source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this MemoryStream source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this TextReader source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this FileInfo source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this Uri source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this HttpResponseMessage source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this HttpContent source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this DirectoryInfo source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this JsonDocument source)
        {
        return HasElementsPrivate(source);
    }

    public static bool HasElements(this object source)
        {
        return HasElementsPrivate(source);
    }

    private static bool HasElementsPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for HasElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasElements could not complete the requested XML operation.", exception);
        }
    }
}