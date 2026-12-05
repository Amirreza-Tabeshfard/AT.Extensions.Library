using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsToDictionaryExtensions
    {
    public static Dictionary<string, string> ElementsToDictionary(this XDocument source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this XElement source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this XNode source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this XContainer source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this XmlDocument source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this XmlElement source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this XmlNode source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this string source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this StringBuilder source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this char[] source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this byte[] source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this Stream source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this MemoryStream source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this TextReader source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this FileInfo source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this Uri source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this HttpResponseMessage source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this HttpContent source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this DirectoryInfo source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this JsonDocument source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> ElementsToDictionary(this object source)
        {
        return ElementsToDictionaryPrivate(source);
    }

    private static Dictionary<string, string> ElementsToDictionaryPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for ElementsToDictionary was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsToDictionary is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsToDictionary.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsToDictionary.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsToDictionary.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsToDictionary completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsToDictionary.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsToDictionary could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsToDictionary could not complete the requested XML operation.", exception);
        }
    }
}