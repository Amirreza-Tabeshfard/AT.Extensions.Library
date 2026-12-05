using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsDistinctByValueExtensions
    {
    public static HashSet<XElement> ElementsDistinctByValue(this XDocument source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this XElement source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this XNode source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this XContainer source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this XmlDocument source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this XmlElement source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this XmlNode source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this string source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this StringBuilder source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this char[] source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this byte[] source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this Stream source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this MemoryStream source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this TextReader source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this FileInfo source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this Uri source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this HttpResponseMessage source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this HttpContent source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this DirectoryInfo source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this JsonDocument source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByValue(this object source)
        {
        return ElementsDistinctByValuePrivate(source);
    }

    private static HashSet<XElement> ElementsDistinctByValuePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementsDistinctByValue was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsDistinctByValue is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsDistinctByValue.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsDistinctByValue.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsDistinctByValue.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsDistinctByValue completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsDistinctByValue.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsDistinctByValue could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsDistinctByValue could not complete the requested XML operation.", exception);
        }
    }
}