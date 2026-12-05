using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsDistinctByAttributeExtensions
    {
    public static HashSet<XElement> ElementsDistinctByAttribute(this XDocument source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this XElement source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this XNode source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this XContainer source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this XmlDocument source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this XmlElement source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this XmlNode source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this string source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this StringBuilder source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this char[] source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this byte[] source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this Stream source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this MemoryStream source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this TextReader source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this FileInfo source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this Uri source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this HttpResponseMessage source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this HttpContent source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this DirectoryInfo source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this JsonDocument source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    public static HashSet<XElement> ElementsDistinctByAttribute(this object source)
        {
        return ElementsDistinctByAttributePrivate(source);
    }

    private static HashSet<XElement> ElementsDistinctByAttributePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementsDistinctByAttribute was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsDistinctByAttribute is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsDistinctByAttribute.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsDistinctByAttribute.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsDistinctByAttribute.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsDistinctByAttribute completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsDistinctByAttribute.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsDistinctByAttribute could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsDistinctByAttribute could not complete the requested XML operation.", exception);
        }
    }
}