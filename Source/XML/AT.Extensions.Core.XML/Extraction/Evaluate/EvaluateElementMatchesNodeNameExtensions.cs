using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateElementMatchesNodeNameExtensions
    {
    public static XElement? EvaluateElementMatchesNodeName(this XDocument source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this XElement source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this XNode source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this XContainer source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this XmlDocument source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this XmlElement source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this XmlNode source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this string source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this StringBuilder source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this char[] source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this byte[] source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this Stream source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this MemoryStream source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this TextReader source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this FileInfo source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this Uri source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this HttpResponseMessage source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this HttpContent source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this DirectoryInfo source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this JsonDocument source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    public static XElement? EvaluateElementMatchesNodeName(this object source)
        {
        return EvaluateElementMatchesNodeNamePrivate(source);
    }

    private static XElement? EvaluateElementMatchesNodeNamePrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).FirstOrDefault();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EvaluateElementMatchesNodeName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateElementMatchesNodeName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateElementMatchesNodeName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateElementMatchesNodeName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateElementMatchesNodeName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateElementMatchesNodeName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateElementMatchesNodeName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateElementMatchesNodeName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateElementMatchesNodeName could not complete the requested XML operation.", exception);
        }
    }
}