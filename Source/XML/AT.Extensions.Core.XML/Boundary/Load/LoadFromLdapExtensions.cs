using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromLdapExtensions
    {
    public static XDocument LoadFromLdap(this object source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this XDocument source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this XElement source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this XNode source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this XContainer source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this XmlDocument source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this XmlElement source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this XmlNode source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this string source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this StringBuilder source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this char[] source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this byte[] source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this Stream source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this MemoryStream source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this TextReader source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this FileInfo source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this DirectoryInfo source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this Uri source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this HttpResponseMessage source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this HttpContent source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this JsonDocument source)
        {
        return LoadFromLdapPrivate(source);
    }

    public static XDocument LoadFromLdap(this IEnumerable<XElement> source)
        {
        return LoadFromLdapPrivate(source);
    }

    private static XDocument LoadFromLdapPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromLdap was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromLdap is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromLdap.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromLdap.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromLdap.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromLdap completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromLdap.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromLdap could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromLdap could not complete the requested XML operation.", exception);
        }
    }
}