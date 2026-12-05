using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class XmlElementsToStringListExtensions
    {
    public static string XmlElementsToStringList(this XDocument source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this XElement source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this XNode source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this XContainer source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this XmlDocument source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this XmlElement source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this XmlNode source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this string source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this StringBuilder source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this char[] source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this byte[] source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this Stream source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this MemoryStream source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this TextReader source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this FileInfo source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this Uri source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this HttpResponseMessage source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this HttpContent source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this DirectoryInfo source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this JsonDocument source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    public static string XmlElementsToStringList(this object source)
        {
        return XmlElementsToStringListPrivate(source);
    }

    private static string XmlElementsToStringListPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return string.Concat(XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0));

            String __LocalFunction0(XElement e)
                {
            return e.ToString(SaveOptions.DisableFormatting);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for XmlElementsToStringList was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to XmlElementsToStringList is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for XmlElementsToStringList.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for XmlElementsToStringList.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during XmlElementsToStringList.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before XmlElementsToStringList completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by XmlElementsToStringList.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation XmlElementsToStringList could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("XmlElementsToStringList could not complete the requested XML operation.", exception);
        }
    }
}