using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateNodeMatchesNameExtensions
    {
    public static XElement? EvaluateNodeMatchesName(this XDocument source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this XElement source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this XNode source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this XContainer source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this XmlDocument source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this XmlElement source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this XmlNode source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this string source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this StringBuilder source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this char[] source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this byte[] source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this Stream source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this MemoryStream source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this TextReader source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this FileInfo source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this Uri source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this HttpResponseMessage source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this HttpContent source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this DirectoryInfo source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this JsonDocument source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    public static XElement? EvaluateNodeMatchesName(this object source)
        {
        return EvaluateNodeMatchesNamePrivate(source);
    }

    private static XElement? EvaluateNodeMatchesNamePrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for EvaluateNodeMatchesName was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateNodeMatchesName is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateNodeMatchesName.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateNodeMatchesName.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateNodeMatchesName.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateNodeMatchesName completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateNodeMatchesName.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateNodeMatchesName could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateNodeMatchesName could not complete the requested XML operation.", exception);
        }
    }
}