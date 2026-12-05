using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class AppendAttributesExtensions
    {
    public static XElement AppendAttributes(this XDocument source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this XElement source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this XNode source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this XContainer source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this XmlDocument source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this XmlElement source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this XmlNode source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this string source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this StringBuilder source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this char[] source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this byte[] source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this Stream source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this MemoryStream source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this TextReader source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this FileInfo source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this Uri source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this HttpResponseMessage source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this HttpContent source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this DirectoryInfo source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this JsonDocument source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    public static XElement AppendAttributes(this object source, IEnumerable<XAttribute> attributes)
        {
        return AppendAttributesPrivate(source, attributes);
    }

    private static XElement AppendAttributesPrivate(object? __xmlSource, IEnumerable<XAttribute> attributes)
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
            ArgumentNullException.ThrowIfNull(attributes);
            foreach (var attribute in attributes) source.SetAttributeValue(attribute.Name, attribute.Value);
            return source;

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for AppendAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to AppendAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for AppendAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for AppendAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during AppendAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before AppendAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by AppendAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation AppendAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("AppendAttributes could not complete the requested XML operation.", exception);
        }
    }
}