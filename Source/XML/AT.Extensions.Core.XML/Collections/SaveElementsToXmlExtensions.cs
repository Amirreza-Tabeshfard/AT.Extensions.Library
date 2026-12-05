using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class SaveElementsToXmlExtensions
    {
    public static string SaveElementsToXml(this XDocument source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this XElement source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this XNode source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this XContainer source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this XmlDocument source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this XmlElement source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this XmlNode source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this string source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this StringBuilder source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this char[] source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this byte[] source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this Stream source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this MemoryStream source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this TextReader source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this FileInfo source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this Uri source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this HttpResponseMessage source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this HttpContent source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this DirectoryInfo source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this JsonDocument source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    public static string SaveElementsToXml(this object source)
        {
        return SaveElementsToXmlPrivate(source);
    }

    private static string SaveElementsToXmlPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for SaveElementsToXml was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to SaveElementsToXml is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for SaveElementsToXml.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for SaveElementsToXml.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during SaveElementsToXml.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before SaveElementsToXml completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by SaveElementsToXml.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation SaveElementsToXml could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("SaveElementsToXml could not complete the requested XML operation.", exception);
        }
    }
}