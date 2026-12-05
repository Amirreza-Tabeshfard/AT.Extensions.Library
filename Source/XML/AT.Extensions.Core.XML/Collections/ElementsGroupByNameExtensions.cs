using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsGroupByNameExtensions
    {
    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this XDocument source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this XElement source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this XNode source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this XContainer source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this XmlDocument source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this XmlElement source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this XmlNode source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this string source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this StringBuilder source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this char[] source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this byte[] source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this Stream source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this MemoryStream source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this TextReader source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this FileInfo source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this Uri source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this HttpResponseMessage source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this HttpContent source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this DirectoryInfo source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this JsonDocument source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    public static IEnumerable<IGrouping<string, XElement>> ElementsGroupByName(this object source, string elementName)
        {
        return ElementsGroupByNamePrivate(source, elementName);
    }

    private static IEnumerable<IGrouping<string, XElement>> ElementsGroupByNamePrivate(object? __xmlSource, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).GroupBy(__LocalFunction0, StringComparer.OrdinalIgnoreCase);

            String __LocalFunction0(XElement e)
                {
            return e.Name.LocalName;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsGroupByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsGroupByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsGroupByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsGroupByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsGroupByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsGroupByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsGroupByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsGroupByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsGroupByName could not complete the requested XML operation.", exception);
        }
    }
}