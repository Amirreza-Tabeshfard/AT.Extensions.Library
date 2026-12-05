using System.Text;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;

namespace AT.Extensions.Core.XML.Deletion;

public static class RemoveInvalidAttributeByRegexExtensions
    {
    public static XDocument RemoveInvalidAttributeByRegex(this XDocument source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this XElement source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this XNode source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this XContainer source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this XmlDocument source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this XmlElement source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this XmlNode source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this string source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this StringBuilder source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this char[] source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this byte[] source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this Stream source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this MemoryStream source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this TextReader source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this FileInfo source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this Uri source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this HttpResponseMessage source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this HttpContent source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this DirectoryInfo source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this JsonDocument source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    public static XDocument RemoveInvalidAttributeByRegex(this object source, string attributeName, string validPattern)
        {
        return RemoveInvalidAttributeByRegexPrivate(source, attributeName, validPattern);
    }

    private static XDocument RemoveInvalidAttributeByRegexPrivate(object? __xmlSource, string attributeName, string validPattern)
        {
        try
            {
            if (__xmlSource is null) throw new ArgumentNullException(nameof(__xmlSource), "The XML source cannot be null.");
            var source = __xmlSource as XDocument;
            if (source is null) source = XmlExtensionRuntime.ToDocument(__xmlSource);
            ArgumentNullException.ThrowIfNull(source);
            foreach (var attribute in source.Descendants().Attributes(attributeName).Where(__LocalFunction0).ToList()) attribute.Remove();
            return source;

            Boolean __LocalFunction0(XAttribute a)
                {
            return !Regex.IsMatch(a.Value, validPattern, RegexOptions.CultureInvariant);
        }
        }
        catch (ArgumentNullException exception) when (exception.ParamName is not null && exception.ParamName.Equals(nameof(__xmlSource), StringComparison.Ordinal))
            {
            throw new InvalidOperationException("The XML source is required and cannot be null.", exception);
        }
        catch (ArgumentNullException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("A required argument for RemoveInvalidAttributeByRegex was null.", exception);
        }
        catch (ArgumentException exception) when (!String.IsNullOrWhiteSpace(exception.ParamName))
            {
            throw new InvalidOperationException("An argument supplied to RemoveInvalidAttributeByRegex is invalid.", exception);
        }
        catch (XmlException exception) when (exception.LineNumber >= 0)
            {
            throw new InvalidOperationException("The XML structure or syntax is invalid for RemoveInvalidAttributeByRegex.", exception);
        }
        catch (FormatException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The input format is not valid for RemoveInvalidAttributeByRegex.", exception);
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
            throw new InvalidOperationException("An input or output operation failed during RemoveInvalidAttributeByRegex.", exception);
        }
        catch (ObjectDisposedException exception) when (!String.IsNullOrWhiteSpace(exception.ObjectName))
            {
            throw new InvalidOperationException("A stream or reader was disposed before RemoveInvalidAttributeByRegex completed.", exception);
        }
        catch (NotSupportedException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The supplied input type is not supported by RemoveInvalidAttributeByRegex.", exception);
        }
        catch (InvalidOperationException exception) when (!String.IsNullOrWhiteSpace(exception.Message))
            {
            throw new InvalidOperationException("The XML operation RemoveInvalidAttributeByRegex could not be completed in the current state.", exception);
        }
        catch (Exception exception) when (exception is not OutOfMemoryException && exception is not StackOverflowException)
            {
            throw new InvalidOperationException("RemoveInvalidAttributeByRegex could not complete the requested XML operation.", exception);
        }
    }
}