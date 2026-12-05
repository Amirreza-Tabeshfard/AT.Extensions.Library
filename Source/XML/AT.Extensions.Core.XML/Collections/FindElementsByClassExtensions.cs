using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class FindElementsByClassExtensions
    {
    public static XElement? FindElementsByClass(this XDocument source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this XElement source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this XNode source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this XContainer source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this XmlDocument source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this XmlElement source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this XmlNode source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this string source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this StringBuilder source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this char[] source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this byte[] source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this Stream source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this MemoryStream source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this TextReader source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this FileInfo source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this Uri source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this HttpResponseMessage source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this HttpContent source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this DirectoryInfo source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this JsonDocument source)
        {
        return FindElementsByClassPrivate(source);
    }

    public static XElement? FindElementsByClass(this object source)
        {
        return FindElementsByClassPrivate(source);
    }

    private static XElement? FindElementsByClassPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).FirstOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for FindElementsByClass was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to FindElementsByClass is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for FindElementsByClass.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for FindElementsByClass.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during FindElementsByClass.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before FindElementsByClass completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by FindElementsByClass.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation FindElementsByClass could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("FindElementsByClass could not complete the requested XML operation.", exception);
        }
    }
}