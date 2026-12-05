using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Collections;

public static class ElementsToStackExtensions
    {
    public static Stack<XElement> ElementsToStack(this XDocument source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this XElement source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this XNode source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this XContainer source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this XmlDocument source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this XmlElement source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this XmlNode source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this string source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this StringBuilder source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this char[] source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this byte[] source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this Stream source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this MemoryStream source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this TextReader source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this FileInfo source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this Uri source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this HttpResponseMessage source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this HttpContent source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this DirectoryInfo source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this JsonDocument source)
        {
        return ElementsToStackPrivate(source);
    }

    public static Stack<XElement> ElementsToStack(this object source)
        {
        return ElementsToStackPrivate(source);
    }

    private static Stack<XElement> ElementsToStackPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return new Stack<XElement>(XmlExtensionRuntime.AllElements(source).Reverse());

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for ElementsToStack was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to ElementsToStack is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for ElementsToStack.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for ElementsToStack.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during ElementsToStack.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before ElementsToStack completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by ElementsToStack.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation ElementsToStack could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("ElementsToStack could not complete the requested XML operation.", exception);
        }
    }
}