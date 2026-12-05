using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class XmlElementsToTextExtensions
    {
    public static IEnumerable<string> XmlElementsToText(this XDocument source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this XElement source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this XNode source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this XContainer source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this XmlDocument source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this XmlElement source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this XmlNode source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this string source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this StringBuilder source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this char[] source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this byte[] source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this Stream source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this MemoryStream source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this TextReader source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this FileInfo source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this Uri source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this HttpResponseMessage source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this HttpContent source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this DirectoryInfo source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this JsonDocument source)
        {
        return XmlElementsToTextPrivate(source);
    }

    public static IEnumerable<string> XmlElementsToText(this object source)
        {
        return XmlElementsToTextPrivate(source);
    }

    private static IEnumerable<string> XmlElementsToTextPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0);

            String __LocalFunction0(XElement e)
                {
            return e.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for XmlElementsToText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to XmlElementsToText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for XmlElementsToText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for XmlElementsToText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during XmlElementsToText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before XmlElementsToText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by XmlElementsToText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation XmlElementsToText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("XmlElementsToText could not complete the requested XML operation.", exception);
        }
    }
}