using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Extraction.Evaluate;

public static class EvaluateIsElementEmptyExtensions
    {
    public static XElement? EvaluateIsElementEmpty(this XDocument source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this XElement source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this XNode source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this XContainer source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this XmlDocument source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this XmlElement source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this XmlNode source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this string source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this StringBuilder source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this char[] source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this byte[] source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this Stream source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this MemoryStream source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this TextReader source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this FileInfo source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this Uri source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this HttpResponseMessage source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this HttpContent source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this DirectoryInfo source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this JsonDocument source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    public static XElement? EvaluateIsElementEmpty(this object source)
        {
        return EvaluateIsElementEmptyPrivate(source);
    }

    private static XElement? EvaluateIsElementEmptyPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for EvaluateIsElementEmpty was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to EvaluateIsElementEmpty is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for EvaluateIsElementEmpty.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for EvaluateIsElementEmpty.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during EvaluateIsElementEmpty.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before EvaluateIsElementEmpty completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by EvaluateIsElementEmpty.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation EvaluateIsElementEmpty could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("EvaluateIsElementEmpty could not complete the requested XML operation.", exception);
        }
    }
}