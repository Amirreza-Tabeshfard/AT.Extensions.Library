using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class DoForEachElementExtensions
    {
    public static IEnumerable<XElement> DoForEachElement(this XDocument source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this XElement source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this XNode source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this XContainer source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this XmlDocument source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this XmlElement source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this XmlNode source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this string source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this StringBuilder source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this char[] source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this byte[] source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this Stream source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this MemoryStream source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this TextReader source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this FileInfo source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this Uri source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this HttpResponseMessage source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this HttpContent source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this DirectoryInfo source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this JsonDocument source)
        {
        return DoForEachElementPrivate(source);
    }

    public static IEnumerable<XElement> DoForEachElement(this object source)
        {
        return DoForEachElementPrivate(source);
    }

    private static IEnumerable<XElement> DoForEachElementPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for DoForEachElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to DoForEachElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for DoForEachElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for DoForEachElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during DoForEachElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before DoForEachElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by DoForEachElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation DoForEachElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("DoForEachElement could not complete the requested XML operation.", exception);
        }
    }
}