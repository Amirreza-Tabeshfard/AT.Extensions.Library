using System.Text;
using System.Text.Json;
using System.Xml;
using System.Xml.Linq;
using AT.Extensions.Core.XML.Infrastructure;

namespace AT.Extensions.Core.XML.Boundary.Load;

public static class LoadFromFirewallRulesExtensions
    {
    public static XDocument LoadFromFirewallRules(this object source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this XDocument source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this XElement source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this XNode source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this XContainer source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this XmlDocument source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this XmlElement source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this XmlNode source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this string source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this StringBuilder source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this char[] source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this byte[] source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this Stream source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this MemoryStream source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this TextReader source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this FileInfo source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this DirectoryInfo source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this Uri source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this HttpResponseMessage source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this HttpContent source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this JsonDocument source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    public static XDocument LoadFromFirewallRules(this IEnumerable<XElement> source)
        {
        return LoadFromFirewallRulesPrivate(source);
    }

    private static XDocument LoadFromFirewallRulesPrivate(object? __xmlSource)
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
            throw new InvalidOperationException("A required argument for LoadFromFirewallRules was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to LoadFromFirewallRules is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for LoadFromFirewallRules.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for LoadFromFirewallRules.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during LoadFromFirewallRules.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before LoadFromFirewallRules completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by LoadFromFirewallRules.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation LoadFromFirewallRules could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("LoadFromFirewallRules could not complete the requested XML operation.", exception);
        }
    }
}