using System.Text;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Creation.Create;

public static class CreateEmptyElementExtensions
    {
    public static XElement CreateEmptyElement(this string elementName)
        {
        return CreateEmptyElementPrivate(elementName);
    }

    public static XElement CreateEmptyElement(this StringBuilder elementName)
        {
        return CreateEmptyElementPrivate(elementName);
    }

    public static XElement CreateEmptyElement(this char[] elementName)
        {
        return CreateEmptyElementPrivate(elementName);
    }

    public static XElement CreateEmptyElement(this byte[] elementName)
        {
        return CreateEmptyElementPrivate(elementName);
    }

    public static XElement CreateEmptyElement(this XDocument elementName)
        {
        return CreateEmptyElementPrivate(elementName);
    }

    public static XElement CreateEmptyElement(this XElement elementName)
        {
        return CreateEmptyElementPrivate(elementName);
    }

    public static XElement CreateEmptyElement(this XmlDocument elementName)
        {
        return CreateEmptyElementPrivate(elementName);
    }

    public static XElement CreateEmptyElement(this XmlNode elementName)
        {
        return CreateEmptyElementPrivate(elementName);
    }

    public static XElement CreateEmptyElement(this Stream elementName)
        {
        return CreateEmptyElementPrivate(elementName);
    }

    public static XElement CreateEmptyElement(this MemoryStream elementName)
        {
        return CreateEmptyElementPrivate(elementName);
    }

    public static XElement CreateEmptyElement(this TextReader elementName)
        {
        return CreateEmptyElementPrivate(elementName);
    }

    public static XElement CreateEmptyElement(this FileInfo elementName)
        {
        return CreateEmptyElementPrivate(elementName);
    }

    public static XElement CreateEmptyElement(this Uri elementName)
        {
        return CreateEmptyElementPrivate(elementName);
    }

    public static XElement CreateEmptyElement(this object elementName)
        {
        return CreateEmptyElementPrivate(elementName);
    }

    private static XElement CreateEmptyElementPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var elementName = __xmlSource as string;
            if (elementName is null) elementName = XmlExtensionRuntime.ToXmlString(__xmlSource);
            if (string.IsNullOrWhiteSpace(elementName)) throw new ArgumentException("A non-empty value is required.", nameof(elementName)); return new XElement(elementName);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for CreateEmptyElement was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to CreateEmptyElement is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for CreateEmptyElement.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for CreateEmptyElement.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during CreateEmptyElement.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before CreateEmptyElement completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by CreateEmptyElement.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation CreateEmptyElement could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("CreateEmptyElement could not complete the requested XML operation.", exception);
        }
    }
}