using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class LastElementOrDefaultExtensions
    {
    public static XElement? LastElementOrDefault(this XDocument source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this XElement source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this XNode source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this XContainer source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this XmlDocument source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this XmlElement source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this XmlNode source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this string source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this StringBuilder source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this char[] source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this byte[] source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this Stream source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this MemoryStream source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this TextReader source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this FileInfo source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this Uri source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this HttpResponseMessage source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this HttpContent source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this DirectoryInfo source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this JsonDocument source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    public static XElement? LastElementOrDefault(this object source)
        {
        return LastElementOrDefaultPrivate(source);
    }

    private static XElement? LastElementOrDefaultPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).LastOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for LastElementOrDefault was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LastElementOrDefault is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LastElementOrDefault.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LastElementOrDefault.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LastElementOrDefault.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LastElementOrDefault completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LastElementOrDefault.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LastElementOrDefault could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LastElementOrDefault could not complete the requested XML operation.", exception);
        }
    }
}