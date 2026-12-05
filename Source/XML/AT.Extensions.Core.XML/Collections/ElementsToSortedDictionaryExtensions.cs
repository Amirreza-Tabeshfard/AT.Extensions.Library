using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsToSortedDictionaryExtensions
    {
    public static Dictionary<string, string> ElementsToSortedDictionary(this XDocument source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this XElement source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this XNode source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this XContainer source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this XmlDocument source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this XmlElement source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this XmlNode source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this string source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this StringBuilder source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this char[] source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this byte[] source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this Stream source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this MemoryStream source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this TextReader source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this FileInfo source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this Uri source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this HttpResponseMessage source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this HttpContent source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this DirectoryInfo source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this JsonDocument source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToSortedDictionary(this object source)
        {
        return ElementsToSortedDictionaryPrivate(source);
    }

    private static Dictionary<string, string> ElementsToSortedDictionaryPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).GroupBy(__LocalFunction0, StringComparer.OrdinalIgnoreCase).ToDictionary(__LocalFunction1, __LocalFunction2, StringComparer.OrdinalIgnoreCase);

            String __LocalFunction0(XElement e)
                {
            return e.Name.LocalName;
            }
            String __LocalFunction1(IGrouping<String, XElement> g)
                {
            return g.Key;
            }
            String __LocalFunction2(IGrouping<String, XElement> g)
                {
            return g.First().Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsToSortedDictionary was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsToSortedDictionary is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsToSortedDictionary.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsToSortedDictionary.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsToSortedDictionary.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsToSortedDictionary completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsToSortedDictionary.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsToSortedDictionary could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsToSortedDictionary could not complete the requested XML operation.", exception);
        }
    }
}