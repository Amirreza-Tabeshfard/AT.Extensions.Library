using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class XmlToCollectionExtensions
    {
    public static string XmlToCollection(this XDocument source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this XElement source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this XNode source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this XContainer source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this XmlDocument source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this XmlElement source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this XmlNode source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this string source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this StringBuilder source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this char[] source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this byte[] source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this Stream source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this MemoryStream source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this TextReader source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this FileInfo source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this Uri source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this HttpResponseMessage source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this HttpContent source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this DirectoryInfo source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this JsonDocument source)
        {
        return XmlToCollectionPrivate(source);
    }

    public static string XmlToCollection(this object source)
        {
        return XmlToCollectionPrivate(source);
    }

    private static string XmlToCollectionPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for XmlToCollection was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to XmlToCollection is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for XmlToCollection.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for XmlToCollection.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during XmlToCollection.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before XmlToCollection completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by XmlToCollection.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation XmlToCollection could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("XmlToCollection could not complete the requested XML operation.", exception);
        }
    }
}