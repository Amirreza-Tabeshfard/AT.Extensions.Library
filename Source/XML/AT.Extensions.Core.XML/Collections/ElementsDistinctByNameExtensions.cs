using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsDistinctByNameExtensions
    {
    public static HashSet<XElement> ElementsDistinctByName(this XDocument source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this XElement source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this XNode source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this XContainer source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this XmlDocument source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this XmlElement source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this XmlNode source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this string source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this StringBuilder source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this char[] source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this byte[] source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this Stream source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this MemoryStream source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this TextReader source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this FileInfo source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this Uri source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this HttpResponseMessage source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this HttpContent source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this DirectoryInfo source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this JsonDocument source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByName(this object source)
        {
        return ElementsDistinctByNamePrivate(source);
    }

    private static HashSet<XElement> ElementsDistinctByNamePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return new HashSet<XElement>(XmlExtensionRuntime.AllElements(source).GroupBy(__LocalFunction0).Select(__LocalFunction1));

            String __LocalFunction0(XElement e)
                {
            return e.ToString(SaveOptions.DisableFormatting);
            }
            XElement __LocalFunction1(IGrouping<String, XElement> g)
                {
            return new XElement(g.First());
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsDistinctByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsDistinctByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsDistinctByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsDistinctByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsDistinctByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsDistinctByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsDistinctByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsDistinctByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsDistinctByName could not complete the requested XML operation.", exception);
        }
    }
}