using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsGroupByAttributeExtensions
    {
    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this XDocument source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this XElement source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this XNode source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this XContainer source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this XmlDocument source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this XmlElement source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this XmlNode source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this string source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this StringBuilder source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this char[] source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this byte[] source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this Stream source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this MemoryStream source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this TextReader source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this FileInfo source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this Uri source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this HttpResponseMessage source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this HttpContent source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this DirectoryInfo source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this JsonDocument source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttribute(this object source, string attributeName)
        {
        return ElementsGroupByAttributePrivate(source, attributeName);
    }

    private static IEnumerable<IGrouping<string, XElement>> ElementsGroupByAttributePrivate(object? __xmlSource, string attributeName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).GroupBy(__LocalFunction0, StringComparer.OrdinalIgnoreCase);

            String? __LocalFunction0(XElement e)
                {
            return e.Attribute(attributeName)?.Value ?? string.Empty;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsGroupByAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsGroupByAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsGroupByAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsGroupByAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsGroupByAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsGroupByAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsGroupByAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsGroupByAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsGroupByAttribute could not complete the requested XML operation.", exception);
        }
    }
}