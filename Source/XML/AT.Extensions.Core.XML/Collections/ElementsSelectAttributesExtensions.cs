using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsSelectAttributesExtensions
    {
    public static IEnumerable<XAttribute> ElementsSelectAttributes(this XDocument source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this XElement source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this XNode source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this XContainer source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this XmlDocument source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this XmlElement source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this XmlNode source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this string source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this StringBuilder source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this char[] source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this byte[] source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this Stream source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this MemoryStream source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this TextReader source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this FileInfo source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this Uri source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this HttpResponseMessage source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this HttpContent source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this DirectoryInfo source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this JsonDocument source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    public static IEnumerable<XAttribute> ElementsSelectAttributes(this object source)
        {
        return ElementsSelectAttributesPrivate(source);
    }

    private static IEnumerable<XAttribute> ElementsSelectAttributesPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).SelectMany(__LocalFunction0);

            IEnumerable<XAttribute> __LocalFunction0(XElement e)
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
            throw new InvalidOperationException("A required argument for ElementsSelectAttributes was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsSelectAttributes is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsSelectAttributes.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsSelectAttributes.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsSelectAttributes.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsSelectAttributes completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsSelectAttributes.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsSelectAttributes could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsSelectAttributes could not complete the requested XML operation.", exception);
        }
    }
}