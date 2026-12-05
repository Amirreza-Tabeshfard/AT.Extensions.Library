using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateNodeExistsExtensions
    {
    public static bool EvaluateNodeExists(this XDocument source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this XElement source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this XNode source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this XContainer source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this XmlDocument source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this XmlElement source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this XmlNode source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this string source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this StringBuilder source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this char[] source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this byte[] source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this Stream source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this MemoryStream source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this TextReader source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this FileInfo source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this Uri source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this HttpResponseMessage source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this HttpContent source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this DirectoryInfo source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this JsonDocument source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    public static bool EvaluateNodeExists(this object source)
        {
        return EvaluateNodeExistsPrivate(source);
    }

    private static bool EvaluateNodeExistsPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XContainer;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.AllElements(source).Any();

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for EvaluateNodeExists was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateNodeExists is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateNodeExists.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateNodeExists.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateNodeExists.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateNodeExists completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateNodeExists.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateNodeExists could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateNodeExists could not complete the requested XML operation.", exception);
        }
    }
}