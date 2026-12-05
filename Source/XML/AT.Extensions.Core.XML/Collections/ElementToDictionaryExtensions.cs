using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementToDictionaryExtensions
    {
    public static Dictionary<string, string> ElementToDictionary(this XDocument source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this XElement source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this XNode source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this XContainer source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this XmlDocument source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this XmlElement source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this XmlNode source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this string source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this StringBuilder source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this char[] source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this byte[] source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this Stream source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this MemoryStream source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this TextReader source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this FileInfo source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this Uri source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this HttpResponseMessage source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this HttpContent source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this DirectoryInfo source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this JsonDocument source)
        {
        return ElementToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementToDictionary(this object source)
        {
        return ElementToDictionaryPrivate(source);
    }

    private static Dictionary<string, string> ElementToDictionaryPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementToDictionary was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementToDictionary is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementToDictionary.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementToDictionary.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementToDictionary.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementToDictionary completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementToDictionary.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementToDictionary could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementToDictionary could not complete the requested XML operation.", exception);
        }
    }
}