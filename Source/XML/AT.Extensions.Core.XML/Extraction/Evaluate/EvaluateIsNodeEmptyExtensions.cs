using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateIsNodeEmptyExtensions
    {
    public static XElement? EvaluateIsNodeEmpty(this XDocument source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this XElement source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this XNode source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this XContainer source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this XmlDocument source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this XmlElement source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this XmlNode source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this string source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this StringBuilder source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this char[] source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this byte[] source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this Stream source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this MemoryStream source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this TextReader source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this FileInfo source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this Uri source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this HttpResponseMessage source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this HttpContent source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this DirectoryInfo source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this JsonDocument source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    public static XElement? EvaluateIsNodeEmpty(this object source)
        {
        return EvaluateIsNodeEmptyPrivate(source);
    }

    private static XElement? EvaluateIsNodeEmptyPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for EvaluateIsNodeEmpty was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateIsNodeEmpty is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateIsNodeEmpty.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateIsNodeEmpty.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateIsNodeEmpty.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateIsNodeEmpty completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateIsNodeEmpty.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateIsNodeEmpty could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateIsNodeEmpty could not complete the requested XML operation.", exception);
        }
    }
}