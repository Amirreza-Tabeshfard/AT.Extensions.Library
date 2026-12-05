using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateExtractAttributeByNameExtensions
    {
    public static XElement? EvaluateExtractAttributeByName(this XDocument source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this XElement source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this XNode source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this XContainer source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this XmlDocument source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this XmlElement source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this XmlNode source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this string source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this StringBuilder source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this char[] source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this byte[] source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this Stream source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this MemoryStream source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this TextReader source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this FileInfo source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this Uri source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this HttpResponseMessage source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this HttpContent source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this DirectoryInfo source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this JsonDocument source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    public static XElement? EvaluateExtractAttributeByName(this object source, string attributeName, string elementName)
        {
        return EvaluateExtractAttributeByNamePrivate(source, attributeName, elementName);
    }

    private static XElement? EvaluateExtractAttributeByNamePrivate(object? __xmlSource, string attributeName, string elementName)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Where(__LocalFunction0).Where(__LocalFunction1).FirstOrDefault();

            Boolean __LocalFunction0(XElement e)
                {
            return e.Name.LocalName == elementName;
            }
            Boolean __LocalFunction1(XElement e)
                {
            return e.Attribute(attributeName) is not null;
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EvaluateExtractAttributeByName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateExtractAttributeByName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateExtractAttributeByName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateExtractAttributeByName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateExtractAttributeByName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateExtractAttributeByName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateExtractAttributeByName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateExtractAttributeByName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateExtractAttributeByName could not complete the requested XML operation.", exception);
        }
    }
}