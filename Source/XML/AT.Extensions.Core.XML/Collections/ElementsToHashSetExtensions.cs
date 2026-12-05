using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsToHashSetExtensions
    {
    public static HashSet<XElement> ElementsToHashSet(this XDocument source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this XElement source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this XNode source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this XContainer source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this XmlDocument source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this XmlElement source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this XmlNode source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this string source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this StringBuilder source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this char[] source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this byte[] source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this Stream source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this MemoryStream source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this TextReader source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this FileInfo source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this Uri source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this HttpResponseMessage source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this HttpContent source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this DirectoryInfo source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this JsonDocument source)
        {
        return ElementsToHashSetPrivate(source);
    }

    public static HashSet<XElement> ElementsToHashSet(this object source)
        {
        return ElementsToHashSetPrivate(source);
    }

    private static HashSet<XElement> ElementsToHashSetPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementsToHashSet was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsToHashSet is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsToHashSet.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsToHashSet.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsToHashSet.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsToHashSet completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsToHashSet.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsToHashSet could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsToHashSet could not complete the requested XML operation.", exception);
        }
    }
}