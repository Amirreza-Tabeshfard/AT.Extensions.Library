using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class XmlElementsToDictionaryExtensions
    {
    public static Dictionary<string, string> XmlElementsToDictionary(this XDocument source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this XElement source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this XNode source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this XContainer source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this XmlDocument source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this XmlElement source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this XmlNode source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this string source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this StringBuilder source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this char[] source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this byte[] source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this Stream source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this MemoryStream source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this TextReader source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this FileInfo source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this Uri source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this HttpResponseMessage source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this HttpContent source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this DirectoryInfo source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this JsonDocument source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    public static Dictionary<string, string> XmlElementsToDictionary(this object source)
        {
        return XmlElementsToDictionaryPrivate(source);
    }

    private static Dictionary<string, string> XmlElementsToDictionaryPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for XmlElementsToDictionary was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to XmlElementsToDictionary is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for XmlElementsToDictionary.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for XmlElementsToDictionary.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during XmlElementsToDictionary.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before XmlElementsToDictionary completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by XmlElementsToDictionary.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation XmlElementsToDictionary could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("XmlElementsToDictionary could not complete the requested XML operation.", exception);
        }
    }
}