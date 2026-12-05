using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromXmlFragmentExtensions
    {
    public static XDocument LoadFromXmlFragment(this object source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this XDocument source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this XElement source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this XNode source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this XContainer source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this XmlDocument source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this XmlElement source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this XmlNode source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this string source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this StringBuilder source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this char[] source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this byte[] source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this Stream source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this MemoryStream source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this TextReader source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this FileInfo source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this DirectoryInfo source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this Uri source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this HttpResponseMessage source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this HttpContent source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this JsonDocument source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    public static XDocument LoadFromXmlFragment(this IEnumerable<XElement> source)
        {
        return LoadFromXmlFragmentPrivate(source);
    }

    private static XDocument LoadFromXmlFragmentPrivate(object? __xmlSource)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource;
            ArgumentNullException.ThrowIfNull(source);
            return XmlExtensionRuntime.ToDocument(source);

        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for LoadFromXmlFragment was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromXmlFragment is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromXmlFragment.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromXmlFragment.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromXmlFragment.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromXmlFragment completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromXmlFragment.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromXmlFragment could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromXmlFragment could not complete the requested XML operation.", exception);
        }
    }
}