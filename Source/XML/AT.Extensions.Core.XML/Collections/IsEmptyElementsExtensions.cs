using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class IsEmptyElementsExtensions
    {
    public static bool IsEmptyElements(this XDocument source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this XElement source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this XNode source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this XContainer source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this XmlDocument source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this XmlElement source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this XmlNode source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this string source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this StringBuilder source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this char[] source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this byte[] source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this Stream source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this MemoryStream source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this TextReader source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this FileInfo source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this Uri source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this HttpResponseMessage source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this HttpContent source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this DirectoryInfo source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this JsonDocument source)
        {
        return IsEmptyElementsPrivate(source);
    }

    public static bool IsEmptyElements(this object source)
        {
        return IsEmptyElementsPrivate(source);
    }

    private static bool IsEmptyElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return !XmlExtensionRuntime.AllElements(source).Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for IsEmptyElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to IsEmptyElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for IsEmptyElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for IsEmptyElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during IsEmptyElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before IsEmptyElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by IsEmptyElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation IsEmptyElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("IsEmptyElements could not complete the requested XML operation.", exception);
        }
    }
}