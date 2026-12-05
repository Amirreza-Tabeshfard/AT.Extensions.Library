using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsContainsTextExtensions
    {
    public static IEnumerable<string> ElementsContainsText(this XDocument source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this XElement source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this XNode source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this XContainer source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this XmlDocument source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this XmlElement source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this XmlNode source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this string source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this StringBuilder source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this char[] source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this byte[] source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this Stream source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this MemoryStream source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this TextReader source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this FileInfo source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this Uri source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this HttpResponseMessage source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this HttpContent source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this DirectoryInfo source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this JsonDocument source)
        {
        return ElementsContainsTextPrivate(source);
    }

    public static IEnumerable<string> ElementsContainsText(this object source)
        {
        return ElementsContainsTextPrivate(source);
    }

    private static IEnumerable<string> ElementsContainsTextPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Select(__LocalFunction0);

            String __LocalFunction0(XElement e)
                {
            return e.Value;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsContainsText was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsContainsText is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsContainsText.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsContainsText.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsContainsText.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsContainsText completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsContainsText.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsContainsText could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsContainsText could not complete the requested XML operation.", exception);
        }
    }
}