using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Comparison.Has;

public static class HasEmptyElementsExtensions
    {
    public static bool HasEmptyElements(this XDocument source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this XElement source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this XNode source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this XContainer source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this XmlDocument source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this XmlElement source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this XmlNode source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this string source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this StringBuilder source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this char[] source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this byte[] source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this Stream source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this MemoryStream source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this TextReader source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this FileInfo source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this Uri source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this HttpResponseMessage source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this HttpContent source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this DirectoryInfo source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this JsonDocument source)
        {
        return HasEmptyElementsPrivate(source);
    }

    public static bool HasEmptyElements(this object source)
        {
        return HasEmptyElementsPrivate(source);
    }

    private static bool HasEmptyElementsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); return XmlExtensionRuntime.AllElements(source).Any(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return !e.HasElements && string.IsNullOrWhiteSpace(e.Value);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for HasEmptyElements was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to HasEmptyElements is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for HasEmptyElements.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for HasEmptyElements.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during HasEmptyElements.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before HasEmptyElements completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by HasEmptyElements.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation HasEmptyElements could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("HasEmptyElements could not complete the requested XML operation.", exception);
        }
    }
}