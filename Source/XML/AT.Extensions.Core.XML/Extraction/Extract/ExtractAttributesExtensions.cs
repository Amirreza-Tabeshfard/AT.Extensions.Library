using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Extract;

public static class ExtractAttributesExtensions
    {
    public static IEnumerable<XAttribute> ExtractAttributes(this XDocument source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this XElement source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this XNode source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this XContainer source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this XmlDocument source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this XmlElement source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this XmlNode source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this string source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this StringBuilder source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this char[] source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this byte[] source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this Stream source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this MemoryStream source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this TextReader source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this FileInfo source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this Uri source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this HttpResponseMessage source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this HttpContent source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this DirectoryInfo source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this JsonDocument source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    public static IEnumerable<XAttribute> ExtractAttributes(this object source, string attributeName)
        {
        return ExtractAttributesPrivate(source, attributeName);
    }

    private static IEnumerable<XAttribute> ExtractAttributesPrivate(object? __xmlSource, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).SelectMany(__LocalFunction1);

            Boolean __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName) is not null;
            }
            IEnumerable<XAttribute> __LocalFunction1(XElement e)
                {
            return e.Attributes();
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ExtractAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ExtractAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ExtractAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ExtractAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ExtractAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ExtractAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ExtractAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ExtractAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ExtractAttributes could not complete the requested XML operation.", exception);
        }
    }
}