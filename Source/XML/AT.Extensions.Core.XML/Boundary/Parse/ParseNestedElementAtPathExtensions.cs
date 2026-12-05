using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Parse;

public static class ParseNestedElementAtPathExtensions
    {
    public static XElement? ParseNestedElementAtPath(this XDocument source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this XElement source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this XNode source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this XContainer source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this XmlDocument source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this XmlElement source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this XmlNode source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this string source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this StringBuilder source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this char[] source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this byte[] source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this Stream source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this MemoryStream source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this TextReader source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this FileInfo source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this Uri source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this HttpResponseMessage source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this HttpContent source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this DirectoryInfo source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this JsonDocument source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    public static XElement? ParseNestedElementAtPath(this object source, string path)
        {
        return ParseNestedElementAtPathPrivate(source, path);
    }

    private static XElement? ParseNestedElementAtPathPrivate(object? __xmlSource, string path)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XElement;
            if (source is null)
                {
                var __document = XmlExtensionRuntime.ToDocument(__xmlSource);
                source = __document.Root;
                if (source is null) throw new InvalidOperationException("The XML input does not contain a root element.");
            }
            ArgumentNullException.ThrowIfNull(source);
            return source.DescendantsAndSelf().FirstOrDefault(__LocalFunction0) is null ? null : new XElement(source.DescendantsAndSelf().FirstOrDefault(__LocalFunction1));

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == path;
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Name.LocalName == path;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ParseNestedElementAtPath was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ParseNestedElementAtPath is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ParseNestedElementAtPath.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ParseNestedElementAtPath.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ParseNestedElementAtPath.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ParseNestedElementAtPath completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ParseNestedElementAtPath.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ParseNestedElementAtPath could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ParseNestedElementAtPath could not complete the requested XML operation.", exception);
        }
    }
}