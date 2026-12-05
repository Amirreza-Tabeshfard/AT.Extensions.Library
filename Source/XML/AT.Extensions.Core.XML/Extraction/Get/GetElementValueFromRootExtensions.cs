using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Get;

public static class GetElementValueFromRootExtensions
    {
    public static string? GetElementValueFromRoot(this XDocument source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this XElement source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this XNode source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this XContainer source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this XmlDocument source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this XmlElement source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this XmlNode source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this string source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this StringBuilder source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this char[] source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this byte[] source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this Stream source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this MemoryStream source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this TextReader source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this FileInfo source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this Uri source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this HttpResponseMessage source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this HttpContent source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this DirectoryInfo source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this JsonDocument source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    public static string? GetElementValueFromRoot(this object source, string? elementName = null)
        {
        return GetElementValueFromRootPrivate(source, elementName);
    }

    private static string? GetElementValueFromRootPrivate(object? __xmlSource, string? elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source); var root = source is XDocument document ? document.Root : source as XElement; if (root is null) return null; return string.IsNullOrWhiteSpace(elementName) ? root.Value : root.Descendants().FirstOrDefault(__LocalFunction0)?.Value;

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for GetElementValueFromRoot was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to GetElementValueFromRoot is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for GetElementValueFromRoot.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for GetElementValueFromRoot.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during GetElementValueFromRoot.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before GetElementValueFromRoot completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by GetElementValueFromRoot.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation GetElementValueFromRoot could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("GetElementValueFromRoot could not complete the requested XML operation.", exception);
        }
    }
}