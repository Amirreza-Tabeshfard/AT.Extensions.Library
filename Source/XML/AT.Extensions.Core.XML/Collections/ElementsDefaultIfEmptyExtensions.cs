using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsDefaultIfEmptyExtensions
    {
    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this XDocument source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this XElement source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this XNode source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this XContainer source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this XmlDocument source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this XmlElement source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this XmlNode source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this string source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this StringBuilder source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this char[] source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this byte[] source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this Stream source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this MemoryStream source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this TextReader source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this FileInfo source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this Uri source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this HttpResponseMessage source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this HttpContent source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this DirectoryInfo source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this JsonDocument source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    public static IEnumerable<XElement> ElementsDefaultIfEmpty(this object source)
        {
        return ElementsDefaultIfEmptyPrivate(source);
    }

    private static IEnumerable<XElement> ElementsDefaultIfEmptyPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0);

            Boolean __LocalFunction0(XElement e)
                {
            return !e.HasElements && string.IsNullOrWhiteSpace(e.Value);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsDefaultIfEmpty was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsDefaultIfEmpty is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsDefaultIfEmpty.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsDefaultIfEmpty.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsDefaultIfEmpty.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsDefaultIfEmpty completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsDefaultIfEmpty.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsDefaultIfEmpty could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsDefaultIfEmpty could not complete the requested XML operation.", exception);
        }
    }
}